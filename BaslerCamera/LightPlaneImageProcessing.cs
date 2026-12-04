using System;
using System.Collections.Generic;
using HalconDotNet;

namespace BaslerCamera
{
    /// <summary>
    /// 共享光平面拟合和验收所用的板区掩膜、激光中心提取与平面反投影。
    /// 算子在输入图像的原始像素坐标中工作，调用方负责让图像与相机内参使用同一坐标约定。
    /// 类不持有图像、模型或跨调用状态。
    /// </summary>
    internal static class LightPlaneImageProcessing
    {
        /// <summary>
        /// 使用现有标定流程的 HALCON 检测参数定位板上标记，并读取基于当前模型内参估计的板位姿。
        /// </summary>
        /// <param name="board">待定位的板图，借用到调用结束。</param>
        /// <param name="calibration">已设置相机参数和板描述的模型句柄，检测会写入该模型。</param>
        /// <param name="observationIndex">模型内的非负姿态索引。</param>
        /// <param name="rows">输出标记行，单位为像素，由调用方释放。</param>
        /// <param name="columns">输出与行坐标对应的标记列，单位为像素，由调用方释放。</param>
        /// <param name="boardPose">输出板相对相机的初始位姿，平移单位由板描述确定，本项目为米。由调用方释放。</param>
        /// <remarks>同一个模型句柄只能串行调用。检测失败的 HALCON 异常由调用方处理。</remarks>
        internal static void FindBoardObservation(HObject board, HTuple calibration, int observationIndex,
            out HTuple rows, out HTuple columns, out HTuple boardPose)
        {
            using (HTuple names = new HTuple(new[] { "gap_tolerance", "alpha", "skip_find_caltab" }))
            using (HTuple values = new HTuple(new object[] { 1, 1, "false" }))
            {
                HOperatorSet.FindCalibObject(board, calibration, 0, 0, observationIndex, names, values);
                HOperatorSet.GetCalibDataObservPoints(calibration, 0, 0, observationIndex,
                    out rows, out columns, out HTuple indexes, out boardPose);
                indexes.Dispose();
            }
        }

        /// <summary>
        /// 按原有配对命名查找板图所在目录中的激光图，沿用板图的扩展名。
        /// </summary>
        /// <param name="boardPath">文件名以 _0 结尾且有扩展名的板图路径。</param>
        /// <returns>对应的 _1 激光图路径，文件是否存在由调用方检查。</returns>
        /// <exception cref="ArgumentException">板图文件名或扩展名不符合配对格式。</exception>
        internal static string GetProfilePath(string boardPath)
        {
            string stem = System.IO.Path.GetFileNameWithoutExtension(boardPath);
            string extension = System.IO.Path.GetExtension(boardPath);
            if (string.IsNullOrEmpty(stem) || !stem.EndsWith("_0", StringComparison.Ordinal) ||
                string.IsNullOrEmpty(extension))
            {
                throw new ArgumentException("请选择文件名以 _0 结尾的板图。", nameof(boardPath));
            }

            return boardPath.Substring(0, boardPath.Length - extension.Length - 2) + "_1" + extension;
        }

        /// <summary>
        /// 以板上标记中心的凸包限定激光提取区域，按标记间距扩张到板边，再将板区之外的像素清零。
        /// 返回的图像保留原始尺寸和坐标原点，供需要完整图像定义域的光切模型使用。
        /// </summary>
        /// <param name="profile">借用的单幅激光图。</param>
        /// <param name="board">借用的同一静止姿态板图，像素尺寸和坐标需与激光图一致。</param>
        /// <param name="markRows">板图定位得到的标记行坐标，单位为像素，至少三个。</param>
        /// <param name="markColumns">逐项对应的标记列坐标，单位为像素。</param>
        /// <returns>板外已清零的图像，由调用方释放。</returns>
        /// <exception cref="ArgumentException">标记数不足、行列数不一致或两图尺寸不同。</exception>
        internal static HObject MaskOutsideBoard(HObject profile, HObject board, HTuple markRows, HTuple markColumns)
        {
            if (markRows == null || markColumns == null || markRows.Length < 3 ||
                markRows.Length != markColumns.Length)
            {
                throw new ArgumentException("可用标定板特征点不足，无法限定激光提取区域。");
            }

            HOperatorSet.GetImageSize(profile, out HTuple profileWidth, out HTuple profileHeight);
            HOperatorSet.GetImageSize(board, out HTuple boardWidth, out HTuple boardHeight);
            using (profileWidth)
            using (profileHeight)
            using (boardWidth)
            using (boardHeight)
            {
                if (profileWidth.I != boardWidth.I || profileHeight.I != boardHeight.I)
                {
                    throw new ArgumentException("激光图与板图尺寸不一致。");
                }
            }

            using (HImage boardImage = new HImage(board))
            using (HImage profileImage = new HImage(profile))
            using (HRegion marks = new HRegion())
            {
                marks.GenRegionPoints(markRows, markColumns);
                using (HRegion hull = marks.ShapeTrans("convex"))
                using (HRegion expanded = hull.DilationCircle(GetBoardMargin(markRows, markColumns)))
                using (HRegion boardDomain = boardImage.GetDomain())
                using (HRegion validBoard = expanded.Intersection(boardDomain))
                using (HRegion profileDomain = profileImage.GetDomain())
                using (HRegion validProfile = validBoard.Intersection(profileDomain))
                using (HImage fullImage = profileImage.FullDomain())
                using (HRegion fullDomain = fullImage.GetDomain())
                using (HRegion outside = fullDomain.Difference(validProfile))
                {
                    return outside.PaintRegion(fullImage, 0.0, "fill");
                }
            }
        }

        /// <summary>
        /// 计算凸包外扩量。按每个标记的最近邻距离取第 90 百分位的 75%，以保留透视下较疏一侧的板边区域。
        /// </summary>
        /// <param name="rows">标记行坐标，单位为像素。</param>
        /// <param name="columns">与行坐标等长的标记列坐标，单位为像素。</param>
        /// <returns>扩张半径，至少 5.5 像素。标记过近而没有可用间距时也使用该下限。</returns>
        private static double GetBoardMargin(HTuple rows, HTuple columns)
        {
            List<double> distances = new List<double>();
            for (int i = 0; i < rows.Length; i++)
            {
                double nearest = double.PositiveInfinity;
                for (int j = 0; j < rows.Length; j++)
                {
                    double row = rows[i].D - rows[j].D;
                    double column = columns[i].D - columns[j].D;
                    double distance = Math.Sqrt(row * row + column * column);
                    // 忽略自身和像素量化后几乎重合的标记。
                    if (distance > 1.0 && distance < nearest)
                    {
                        nearest = distance;
                    }
                }

                if (!double.IsPositiveInfinity(nearest))
                {
                    distances.Add(nearest);
                }
            }

            if (distances.Count == 0)
            {
                return 5.5;
            }

            distances.Sort();
            int index = (int)Math.Ceiling(distances.Count * 0.9) - 1;
            return Math.Max(5.5, distances[index] * 0.75);
        }

        /// <summary>
        /// 用阈值区域定位近水平光条，并使用 HALCON 光切模型提取每列的亚像素中心。
        /// 按实际测量矩形的左边界还原列坐标，行坐标直接取 disparity 的像素值。
        /// </summary>
        /// <param name="profile">借用的单通道激光图。对板区提取，应先将板外像素清零。</param>
        /// <param name="minGray">前景灰度下限。板区模式使用正值以排除已清零的背景。</param>
        /// <param name="rows">输出图像坐标系的亚像素行，单位为像素。无可用近水平光条时为空，由调用方释放。</param>
        /// <param name="columns">输出一一对应的图像列，单位为像素。无可用近水平光条时为空，由调用方释放。</param>
        internal static void ExtractProfilePixels(HObject profile, HTuple minGray, out HTuple rows, out HTuple columns)
        {
            HOperatorSet.Threshold(profile, out HObject foreground, minGray, 999999999);
            using (foreground)
            using (HRegion region = new HRegion(foreground))
            {
                long area = region.AreaCenter(out double _, out double _);
                if (area == 0 || Math.Abs(Math.Cos(region.OrientationRegion())) < Math.Sqrt(0.5))
                {
                    rows = new HTuple();
                    columns = new HTuple();
                    return;
                }

                using (HImage profileImage = new HImage(profile))
                using (HRegion dilated = region.DilationCircle(5.5))
                using (HRegion bounds = dilated.ShapeTrans("rectangle1"))
                using (HRegion domain = profileImage.GetDomain())
                using (HRegion measurement = bounds.Intersection(domain))
                using (HTuple paramNames = new HTuple(new[] { "min_gray", "num_profiles" }))
                using (HTuple paramValues = minGray.TupleConcat(1))
                using (HTuple empty = new HTuple())
                {
                    measurement.SmallestRectangle1(out int _, out int left, out int _, out int _);
                    HOperatorSet.CreateSheetOfLightModel(measurement, paramNames, paramValues, out HTuple model);
                    using (model)
                    {
                        try
                        {
                            HOperatorSet.MeasureProfileSheetOfLight(profile, model, empty);
                            HOperatorSet.GetSheetOfLightResult(out HObject disparity, model, "disparity");
                            using (disparity)
                            {
                                HOperatorSet.GetDomain(disparity, out HObject detected);
                                using (detected)
                                {
                                    HOperatorSet.GetRegionPoints(detected, out HTuple resultRows, out HTuple resultColumns);
                                    using (resultRows)
                                    using (resultColumns)
                                    {
                                        HOperatorSet.GetGrayval(disparity, resultRows, resultColumns, out rows);
                                        columns = resultColumns + left;
                                    }
                                }
                            }
                        }
                        finally
                        {
                            HOperatorSet.ClearSheetOfLightModel(model);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 使用相机内参的镜头模型把像素反投影到给定位姿的局部 Z=0 平面。
        /// 保持位姿原始长度单位，并将光切模型无结果的情况传递为空坐标。
        /// </summary>
        /// <param name="cameraParameters">图像坐标所对应的 HALCON 相机内参，包含畸变参数。</param>
        /// <param name="planePose">局部平面相对相机的 HALCON 位姿，平移单位为米。</param>
        /// <param name="rows">图像中的亚像素行坐标，单位为像素，可为空元组。</param>
        /// <param name="columns">等长的图像列坐标，单位为像素。</param>
        /// <param name="x">输出局部 X，单位为米，由调用方释放。</param>
        /// <param name="y">输出局部 Y，单位为米，由调用方释放。</param>
        /// <param name="z">输出局部 Z，均为零，由调用方释放。</param>
        internal static void ProjectToPlane(HTuple cameraParameters, HTuple planePose, HTuple rows, HTuple columns,
            out HTuple x, out HTuple y, out HTuple z)
        {
            if (rows.Length == 0)
            {
                x = new HTuple();
                y = new HTuple();
                z = new HTuple();
                return;
            }

            HOperatorSet.ImagePointsToWorldPlane(cameraParameters, planePose, rows, columns, 1.0, out x, out y);
            HOperatorSet.TupleGenConst(rows.Length, 0.0, out z);
        }
    }
}

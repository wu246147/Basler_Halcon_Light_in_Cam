using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Media.Media3D;
using HalconDotNet;

namespace BaslerCamera
{
    /// <summary>
    /// 表示一次静止板位的板图和激光图。离线配对保存路径，主窗口配对持有可单独释放的 HALCON 图像引用。
    /// 图像像素在共享期间保持只读。验收列表与后台任务分别持有内存配对，必须在各自使用结束后释放。
    /// 释放后仍可读取来源文字与姿态名供报告使用。
    /// </summary>
    internal sealed class LightPlaneAcceptancePair : IDisposable
    {
        /// <summary>板图文件完整路径，或主窗口板图的来源说明。</summary>
        internal readonly string BoardPath;

        /// <summary>激光图文件完整路径，或主窗口激光图的来源说明。</summary>
        internal readonly string ProfilePath;

        /// <summary>板位标识，沿用文件名前缀或主窗口图像序号。</summary>
        internal readonly string Name;

        /// <summary>主窗口板图的身份引用，仅用于识别重复添加或参与拟合的图像。</summary>
        private readonly HObject originalBoard;
        /// <summary>与主窗口板图共享只读像素的独立 HALCON 图像引用。离线配对为空。</summary>
        private readonly HImage boardImage;
        /// <summary>与主窗口激光图共享只读像素的独立 HALCON 图像引用。离线配对为空。</summary>
        private readonly HImage profileImage;

        /// <summary>
        /// 按既有文件名规则从板图推导激光图，并记录用于显示的姿态名。
        /// 文件实际存在且可读时才可进行计算。
        /// </summary>
        /// <param name="boardPath">以 _0 结尾且带扩展名的板图路径。</param>
        /// <exception cref="ArgumentException">路径或文件名不符合配对格式。</exception>
        internal LightPlaneAcceptancePair(string boardPath)
        {
            BoardPath = Path.GetFullPath(boardPath);
            ProfilePath = LightPlaneImageProcessing.GetProfilePath(BoardPath);
            string stem = Path.GetFileNameWithoutExtension(BoardPath);
            Name = stem.Substring(0, stem.Length - 2);
        }

        /// <summary>
        /// 将主窗口的一组现有图像加入验收，或为该组建立单独的后台引用。只复制图像引用，保持原像素和定义域。
        /// </summary>
        /// <param name="name">主窗口图像序号，用于界面与 CSV 追溯。</param>
        /// <param name="board">非空且有效的板图。构造期间借用，原对象的所有权不转移。</param>
        /// <param name="profile">同一板位非空且有效的激光图。构造期间借用，原对象的所有权不转移。</param>
        /// <param name="sourceBoard">后台复制时传入原始主窗口板图以维持来源识别。首次加入时省略。</param>
        /// <remarks>若第二张图像的引用建立失败，释放已建立的板图引用并传播 HALCON 异常。</remarks>
        internal LightPlaneAcceptancePair(string name, HObject board, HObject profile, HObject sourceBoard = null)
        {
            Name = name;
            BoardPath = $"主窗口图像 {name}（板图）";
            ProfilePath = $"主窗口图像 {name}（激光图）";
            originalBoard = sourceBoard ?? board;
            boardImage = new HImage(board);
            try
            {
                profileImage = new HImage(profile);
            }
            catch
            {
                boardImage.Dispose();
                throw;
            }
        }

        /// <summary>判断该配对是否来自指定的主窗口板图，用于识别同一帧的重复添加和拟合复用。</summary>
        /// <param name="board">待比较的非空主窗口板图对象。</param>
        /// <returns>配对来自同一个板图对象时为真。离线配对返回假。</returns>
        internal bool UsesBoard(HObject board)
        {
            return originalBoard != null && ReferenceEquals(originalBoard, board);
        }

        /// <summary>为后台验收准备独立使用的配对，使界面移除或释放数据时不会中途释放工作线程的图像。</summary>
        /// <returns>调用方负责释放的配对。无图像资源的离线配对可直接复用。</returns>
        /// <remarks>应在源配对仍有效时调用。</remarks>
        internal LightPlaneAcceptancePair CopyForMeasurement()
        {
            return boardImage == null ? this : new LightPlaneAcceptancePair(Name, boardImage, profileImage, originalBoard);
        }

        /// <summary>读取离线配对，或获取内存配对的只读图像引用用于检测和计算。</summary>
        /// <param name="board">成功时返回板图，由调用方释放。</param>
        /// <param name="profile">成功时返回同一组的激光图，由调用方释放。</param>
        /// <exception cref="FileNotFoundException">离线配对的任一文件缺失时抛出。</exception>
        /// <remarks>在配对有效期间调用。取得激光图失败时释放已取得的板图，传播错误。</remarks>
        internal void OpenImages(out HImage board, out HImage profile)
        {
            if (boardImage == null && (!File.Exists(BoardPath) || !File.Exists(ProfilePath)))
            {
                string missing = File.Exists(BoardPath) ? ProfilePath : BoardPath;
                throw new FileNotFoundException("找不到配对图像：" + missing, missing);
            }

            board = boardImage == null ? new HImage(BoardPath) : new HImage(boardImage);
            try
            {
                profile = profileImage == null ? new HImage(ProfilePath) : new HImage(profileImage);
            }
            catch
            {
                board.Dispose();
                throw;
            }
        }

        /// <summary>释放配对自己的图像引用，文件型配对无需释放图像。调用后仍可使用来源信息。</summary>
        /// <remarks>由拥有该配对的界面或后台任务在结束使用后调用。不会释放主窗口原图对象。</remarks>
        public void Dispose()
        {
            boardImage?.Dispose();
            profileImage?.Dispose();
        }
    }

    /// <summary>
    /// 保存固定相机内参和光平面下逐姿态计算的批次快照，并生成包含逐点记录的 CSV。
    /// 运行中每组单独创建 HALCON 定位模型。返回的快照只持有托管数据，可在计算结束后交给界面显示。
    /// </summary>
    internal sealed class LightPlaneAcceptance
    {
        /// <summary>界面与 CSV 共用的汇总列，与逐姿态汇总及整批 Z 汇总的列序一致。</summary>
        internal static readonly string[] SummaryHeaders =
        {
            "姿态", "状态", "失败原因", "有效点", "剔除点",
            "Z 均值 mm", "Z RMS mm", "Z 绝对 P95 mm", "Z 最大绝对值 mm",
            "板面均值 mm", "板面 RMS mm", "板面绝对 P95 mm", "板面最大绝对值 mm",
            "射线均值 mm", "射线 RMS mm", "射线绝对 P95 mm", "射线最大绝对值 mm",
            "行范围 px", "列范围 px", "板面相机 Z mm", "光面相机 Z mm", "板图", "激光图"
        };

        /// <summary>汇总数据中有效点总数所在的列索引。</summary>
        internal const int ValidPointCountColumn = 3;

        /// <summary>汇总数据中 Z 统计的起始列索引，从此列起依次为均值、RMS、绝对 P95 和最大绝对值。</summary>
        internal const int ZStatisticsColumn = 5;

        /// <summary>计算时使用的图像批次来源说明，来自用户对拟合数据来源的确认。</summary>
        internal readonly string Provenance;

        /// <summary>按输入顺序保存每组数据的测量结果或失败原因，包括缺少配对文件的组。</summary>
        internal readonly IReadOnlyList<PoseResult> Poses;

        /// <summary>计算完成后保留的整批 Z 统计行。无有效点时保留点数及状态，误差项为空。</summary>
        internal readonly IReadOnlyList<object> BatchZSummary;

        /// <summary>界面加载外参的路径。使用界面标定结果时为空。</summary>
        private readonly string planePath;

        /// <summary>界面加载内参的路径。未记录参数文件来源时为空。</summary>
        private readonly string cameraPath;

        /// <summary>计算时使用的板描述文件路径。</summary>
        private readonly string descriptionPath;

        /// <summary>传入板区激光中心提取流程的有效灰度下限。</summary>
        private readonly int minGray;

        /// <summary>待验光平面在相机坐标系中的原点，单位为毫米。</summary>
        internal readonly Point3D PlaneOrigin;

        /// <summary>光平面局部 X 轴在相机坐标系中的单位向量。</summary>
        internal readonly Vector3D PlaneAxisX;

        /// <summary>光平面局部 Y 轴在相机坐标系中的单位向量。</summary>
        internal readonly Vector3D PlaneAxisY;

        /// <summary>本次计算使用的 HALCON 位姿，前三项以米记录，最后一项为位姿类型。</summary>
        private readonly double[] planeValues;

        /// <summary>
        /// 保存本次计算采用的参数、光平面几何和逐姿态结果，并从各姿态有效点生成整批 Z 统计。
        /// </summary>
        /// <param name="plane">借用的 HALCON 位姿，平移单位为米，构造时复制数值。</param>
        /// <param name="lightToCamera">借用的光平面到相机的 3×4 齐次矩阵。</param>
        /// <param name="planePath">若位姿是加载的，为对应文件路径。界面标定生成时可为空。</param>
        /// <param name="cameraPath">界面已加载的内参文件路径。无来源路径时可为空。</param>
        /// <param name="descriptionPath">实际使用的标定板描述文件路径。</param>
        /// <param name="minGray">实际使用的正整数激光灰度下限。</param>
        /// <param name="independent">为真时，使用方已确认批次未参与待验光平面的拟合。</param>
        /// <param name="poses">交给快照后不再修改的姿态结果。</param>
        /// <param name="includesFitImages">为真时，批次包含当前外参的已知拟合图像，报告标记为回归检查。</param>
        private LightPlaneAcceptance(HTuple plane, HTuple lightToCamera, string planePath, string cameraPath,
            string descriptionPath, int minGray, bool independent, IReadOnlyList<PoseResult> poses, bool includesFitImages)
        {
            this.planePath = planePath;
            this.cameraPath = cameraPath;
            this.descriptionPath = descriptionPath;
            this.minGray = minGray;
            planeValues = Enumerable.Range(0, 7).Select(i => plane[i].D).ToArray();
            // 矩阵的前两列为光平面切向轴，末列是以米计的相机坐标原点。
            PlaneAxisX = new Vector3D(lightToCamera[0].D, lightToCamera[4].D, lightToCamera[8].D);
            PlaneAxisY = new Vector3D(lightToCamera[1].D, lightToCamera[5].D, lightToCamera[9].D);
            PlaneOrigin = new Point3D(lightToCamera[3].D * 1000, lightToCamera[7].D * 1000, lightToCamera[11].D * 1000);
            Provenance = includesFitImages ? "回归检查（含当前拟合图像）" :
                independent ? "独立验收（操作者确认）" : "回归检查 / 独立性未确认";
            Poses = poses;
            BatchZSummary = Array.AsReadOnly(CreateBatchZSummary(poses));
        }

        /// <summary>
        /// 使用主窗口传入的固定相机内参和光平面，为每组图像独立估计标定板位姿和计算双平面误差。
        /// 批次参数无效时终止，单组图像或几何错误记录在该姿态后继续。
        /// </summary>
        /// <param name="plane">借用的光平面相对相机位姿，平移单位为米。</param>
        /// <param name="camera">借用的带畸变参数的 HALCON area_scan_division 内参。</param>
        /// <param name="planePath">加载界面外参所用的文件路径，标定生成的位姿可传空值，仅用于报告。</param>
        /// <param name="cameraPath">界面加载内参所用的文件路径，可传空值，仅用于报告。</param>
        /// <param name="descriptionPath">与实物匹配、以米描述的 HALCON 标定板文件路径。</param>
        /// <param name="minGray">激光提取灰度下限，0 按 1 处理。</param>
        /// <param name="independent">是否已有来自操作者的独立数据确认。</param>
        /// <param name="pairs">需要验算的图像配对，调用期间保持集合、图像引用及文件内容有效。</param>
        /// <param name="includesFitImages">是否包含当前光平面的已知拟合图像。为真时报告标记为回归检查。</param>
        /// <returns>包含成功组与失败组的结果及场景快照。</returns>
        /// <exception cref="InvalidDataException">相机内参模型与项目使用的相机模型不符，或光平面位姿无效。</exception>
        /// <remarks>可在后台线程运行，调用方负责保持内参和位姿元组有效。文件仅以只读方式访问。</remarks>
        internal static LightPlaneAcceptance Run(HTuple plane, HTuple camera, string planePath, string cameraPath,
            string descriptionPath, int minGray, bool independent, IReadOnlyList<LightPlaneAcceptancePair> pairs,
            bool includesFitImages = false)
        {
            if (camera.Length != 9 || camera[0].Type != HTupleType.STRING || camera[0].S != "area_scan_division")
            {
                throw new InvalidDataException("请在主窗口加载 area_scan_division 模型的 HALCON 相机内参。");
            }
            if (plane.Length != 7 || Enumerable.Range(0, 7).Any(i => !IsFinite(plane[i].D)))
            {
                throw new InvalidDataException("待验光平面位姿含无效数值。");
            }

            HOperatorSet.PoseToHomMat3d(plane, out HTuple lightToCamera);
            using (lightToCamera)
            using (HTuple empty = new HTuple())
            {
                int effectiveGray = Math.Max(1, minGray);
                var poses = new List<PoseResult>(pairs.Count);
                // 先校验批次参数。每组定位使用自己的模型，避免使用上一组的观察结果。
                using (HCalibData calibration = new HCalibData("calibration_object", 1, 1))
                {
                    calibration.SetCalibDataCamParam(0, empty, new HCamPar(camera));
                    calibration.SetCalibDataCalibObject(0, descriptionPath);
                }
                foreach (LightPlaneAcceptancePair pair in pairs)
                {
                    try
                    {
                        poses.Add(MeasurePose(pair, descriptionPath, camera, plane, lightToCamera, effectiveGray));
                    }
                    catch (Exception ex) when (ex is HalconException || ex is IOException || ex is InvalidDataException ||
                        ex is UnauthorizedAccessException || ex is ArgumentException)
                    {
                        poses.Add(new PoseResult(pair, ex.Message, 0, Array.Empty<PointResult>()));
                    }
                }

                return new LightPlaneAcceptance(plane, lightToCamera, planePath, cameraPath, descriptionPath, effectiveGray,
                    independent, poses.AsReadOnly(), includesFitImages);
            }
        }

        /// <summary>
        /// 读取一组图，检查像素尺寸，使用固定内参独立定位板面并提取板区激光中心。
        /// 对同一批像素分别反投影到板面和已保存的光平面，然后计算误差。
        /// </summary>
        /// <param name="pair">当前静止板位的两幅图像，可以来自文件或主窗口内存。</param>
        /// <param name="descriptionPath">实际标定板描述文件路径。</param>
        /// <param name="camera">借用的固定相机内参，像素约定适用于两张图。</param>
        /// <param name="lightPose">借用的光平面相对相机位姿，平移单位为米。</param>
        /// <param name="lightToCamera">借用的由 lightPose 转换的齐次矩阵。</param>
        /// <param name="minGray">正整数激光灰度下限。</param>
        /// <returns>一组的有效点及其误差，无有效点时含失败说明。</returns>
        /// <exception cref="FileNotFoundException">离线板图或激光图文件缺失。</exception>
        /// <exception cref="InvalidDataException">板图和激光图的尺寸不一致，或与选定内参不匹配。</exception>
        /// <remarks>图像和临时定位模型均在返回前释放，HALCON 算子错误交由批次调用方记录。</remarks>
        private static PoseResult MeasurePose(LightPlaneAcceptancePair pair, string descriptionPath, HTuple camera,
            HTuple lightPose, HTuple lightToCamera, int minGray)
        {
            pair.OpenImages(out HImage board, out HImage profile);
            using (board)
            using (profile)
            using (HTuple empty = new HTuple())
            using (HTuple gray = new HTuple(minGray))
            {
                board.GetImageSize(out int boardWidth, out int boardHeight);
                profile.GetImageSize(out int profileWidth, out int profileHeight);
                if (boardWidth != profileWidth || boardHeight != profileHeight)
                {
                    throw new InvalidDataException("板图和激光图尺寸不同。");
                }
                if (boardWidth != camera[7].I || boardHeight != camera[8].I)
                {
                    throw new InvalidDataException($"图像尺寸 {boardWidth}×{boardHeight} 与内参尺寸 {camera[7].I}×{camera[8].I} 不同。");
                }

                // 板定位和反投影均使用原图及同一份含畸变的内参。板区掩膜只改变灰度。
                HOperatorSet.CreateCalibData("calibration_object", 1, 1, out HTuple calibration);
                using (calibration)
                {
                    try
                    {
                        HOperatorSet.SetCalibDataCamParam(calibration, 0, empty, camera);
                        HOperatorSet.SetCalibDataCalibObject(calibration, 0, descriptionPath);
                        LightPlaneImageProcessing.FindBoardObservation(board, calibration, 0, out HTuple markRows,
                            out HTuple markColumns, out HTuple boardPose);
                        using (markRows)
                        using (markColumns)
                        using (boardPose)
                        using (HObject masked = LightPlaneImageProcessing.MaskOutsideBoard(profile, board, markRows, markColumns))
                        {
                            LightPlaneImageProcessing.ExtractProfilePixels(masked, gray, out HTuple rows, out HTuple columns);
                            using (rows)
                            using (columns)
                            {
                                if (rows.Length == 0)
                                {
                                    return new PoseResult(pair, "板区内未提取到有效的近水平激光线。", 0, Array.Empty<PointResult>());
                                }
                                return CompareIntersections(pair, camera, boardPose, lightPose, lightToCamera, rows, columns);
                            }
                        }
                    }
                    finally
                    {
                        HOperatorSet.ClearCalibData(calibration);
                    }
                }
            }
        }

        /// <summary>
        /// 对同一组像素分别求与两个平面的交点，转到相机坐标并计算板面法向偏差及射线方向三维差。
        /// 交点须有限且在相机前方。有效点按共同像素索引配对，剔除数保留在姿态汇总中。
        /// </summary>
        /// <param name="pair">当前姿态的图像来源。</param>
        /// <param name="camera">借用的相机内参，含图像畸变描述。</param>
        /// <param name="boardPose">借用的板面相对相机位姿，平移单位为米。</param>
        /// <param name="lightPose">借用的待验光平面相对相机位姿，平移单位为米。</param>
        /// <param name="lightToCamera">借用的光平面到相机坐标的齐次矩阵。</param>
        /// <param name="rows">亚像素激光行坐标，单位为像素，至少一个。</param>
        /// <param name="columns">与行逐点对应的激光列坐标，单位为像素。</param>
        /// <returns>当前姿态的测量结果，全部交点无效时带有失败说明。</returns>
        private static PoseResult CompareIntersections(LightPlaneAcceptancePair pair, HTuple camera, HTuple boardPose,
            HTuple lightPose, HTuple lightToCamera, HTuple rows, HTuple columns)
        {
            HOperatorSet.PoseToHomMat3d(boardPose, out HTuple boardToCamera);
            using (boardToCamera)
            {
                Point3D[] reference = GetCameraIntersections(camera, boardPose, boardToCamera, rows, columns);
                Point3D[] reconstructed = GetCameraIntersections(camera, lightPose, lightToCamera, rows, columns);
                // 矩阵第三列是局部 +Z 轴在相机坐标中的单位向量。两个交点相减可消去板面原点。
                var normal = new Vector3D(boardToCamera[2].D, boardToCamera[6].D, boardToCamera[10].D);
                var lightNormal = new Vector3D(lightToCamera[2].D, lightToCamera[6].D, lightToCamera[10].D);
                var points = new List<PointResult>(rows.Length);
                for (int i = 0; i < rows.Length; i++)
                {
                    Point3D boardPoint = reference[i];
                    Point3D lightPoint = reconstructed[i];
                    if (boardPoint.Z <= 0 || lightPoint.Z <= 0)
                    {
                        continue;
                    }
                    // 透视射线从相机原点出发。近似平行时，像素反投影的微小舍入也会产生极远的伪交点。
                    Vector3D direction = (Vector3D)boardPoint;
                    double parallelLimit = 1e-6 * direction.Length;
                    if (Math.Abs(Vector3D.DotProduct(normal, direction)) <= parallelLimit ||
                        Math.Abs(Vector3D.DotProduct(lightNormal, direction)) <= parallelLimit)
                    {
                        continue;
                    }

                    // 面阵透视相机的正向射线随相机 Z 增大而远离相机。长度取两个交点的欧氏距离。
                    Vector3D delta = lightPoint - boardPoint;
                    double boardError = Vector3D.DotProduct(normal, delta);
                    double rayError = delta.Z < 0 ? -delta.Length : delta.Length;
                    if (IsFinite(boardError) && IsFinite(rayError))
                    {
                        points.Add(new PointResult(rows[i].D, columns[i].D, boardPoint, lightPoint, boardError, rayError));
                    }
                }

                string error = points.Count == 0 ? "两平面无有效的相机前方共同交点。" : string.Empty;
                return new PoseResult(pair, error, rows.Length - points.Count, points.AsReadOnly());
            }
        }

        /// <summary>
        /// 复用标定流程的像素反投影，将平面局部交点变换到相机坐标系并转成毫米。
        /// </summary>
        /// <param name="camera">借用的固定相机内参。</param>
        /// <param name="pose">借用的平面相对相机位姿，平移单位为米。</param>
        /// <param name="toCamera">借用的由 pose 转换的齐次矩阵。</param>
        /// <param name="rows">图像亚像素行坐标，单位为像素。</param>
        /// <param name="columns">与行坐标等长的图像列坐标，单位为像素。</param>
        /// <returns>与输入像素等长的相机坐标交点，单位为毫米。交点有效性由调用方检查。</returns>
        private static Point3D[] GetCameraIntersections(HTuple camera, HTuple pose, HTuple toCamera,
            HTuple rows, HTuple columns)
        {
            LightPlaneImageProcessing.ProjectToPlane(camera, pose, rows, columns,
                out HTuple localX, out HTuple localY, out HTuple localZ);
            using (localX)
            using (localY)
            using (localZ)
            {
                HOperatorSet.AffineTransPoint3d(toCamera, localX, localY, localZ,
                    out HTuple x, out HTuple y, out HTuple z);
                using (x)
                using (y)
                using (z)
                {
                    var points = new Point3D[rows.Length];
                    for (int i = 0; i < points.Length; i++)
                    {
                        points[i] = new Point3D(x[i].D * 1000, y[i].D * 1000, z[i].D * 1000);
                    }
                    return points;
                }
            }
        }

        /// <summary>
        /// 判断几何计算值是否为有限实数，用于排除无定义、溢出和无穷交点。
        /// </summary>
        /// <param name="value">待检查的数值。</param>
        /// <returns>非 NaN 且非正负无穷时为真。</returns>
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        /// <summary>
        /// 导出参数来源、逐姿态及整批 Z 汇总、逐点相机坐标和偏差，使用 UTF-8 BOM 和不变的小数格式。
        /// </summary>
        /// <param name="path">所选的 CSV 输出路径。若文件已存在，调用方应先确认覆盖。</param>
        /// <exception cref="ArgumentException">输出扩展名不是 .csv 或与本次参数文件路径重合。</exception>
        /// <remarks>写入同目录的临时文件再移动或替换，失败时清理本次创建的临时文件。</remarks>
        internal void ExportCsv(string path)
        {
            string fullPath = Path.GetFullPath(path);
            if (!string.Equals(Path.GetExtension(fullPath), ".csv", StringComparison.OrdinalIgnoreCase) ||
                new[] { planePath, cameraPath, descriptionPath }.Where(input => !string.IsNullOrEmpty(input)).Any(input =>
                    string.Equals(fullPath, Path.GetFullPath(input), StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("请选择与输入参数文件不同的 .csv 输出路径。", nameof(path));
            }

            string temporaryPath = Path.Combine(Path.GetDirectoryName(fullPath), Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var file = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write))
                using (var writer = new StreamWriter(file, new UTF8Encoding(true)))
                {
                    WriteCsvRow(writer, "数据来源", Provenance);
                    WriteCsvRow(writer, "光平面", planePath ?? "主窗口标定结果");
                    WriteCsvRow(writer, "光平面位姿（HALCON 米／角度或旋转向量／类型）");
                    WriteCsvRow(writer, planeValues.Cast<object>().ToArray());
                    WriteCsvRow(writer, "相机内参", cameraPath ?? "主窗口内参");
                    WriteCsvRow(writer, "标定板描述", descriptionPath);
                    WriteCsvRow(writer, "激光灰度下限", minGray);
                    WriteCsvRow(writer, "判定方式", "测量统计，未设置验收限值");
                    WriteCsvRow(writer, "偏差符号", "相机 Z 为光面 Z 减板面 Z，板面按标定板局部 Z 正向，射线按远离相机为正");
                    writer.WriteLine();
                    WriteCsvRow(writer, SummaryHeaders);
                    foreach (PoseResult pose in Poses)
                    {
                        WriteCsvRow(writer, pose.GetSummaryValues());
                    }
                    WriteCsvRow(writer, BatchZSummary.ToArray());
                    writer.WriteLine();
                    WriteCsvRow(writer, "姿态", "板图", "行 px", "列 px", "板面 X mm", "板面 Y mm", "板面 Z mm",
                        "光面 X mm", "光面 Y mm", "光面 Z mm", "相机 Z 偏差 mm", "板面带符号偏差 mm", "沿射线带符号差 mm");
                    foreach (PoseResult pose in Poses)
                    {
                        foreach (PointResult point in pose.Points)
                        {
                            WriteCsvRow(writer, pose.Pair.Name, pose.Pair.BoardPath, point.Row, point.Column,
                                point.Board.X, point.Board.Y, point.Board.Z, point.Light.X, point.Light.Y, point.Light.Z,
                                point.ZError, point.BoardError, point.RayError);
                        }
                    }
                }

                if (File.Exists(fullPath))
                {
                    string backupPath = temporaryPath + ".bak";
                    File.Replace(temporaryPath, fullPath, backupPath, ignoreMetadataErrors: true);
                    File.Delete(backupPath);
                }
                else
                {
                    File.Move(temporaryPath, fullPath);
                }
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }

        /// <summary>
        /// 写入一行 CSV。数值以不变区域格式输出，文本统一转义并阻止电子表格将外部文件名作为公式求值。
        /// </summary>
        /// <param name="writer">借用的已打开文本写入器，由调用方关闭。</param>
        /// <param name="values">按列依次输出的值，空值输出为空字段。</param>
        private static void WriteCsvRow(TextWriter writer, params object[] values)
        {
            writer.WriteLine(string.Join(",", values.Select(value =>
            {
                if (value is string entry)
                {
                    string trimmed = entry.TrimStart();
                    if (trimmed.Length > 0 && "=+-@".IndexOf(trimmed[0]) >= 0)
                    {
                        entry = "'" + entry;
                    }
                    return "\"" + entry.Replace("\"", "\"\"") + "\"";
                }
                return Convert.ToString(value, CultureInfo.InvariantCulture);
            })));
        }

        /// <summary>
        /// 合并各姿态的有效点，以每个点的带符号相机 Z 偏差计算批次均值、RMS、绝对 P95 和最大绝对值。
        /// 以逐点样本为统计对象，使每个姿态对批次的贡献与其有效点数一致。
        /// </summary>
        /// <param name="poses">本次验收的逐姿态结果，失败或无有效点的姿态提供空点集。</param>
        /// <returns>按 SummaryHeaders 排列的整批汇总行。无有效点时 Z 统计字段为空。</returns>
        private static object[] CreateBatchZSummary(IReadOnlyList<PoseResult> poses)
        {
            int pointCount = poses.Sum(pose => pose.Points.Count);
            var values = new object[SummaryHeaders.Length];
            values[0] = "整批 Z 汇总";
            values[1] = pointCount > 0 ? "汇总" : "无有效点";
            values[ValidPointCountColumn] = pointCount;
            if (pointCount > 0)
            {
                WriteStatistics(poses.SelectMany(pose => pose.Points).Select(point => point.ZError), values, ZStatisticsColumn);
            }
            return values;
        }

        /// <summary>
        /// 计算带符号均值、RMS、绝对值 P95 和最大绝对值，并按此顺序填入汇总栏。
        /// 绝对 P95 使用最近秩法，即升序绝对值中第 ceil(0.95 × 样本数) 个元素。
        /// </summary>
        /// <param name="errors">非空的有限偏差序列，单位为毫米。</param>
        /// <param name="values">用于接收统计值的汇总行。</param>
        /// <param name="start">首个统计值写入的列索引，从该列起需至少保留四列。</param>
        private static void WriteStatistics(IEnumerable<double> errors, object[] values, int start)
        {
            double[] signed = errors.ToArray();
            double[] absolute = signed.Select(Math.Abs).ToArray();
            Array.Sort(absolute);
            double maximum = absolute[absolute.Length - 1];
            // 先缩放到 [-1, 1]，避免有限偏差在累计或平方时溢出。
            double[] scaled = maximum == 0 ? signed : signed.Select(value => value / maximum).ToArray();
            values[start] = maximum * scaled.Average();
            values[start + 1] = maximum * Math.Sqrt(scaled.Average(value => value * value));
            values[start + 2] = absolute[(int)Math.Ceiling(0.95 * absolute.Length) - 1];
            values[start + 3] = maximum;
        }

        /// <summary>
        /// 单一激光像素在两个平面上的共同有效交点。坐标和误差均以毫米记录，字段在构造后保持不变。
        /// </summary>
        internal struct PointResult
        {
            /// <summary>图像行坐标，单位为像素，保留亚像素值。</summary>
            internal readonly double Row;
            /// <summary>图像列坐标，单位为像素，包含光切测量窗口的列偏移。</summary>
            internal readonly double Column;
            /// <summary>板面交点在相机坐标系中的位置，单位为毫米。</summary>
            internal readonly Point3D Board;
            /// <summary>待验光面交点在相机坐标系中的位置，单位为毫米。</summary>
            internal readonly Point3D Light;
            /// <summary>光面交点到板面的带符号距离，板局部 +Z 为正。</summary>
            internal readonly double BoardError;
            /// <summary>两交点沿射线的有向三维距离，远离相机为正。</summary>
            internal readonly double RayError;
            /// <summary>相机 Z 轴的带符号偏差，等于光面交点 Z 减板面交点 Z，单位为毫米。</summary>
            internal double ZError => Light.Z - Board.Z;

            /// <summary>记录同一像素的两个有效交点及其已经计算好的偏差。</summary>
            /// <param name="row">实际图像行，单位为像素。</param>
            /// <param name="column">实际图像列，单位为像素。</param>
            /// <param name="board">有限且位于相机前方的板面交点，单位为毫米。</param>
            /// <param name="light">有限且位于相机前方的光面交点，单位为毫米。</param>
            /// <param name="boardError">板面带符号距离，单位为毫米。</param>
            /// <param name="rayError">沿射线带符号距离，单位为毫米。</param>
            internal PointResult(double row, double column, Point3D board, Point3D light, double boardError, double rayError)
            {
                Row = row;
                Column = column;
                Board = board;
                Light = light;
                BoardError = boardError;
                RayError = rayError;
            }
        }

        /// <summary>
        /// 保存一个姿态的数据来源、失败说明和有效点集合。有效点数为空时不产生误差统计。
        /// 剔除点数只统计已提取但未获得两个有效交点的像素。
        /// </summary>
        internal sealed class PoseResult
        {
            /// <summary>当前姿态的板图和激光图来源。</summary>
            internal readonly LightPlaneAcceptancePair Pair;
            /// <summary>失败原因，成功统计时为空字符串。</summary>
            internal readonly string Error;
            /// <summary>供汇总和导出使用的逐点数据，构造后只读。</summary>
            internal readonly IReadOnlyList<PointResult> Points;
            /// <summary>已提取但未得到两处有效交点的点数。</summary>
            private readonly int rejected;

            /// <summary>保存一个姿态的测量结果或失败说明。</summary>
            /// <param name="pair">当前组的图像来源。</param>
            /// <param name="error">空表示完成测量，有内容时说明失败原因。</param>
            /// <param name="rejected">被剔除的点数，非负整数。</param>
            /// <param name="points">有效点的只读集合，失败组使用空集合。</param>
            internal PoseResult(LightPlaneAcceptancePair pair, string error, int rejected, IReadOnlyList<PointResult> points)
            {
                Pair = pair;
                Error = error;
                this.rejected = rejected;
                Points = points;
            }

            /// <summary>
            /// 根据实际有效点计算相机 Z、板面和射线偏差统计以及行、列和深度覆盖。
            /// RMS 与百分位均基于逐点样本，成功状态仅表示已完成统计。
            /// </summary>
            /// <returns>与 SummaryHeaders 顺序一致的行，失败组的误差和覆盖字段为空。</returns>
            internal object[] GetSummaryValues()
            {
                var values = new object[SummaryHeaders.Length];
                values[0] = Pair.Name;
                values[1] = Error.Length == 0 ? "已测量" : "失败";
                values[2] = Error;
                values[ValidPointCountColumn] = Points.Count;
                values[4] = rejected;
                values[21] = Pair.BoardPath;
                values[22] = Pair.ProfilePath;
                if (Points.Count > 0)
                {
                    WriteStatistics(Points.Select(point => point.ZError), values, ZStatisticsColumn);
                    WriteStatistics(Points.Select(point => point.BoardError), values, 9);
                    WriteStatistics(Points.Select(point => point.RayError), values, 13);
                    values[17] = FormatRange(Points.Select(point => point.Row));
                    values[18] = FormatRange(Points.Select(point => point.Column));
                    values[19] = FormatRange(Points.Select(point => point.Board.Z));
                    values[20] = FormatRange(Points.Select(point => point.Light.Z));
                }
                return values;
            }

            /// <summary>格式化实际覆盖区间的两个端点，保留三位小数用于浏览。</summary>
            /// <param name="values">非空的像素坐标或相机 Z 序列，所有值单位一致。</param>
            /// <returns>以不变区域格式显示的最小值至最大值。</returns>
            private static string FormatRange(IEnumerable<double> values)
            {
                return string.Format(CultureInfo.InvariantCulture, "{0:F3} 至 {1:F3}", values.Min(), values.Max());
            }
        }
    }
}

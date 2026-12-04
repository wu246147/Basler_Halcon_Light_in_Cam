using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;
using Forms = System.Windows.Forms;
using WpfDock = System.Windows.Controls.Dock;

namespace BaslerCamera
{
    /// <summary>
    /// 用 WinForms ElementHost 承载标定和验收共用的 Helix 场景。相机光心为原点，空间坐标以毫米表示。
    /// 场景建立后允许改变观察视角。控件由主窗口的三维页接管，并在 UI 线程释放。
    /// </summary>
    internal sealed class LightPlanePreviewControl : Forms.UserControl
    {
        /// <summary>绘制光平面和点组、执行取景和鼠标操作的 Helix 视口。</summary>
        private readonly HelixViewport3D viewport;

        /// <summary>
        /// 根据光平面和非空点组创建场景。验收按姿态着色绘制板面参考点，并显示光面重建点。
        /// </summary>
        /// <param name="pointGroups">按姿态分组的参考点，或单组标定拟合点。集合和各组均须非空，各点坐标以毫米表示。</param>
        /// <param name="planeOrigin">光平面原点在相机坐标系中的位置，单位为毫米。</param>
        /// <param name="planeAxisX">光平面局部 X 轴在相机坐标系中的单位向量。</param>
        /// <param name="planeAxisY">光平面局部 Y 轴在相机坐标系中的单位向量，须与 X 轴正交。</param>
        /// <param name="reconstructed">验收用的光面交点集合，单位为毫米。标定预览时传空值。</param>
        /// <remarks>在 UI 线程创建，点集合加入视口后应保持不变。父控件负责管理此控件生命周期。</remarks>
        internal LightPlanePreviewControl(IReadOnlyList<Point3DCollection> pointGroups, Point3D planeOrigin,
            Vector3D planeAxisX, Vector3D planeAxisY, Point3DCollection reconstructed = null)
        {
            Dock = Forms.DockStyle.Fill;
            Color cameraColor = Color.FromRgb(102, 70, 177);
            Color planeColor = Color.FromRgb(21, 123, 154);
            Color pointColor = Color.FromRgb(184, 84, 16);
            Color reconstructionColor = Color.FromRgb(25, 44, 58);
            Color[] groupColors =
            {
                pointColor, Colors.Crimson, Colors.ForestGreen, Colors.RoyalBlue,
                Colors.MediumVioletRed, Colors.Teal, Colors.DarkGoldenrod, Colors.Indigo
            };
            var cameraUp = new Vector3D(0, -1, 0);
            viewport = new HelixViewport3D
            {
                Background = new SolidColorBrush(Color.FromRgb(237, 243, 248)),
                ModelUpDirection = cameraUp,
                DefaultCamera = new PerspectiveCamera(new Point3D(2, -1, -2), new Vector3D(-2, 1, 2), cameraUp, 45),
                ShowCoordinateSystem = true,
                ZoomExtentsWhenLoaded = true,
                RotateGesture = new MouseGesture(MouseAction.RightClick),
                PanGesture = new MouseGesture(MouseAction.MiddleClick)
            };
            viewport.Children.Add(new ModelVisual3D { Content = new AmbientLight(Colors.White) });

            IEnumerable<Point3D> points = pointGroups.SelectMany(group => group);
            if (reconstructed != null)
            {
                points = points.Concat(reconstructed);
            }
            ModelVisual3D plane = CreatePlane(points, planeOrigin, planeAxisX, planeAxisY, planeColor, out double sceneSize);
            AddCamera(cameraColor, sceneSize);
            viewport.Children.Add(plane);
            if (reconstructed != null)
            {
                viewport.Children.Add(new PointsVisual3D { Points = reconstructed, Color = reconstructionColor, Size = 2 });
            }
            for (int i = 0; i < pointGroups.Count; i++)
            {
                viewport.Children.Add(new PointsVisual3D
                {
                    Points = pointGroups[i],
                    Color = groupColors[i % groupColors.Length],
                    Size = 3
                });
            }

            var fitButton = new Button { Content = "适应窗口", Padding = new Thickness(12, 4, 12, 4) };
            fitButton.Click += FitView_Click;
            DockPanel.SetDock(fitButton, WpfDock.Right);

            var legend = new TextBlock { VerticalAlignment = VerticalAlignment.Center, FontSize = 13, TextWrapping = TextWrapping.Wrap };
            legend.Inlines.Add(new Run("● 相机光心及朝向（示意）  ") { Foreground = new SolidColorBrush(cameraColor) });
            legend.Inlines.Add(new Run("■ 光平面  ") { Foreground = new SolidColorBrush(planeColor) });
            if (reconstructed == null)
            {
                legend.Inlines.Add(new Run($"● 拟合点 {pointGroups[0].Count:N0} 个") { Foreground = new SolidColorBrush(pointColor) });
            }
            else
            {
                legend.Inlines.Add(new Run($"● 板面参考点（按 {pointGroups.Count} 个姿态着色）  "));
                legend.Inlines.Add(new Run("● 光面重建点") { Foreground = new SolidColorBrush(reconstructionColor) });
            }

            var toolbar = new DockPanel { Margin = new Thickness(14, 8, 14, 8) };
            toolbar.Children.Add(fitButton);
            toolbar.Children.Add(legend);
            DockPanel.SetDock(toolbar, WpfDock.Top);

            var status = new TextBlock
            {
                Margin = new Thickness(14, 8, 14, 8),
                TextWrapping = TextWrapping.Wrap,
                Text = $"相机坐标系（mm）  ·  光平面原点 ({planeOrigin.X:G6}, {planeOrigin.Y:G6}, {planeOrigin.Z:G6})  ·  右键旋转／中键平移／滚轮缩放"
            };
            DockPanel.SetDock(status, WpfDock.Bottom);

            var layout = new DockPanel { Background = Brushes.White };
            layout.Children.Add(toolbar);
            layout.Children.Add(status);
            layout.Children.Add(viewport);
            Controls.Add(new ElementHost { Dock = Forms.DockStyle.Fill, Child = layout });
        }

        /// <summary>
        /// 将采样点投影到光平面的局部坐标系，以投影范围和少量留边构造双面可见的半透明平面。
        /// </summary>
        /// <param name="points">相机坐标系中的场景点，单位为毫米。序列须非空，且各点坐标均为有限值。</param>
        /// <param name="origin">相机坐标系中的平面原点，单位为毫米。</param>
        /// <param name="axisX">相机坐标系中的平面局部 X 轴，须为单位向量。</param>
        /// <param name="axisY">相机坐标系中的平面局部 Y 轴，须为与 <paramref name="axisX"/> 正交的单位向量。</param>
        /// <param name="color">平面的轮廓颜色，面填充使用同色半透明画刷。</param>
        /// <param name="sceneSize">输出用于确定相机标记大小的参考尺度，单位为毫米。</param>
        /// <returns>包含平面网格与边框的可视对象，由调用方加入三维视口。</returns>
        private static ModelVisual3D CreatePlane(IEnumerable<Point3D> points, Point3D origin, Vector3D axisX, Vector3D axisY,
            Color color, out double sceneSize)
        {
            Rect bounds = Rect.Empty;
            foreach (Point3D point in points)
            {
                // 沿平面两条切向轴取分量。该投影只用于确定绘制范围，散点保留原始空间位置。
                Vector3D offset = point - origin;
                bounds.Union(new Point(Vector3D.DotProduct(offset, axisX), Vector3D.DotProduct(offset, axisY)));
            }

            double span = Math.Max(bounds.Width, bounds.Height);
            Point3D center = origin + axisX * (bounds.Left + bounds.Width / 2) + axisY * (bounds.Top + bounds.Height / 2);
            sceneSize = Math.Max(1.0, Math.Max(span, ((Vector3D)center).Length));

            // 最少保留 1 mm 边距，使采样点分布很窄时也能看清平面轮廓。
            double margin = Math.Max(span * 0.08, 1.0);
            bounds.Inflate(margin, margin);
            Point3D p0 = origin + axisX * bounds.Left + axisY * bounds.Top;
            Point3D p1 = origin + axisX * bounds.Right + axisY * bounds.Top;
            Point3D p2 = origin + axisX * bounds.Right + axisY * bounds.Bottom;
            Point3D p3 = origin + axisX * bounds.Left + axisY * bounds.Bottom;

            var mesh = new MeshBuilder();
            mesh.AddQuad(p0, p1, p2, p3);
            var material = new DiffuseMaterial(new SolidColorBrush(Color.FromArgb(54, color.R, color.G, color.B)));
            var surface = new GeometryModel3D(mesh.ToMesh(), material) { BackMaterial = material };
            surface.Freeze();

            var plane = new ModelVisual3D { Content = surface };
            plane.Children.Add(new LinesVisual3D
            {
                Color = color,
                Thickness = 1.5,
                Points = new Point3DCollection { p0, p1, p1, p2, p2, p3, p3, p0 }
            });
            return plane;
        }

        /// <summary>
        /// 在视口中绘制相机光心和朝向。光心位于相机坐标系原点，线框张开方向为 +Z，尺寸随场景尺度变化。
        /// </summary>
        /// <param name="color">相机光心和朝向线框共用的颜色。</param>
        /// <param name="sceneSize">场景的正参考尺度，单位为毫米，用于缩放相机示意图。</param>
        /// <remarks>在线框角点之间以线段连接，不从相机内参计算实际视场。须在视口所属的主界面线程调用。</remarks>
        private void AddCamera(Color color, double sceneSize)
        {
            double depth = sceneSize * 0.12;
            double halfWidth = depth * 0.45;
            double halfHeight = depth * 0.30;
            var origin = new Point3D();
            var p0 = new Point3D(-halfWidth, -halfHeight, depth);
            var p1 = new Point3D(halfWidth, -halfHeight, depth);
            var p2 = new Point3D(halfWidth, halfHeight, depth);
            var p3 = new Point3D(-halfWidth, halfHeight, depth);
            viewport.Children.Add(new SphereVisual3D { Center = origin, Radius = depth * 0.08, Fill = new SolidColorBrush(color) });
            viewport.Children.Add(new LinesVisual3D
            {
                Color = color,
                Thickness = 2,
                Points = new Point3DCollection { origin, p0, origin, p1, origin, p2, origin, p3, p0, p1, p1, p2, p2, p3, p3, p0 }
            });
        }

        /// <summary>
        /// 在预览界面线程重新取景，将相机标记和拟合区域纳入视口，保留当前观察方向。
        /// </summary>
        /// <param name="sender">触发操作的适应窗口按钮，处理过程无须读取该对象。</param>
        /// <param name="e">按钮的路由事件数据，处理过程无须读取其内容。</param>
        private void FitView_Click(object sender, RoutedEventArgs e)
        {
            viewport.ZoomExtents();
        }
    }
}

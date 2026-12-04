using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Basler.Pylon;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Media.Media3D;
using HalconDotNet;
using System.Drawing.Drawing2D;
using static BaslerCamera.MvCamera;
using System.Xml.Linq;
using static System.Windows.Forms.LinkLabel;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace BaslerCamera
{
    public partial class FormBaslerCam : Form
    {
        Cam cam = new Cam();
        HTuple hv_WindowHandle = null;
        bool _isAlter = false;
        HObject CheckImage = null;

        bool isMapImage = false;

        /// <summary>当前三维控件，由三维页持有。替换场景时释放旧控件。</summary>
        private LightPlanePreviewControl lightPlanePreview;
        /// <summary>当前场景来自验收时为真，验收批次失效时据此清除场景。</summary>
        private bool previewFromAcceptance;
        /// <summary>最后成功加载的 HALCON 内参文件路径，供 CSV 追溯。</summary>
        private string acceptanceCameraPath;
        /// <summary>当前外参来自文件时的路径，界面标定生成时为空。</summary>
        private string acceptancePlanePath;
        /// <summary>本次界面拟合实际使用的板图身份，使用弱引用避免额外保留原始图像。</summary>
        private IReadOnlyList<WeakReference<HObject>> currentFitBoards = Array.Empty<WeakReference<HObject>>();

        Stopwatch stopWatch = new Stopwatch();
        /// <summary>
        /// 创建可在 WinForms 设计器编辑的主窗口控件和布局。
        /// 窗体实际加载后才接入 HALCON 图像显示和验收回调。
        /// </summary>
        public FormBaslerCam()
        {
            InitializeComponent();
        }

        /// <summary>随图像显示区域尺寸变化更新 HALCON 子窗口，以像素为单位保留边框。</summary>
        /// <param name="sender">图像容器中的 HALCON 显示控件。</param>
        /// <param name="e">控件大小变化事件数据。</param>
        private void HWindowControl1_SizeChanged(object sender, EventArgs e)
        {
            HWindowControl hWindowControl1 = (HWindowControl)sender;
            HOperatorSet.SetWindowExtents(hv_WindowHandle, -1, -1, Math.Max(1, hWindowControl1.Width - 4),
                Math.Max(1, hWindowControl1.Height - 4));

        }

        private void btn_FindCam_Click(object sender, EventArgs e)
        {
            if (cam.Find(out string[] names, out string[] SNs,out string[] ManufacturerNames, out MV_CC_DEVICE_INFO[] DeviceList))
            {
                comboBox_CamID.Items.Clear();
                ShowMessage("找到" + DeviceList.Length + "个相机");
                comboBox_CamID.Items.AddRange(SNs);
            }
            else
            {
                ShowMessage(cam.ErrMsg, Color.Red);
            }
        }

        private void btn_OpenCam_Click(object sender, EventArgs e)
        {
            if ("" == comboBox_CamID.Text ? cam.Open() : cam.OpenBySN(comboBox_CamID.Text))
            {
                ButtonsEnable(true);
                ShowMessage(cam.Name + "相机打开成功");

            }
            else
            {
                ShowMessage(comboBox_CamID.Text + "相机打开失败:" + cam.ErrMsg, Color.Red);
            }
        }

        Dictionary<string, HObject> ImagesCalib = new Dictionary<string, HObject>();
        Dictionary<string, HObject> ImagesLight = new Dictionary<string, HObject>();
        int Image序号 = -1;
        /// <summary>
        /// 按主窗口设置采集板图和激光图，并将成功配对加入现有标定列表。
        /// </summary>
        /// <param name="sender">触发单次采集的控件。连续采集停止时可传空值。</param>
        /// <param name="e">按钮事件数据。连续采集停止时可传空值。</param>
        /// <remarks>在 UI 线程运行，图像采集成功后由标定列表接管图像。</remarks>
        private void btn_OneShot_Click(object sender, EventArgs e)
        {
            if (!TryCaptureLightPlanePair(out HImage board, out HImage profile, out string error))
            {
                ShowMessage(error, Color.Red);
                return;
            }

            Image序号++;
            string key = Image序号.ToString();
            ImagesCalib.Add(key, board);
            ImagesLight.Add(key, profile);
            listBox图像列表.Items.Add(key);
            listBox图像列表.SelectedIndex = listBox图像列表.Items.Count - 1;
        }

        /// <summary>
        /// 使用当前曝光和照明顺序在同一静止板位采集两帧，依次开启环形光和激光。
        /// 采集失败时释放已取得的图像并尝试关闭两路照明。
        /// </summary>
        /// <param name="board">成功时返回板图，由调用方释放。失败时为空。</param>
        /// <param name="profile">成功时返回激光图，由调用方释放。失败时为空。</param>
        /// <param name="error">失败步骤及相机错误信息，成功时为空字符串。</param>
        /// <returns>两次曝光设置及图像采集均成功时为真。</returns>
        /// <remarks>须在主窗口 UI 线程调用。采集期间保持板静止，避免同时使用相机的其他采集入口。</remarks>
        private bool TryCaptureLightPlanePair(out HImage board, out HImage profile, out string error)
        {
            board = null;
            profile = null;
            error = string.Empty;
            bool captured = false;
            try
            {
                cam.SetLine2Inverter(false);
                cam.SetLine1Inverter(false);
                Thread.Sleep(100);
                if (!cam.SetExposure((float)numericUpDown_time.Value))
                {
                    error = "板图曝光设置失败：" + cam.ErrMsg;
                    return false;
                }
                cam.SetLine2Inverter(true);
                if (!cam.OneShot(out board))
                {
                    error = "板图采集失败：" + cam.ErrMsg;
                    return false;
                }
                cam.SetLine2Inverter(false);
                Thread.Sleep(100);

                if (!cam.SetExposure((float)numericUpDown_lightTime.Value))
                {
                    error = "激光图曝光设置失败：" + cam.ErrMsg;
                    return false;
                }
                cam.SetLine1Inverter(true);
                if (!cam.OneShot(out profile))
                {
                    error = "激光图采集失败：" + cam.ErrMsg;
                    return false;
                }
                cam.SetLine1Inverter(false);
                Thread.Sleep(100);
                captured = true;
                return true;
            }
            finally
            {
                if (!captured)
                {
                    board?.Dispose();
                    profile?.Dispose();
                    board = null;
                    profile = null;
                    cam.SetLine1Inverter(false);
                    cam.SetLine2Inverter(false);
                }
            }
        }

        /// <summary>
        /// 在主窗口切换到光平面独立验收页，保留当前批次与图像页的状态。
        /// </summary>
        /// <param name="sender">触发操作的验收按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        private void buttonLightPlaneAcceptance_Click(object sender, EventArgs e)
        {
            viewTabs.SelectedTab = acceptanceTab;
        }

        /// <summary>主窗口的描述文件、灰度或内参模式变化后，让旧验收结果失效。</summary>
        /// <param name="sender">参数变化的主窗口控件。</param>
        /// <param name="e">控件变化事件数据。</param>
        private void AcceptanceParametersChanged(object sender, EventArgs e)
        {
            acceptancePanel.ResetParameters();
        }

        /// <summary>
        /// 在 UI 线程复制主窗口当前内参及完整精度外参，在后台对独立配对运行验证。
        /// 从只读外参栏对应的内部位姿复制，保留 HALCON 的姿态类型和未舍入的参数。
        /// </summary>
        /// <param name="independent">是否已确认这批配对未用于待验外参的拟合。</param>
        /// <param name="pairs">待测的只读配对列表，测量期间输入文件应保持稳定。</param>
        /// <returns>包含逐图误差与三维场景几何的验证快照。</returns>
        /// <exception cref="InvalidOperationException">主窗口缺少已加载的内参、有效外参或标定板描述时抛出。</exception>
        /// <remarks>位姿、内参与图像引用在计算完成或失败后释放，后台计算不访问控件。</remarks>
        private async Task<LightPlaneAcceptance> RunLightPlaneAcceptanceAsync(bool independent, IReadOnlyList<LightPlaneAcceptancePair> pairs)
        {
            if (LightInCamPose == null)
            {
                throw new InvalidOperationException("请先标定光平面，或通过主窗口的「加载外参」加载位姿。");
            }
            if (hv_CameraParameters == null || checkBox手动输入.Checked)
            {
                throw new InvalidOperationException("请在主窗口加载与图像匹配的相机内参。");
            }

            string description = textBox描述文件路径.Text.Trim();
            if (!File.Exists(description))
            {
                throw new InvalidOperationException("请在主窗口选择有效的标定板描述文件。");
            }

            description = Path.GetFullPath(description);
            string planePath = acceptancePlanePath;
            string cameraPath = acceptanceCameraPath;
            int minGray = (int)numericUpDown_提取阈值.Value;
            bool includesFitImages = currentFitBoards.Any(reference =>
                reference.TryGetTarget(out HObject board) && pairs.Any(pair => pair.UsesBoard(board)));
            using (HTuple plane = new HTuple(LightInCamPose))
            using (HTuple cameraType = new HTuple("area_scan_division"))
            using (HTuple camera = hv_CameraParameters.Length == 8
                ? cameraType.TupleConcat(hv_CameraParameters) : new HTuple(hv_CameraParameters))
            {
                var inputs = new List<LightPlaneAcceptancePair>(pairs.Count);
                try
                {
                    foreach (LightPlaneAcceptancePair pair in pairs)
                    {
                        inputs.Add(pair.CopyForMeasurement());
                    }
                    return await Task.Run(() => LightPlaneAcceptance.Run(plane, camera, planePath, cameraPath,
                        description, minGray, independent, inputs, includesFitImages)).ConfigureAwait(false);
                }
                finally
                {
                    foreach (LightPlaneAcceptancePair input in inputs)
                    {
                        input.Dispose();
                    }
                }
            }
        }

        /// <summary>
        /// 按主窗口图像列表的顺序取得现有完整配对，为新加入验收的图像建立独立引用。
        /// 重复点击时，仅添加尚未进入验收列表的板图及对应激光图。
        /// </summary>
        /// <param name="existingPairs">验收列表已有的配对，用于按主窗口板图对象识别重复项。</param>
        /// <returns>待加入的配对，调用方接管其图像引用。没有新配对时返回空集合。</returns>
        /// <remarks>必须在 UI 线程调用。建立图像引用失败时释放本次已建立的引用并报告错误。</remarks>
        private IReadOnlyList<LightPlaneAcceptancePair> SnapshotCurrentAcceptancePairs(IReadOnlyList<LightPlaneAcceptancePair> existingPairs)
        {
            var additions = new List<LightPlaneAcceptancePair>();
            try
            {
                foreach (string key in listBox图像列表.Items)
                {
                    if (ImagesCalib.TryGetValue(key, out HObject board) &&
                        ImagesLight.TryGetValue(key, out HObject profile) &&
                        !existingPairs.Any(pair => pair.UsesBoard(board)))
                    {
                        additions.Add(new LightPlaneAcceptancePair(key, board, profile));
                    }
                }
                return additions;
            }
            catch
            {
                foreach (LightPlaneAcceptancePair pair in additions)
                {
                    pair.Dispose();
                }
                throw;
            }
        }

        private void btn_KeepShot_Click(object sender, EventArgs e)
        {
            float exportTime = 0;
            if (checkBox_openFrontLight.Checked)
            {
                exportTime = (float)numericUpDown_time.Value;
            }
            else if (checkBox_openLight.Checked)
            {
                exportTime = (float)numericUpDown_lightTime.Value;
            }
            else
            {
                exportTime = (float)numericUpDown_time.Value;
            }

            if (btn_KeepShot.Text == "连续采集")
            {
                if (cam.SetExposure(exportTime))
                {
                    stopWatch.Reset();
                    stopWatch.Start();
                    cam.KeepShot(KeepShot);
                    ShowMessage("连续采集开始");
                    btn_KeepShot.Text = "停止采集";
                }
                else
                {
                    ShowMessage("曝光设置失败:" + cam.ErrMsg, Color.Red);
                }
            }
            else
            {
                cam.StopGrabbing();
                stopWatch.Stop();
                ShowMessage("相机采集停止,采集时间：" + stopWatch.ElapsedMilliseconds);
                btn_KeepShot.Text = "连续采集";

                btn_OneShot_Click(null, null);

                cam.SetLine2Inverter(checkBox_openFrontLight.Checked);
                cam.SetLine1Inverter(checkBox_openLight.Checked);

            }
        }
        void KeepShot(HObject ho_Image)
        {
            ShowCalibImage(ho_Image, false);
        }

        private void btn_CloseCam_Click(object sender, EventArgs e)
        {
            string name = cam.Name;
            cam.Close();
            ButtonsEnable(false);
            ShowMessage(name + "相机关闭");
        }

        private void btn_SetCamExposure_Click(object sender, EventArgs e)
        {
            if (cam.SetExposure((float)numericUpDown_time.Value))
            {
                ShowMessage("设置曝光：" + numericUpDown_time.Value);
            }
            else
            {
                ShowMessage("曝光设置失败:" + cam.ErrMsg, Color.Red);
            }
        }

        private void btn_GetCamExposure_Click(object sender, EventArgs e)
        {
            if (cam.GetExposure(out float exposure))
            {
                ShowMessage("曝光时间：" + exposure);
                numericUpDown_time.Value = (decimal)exposure;
            }
            else
            {
                ShowMessage("曝光时间获取失败：" + cam.ErrMsg, Color.Red);
            }
        }

        object olock = new object();
        List<string> listLogs = new List<string>();
        void ShowMessage(string message)
        {
            ShowMessage(message, Color.White);
        }
        void ShowMessage(string message, Color backColor)
        {
            DateTime now = DateTime.Now;
            string day = now.ToString("yyyy-MM-dd");
            string time = now.ToString("HH:mm:ss.fff");
            try
            {
                dataGridViewLog.BeginInvoke(new Action(() =>
                {
                    if (dataGridViewLog.Rows.Count >= 200)
                    {
                        dataGridViewLog.Rows.RemoveAt(199);
                    }
                    dataGridViewLog.Rows.Insert(0);
                    dataGridViewLog.Rows[0].Cells[0].Value = day + " " + time;
                    dataGridViewLog.Rows[0].Cells[1].Value = message;
                    dataGridViewLog.Rows[0].DefaultCellStyle.BackColor = backColor;
                }));
            }
            catch { }
            lock (olock)
            {
                try
                {
                    if (!Directory.Exists("RunLog"))
                    {
                        Directory.CreateDirectory("RunLog");
                    }
                    while (listLogs.Count > 0)
                    {
                        using (StreamWriter writer = new StreamWriter("RunLog\\" + day + ".log", true))
                        {
                            writer.WriteLine(listLogs[0]);
                            listLogs.RemoveAt(0);
                        }
                    }
                    using (StreamWriter writer = new StreamWriter("RunLog\\" + day + ".log", true))
                    {
                        writer.WriteLine(time + " " + message);
                    }
                }
                catch (Exception)//写入日志到文件失败，记录信息
                {
                    listLogs.Add(time + " " + message);
                }

                if (backColor == Color.Red)
                {
                    try
                    {
                        File.AppendAllText("Error.log", now.ToString("yyyy-MM-dd HH:mm:ss  ") + message + "\r\n\r\n");
                    }
                    catch { }
                }
            }
        }


        /// <summary>
        /// 在 HALCON 图像页按窗口比例显示图像。主界面主动显示图像时切到图像页，
        /// 相机后台帧更新仅刷新图像内容。
        /// </summary>
        /// <param name="hObject">借用的 HALCON 图像，调用期间须有效。为空时清除当前图像。</param>
        void ShowImage(HObject hObject)
        {
            if (hObject == null)
            {
                HOperatorSet.ClearWindow(hv_WindowHandle);
                return;
            }
            if (!viewTabs.InvokeRequired)
            {
                viewTabs.SelectedTab = imageTab;
            }
            //if (hObject is HImage)
            {
                HOperatorSet.GetImageSize(hObject, out HTuple w, out HTuple h);
                HTuple row, column, width, height;
                HOperatorSet.GetWindowExtents(hv_WindowHandle, out row, out column, out width, out height);

                double wndRatio = width.D / height.D;
                double imgRatio = w.D / h.D;
                int beginRow, beginCol, endRow, endCol;
                if (wndRatio > imgRatio)
                {
                    beginRow = 0;
                    endRow = (int)h.D;
                    beginCol = (int)((w.D - h.D * wndRatio) / 2d);
                    endCol = (int)(w.D - (w.D - h.D * wndRatio) / 2d);
                }
                else
                {
                    beginRow = (int)(-(w.D / wndRatio - h.D) / 2d);
                    endRow = (int)(h.D + (w.D / wndRatio - h.D) / 2d);
                    beginCol = 0;
                    endCol = (int)w.D;
                }

                HOperatorSet.SetPart(hv_WindowHandle, beginRow, beginCol, endRow, endCol);
            }
            HOperatorSet.DispObj(hObject, hv_WindowHandle);
        }
        void ShowHObject(HObject hObject)
        {
            if (hObject == null)
            {
                HOperatorSet.ClearWindow(hv_WindowHandle);
                return;
            }
            HOperatorSet.DispObj(hObject, hv_WindowHandle);
        }

        void ButtonsEnable(bool flag)
        {
            btn_CloseCam.Enabled = flag;
            btn_GetCamExposure.Enabled = flag;
            btn_KeepShot.Enabled = flag;
            btn_OneShot.Enabled = flag;
            btn_SetCamExposure.Enabled = flag;

            comboBox_CamID.Enabled = !flag;
            btn_OpenCam.Enabled = !flag;
        }

        private void comboBox_CamID_TextChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// 窗体实际加载时接入验收回调，并在设计器预留的图像容器中创建 HALCON 显示窗口。
        /// 设计器只加载固定控件，不创建 HALCON 原生窗口。
        /// </summary>
        /// <param name="sender">正在加载的主窗口。</param>
        /// <param name="e">窗体加载事件数据。</param>
        /// <remarks>在主窗口 STA 线程调用，图像宿主负责管理运行时创建的显示控件。</remarks>
        private void mainForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            ButtonsEnable(false);
            acceptancePanel.ConfigureRuntime(SnapshotCurrentAcceptancePairs, RunLightPlaneAcceptanceAsync,
                SetAcceptancePreview, () => viewTabs.SelectedTab = lightPlanePreviewTab);
            textBox描述文件路径.TextChanged += AcceptanceParametersChanged;
            numericUpDown_提取阈值.ValueChanged += AcceptanceParametersChanged;
            checkBox手动输入.CheckedChanged += AcceptanceParametersChanged;

            var imageWindow = new HWindowControl { Dock = DockStyle.Fill };
            imageHost.Controls.Add(imageWindow);
            // 即使设计器把默认页签调为验收页，也要先创建句柄供标定时叠加图像坐标。
            _ = imageWindow.Handle;
            imageWindow.WindowSize = imageWindow.Size;
            HOperatorSet.SetWindowAttr("background_color", "black");
            HOperatorSet.OpenWindow(-1, -1, Math.Max(1, imageWindow.Width - 4), Math.Max(1, imageWindow.Height - 4),
                imageWindow.HalconWindow, "", "", out hv_WindowHandle);
            imageWindow.SizeChanged += HWindowControl1_SizeChanged;
        }


        private void mainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                cam.Close();
                ShowMessage("关闭相机");
            }
            catch { }
        }

        private void FormBaslerCam_Paint(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;//抗锯齿

            GraphicsPath graphicsPath = new GraphicsPath();
            if (control.ClientRectangle.Width > 0 && control.ClientRectangle.Height > 0)
            {
                graphicsPath.AddRectangle(control.ClientRectangle);
                LinearGradientBrush brush = new LinearGradientBrush(control.ClientRectangle, Color.FromArgb(100, 212, 225), Color.FromArgb(100, 162, 225), LinearGradientMode.BackwardDiagonal);
                g.FillPath(brush, graphicsPath);
            }
        }

        private void checkBox手动输入_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox手动输入.Checked)
            {
                textBox像元宽.Enabled = true;
                textBox像元高.Enabled = true;
                textBox焦距.Enabled = true;
            }
            else
            {
                textBox像元宽.Enabled = false;
                textBox像元高.Enabled = false;
                textBox焦距.Enabled = false;
            }
        }
        /// <summary>选择 HALCON 内参文件，更新主窗口参数并使旧验收结果失效。</summary>
        /// <param name="sender">加载内参按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        /// <remarks>在 UI 线程运行，对话框取消或加载失败时保留当前界面参数。</remarks>
        private void button加载内参_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择要加载的文件";
            openFileDialog.Filter = "CamParam(*.cal)|*.cal";
            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                try
                {
                    HOperatorSet.ReadCamPar(openFileDialog.FileName, out hv_CameraParameters);
                    ShowCameraParameters();
                    acceptanceCameraPath = openFileDialog.FileName;
                    acceptancePanel.ResetParameters();

                }
                catch (Exception ex)
                {
                    ShowMessage($"加载内参{openFileDialog.FileName}失败：" + ex.Message, Color.Red);
                }
            }
            openFileDialog.Dispose();
        }
        private void button保存内参_Click(object sender, EventArgs e)
        {
            if (hv_CameraParameters != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Title = "选择要保存的位置";
                sfd.Filter = "CamParam(*.cal)|*.cal";
                sfd.FileName = "camparam.cal";
                if (DialogResult.OK == sfd.ShowDialog())
                {
                    try
                    {
                        string path = sfd.FileName;
                        HOperatorSet.WriteCamPar(hv_CameraParameters, path);
                        using (StreamWriter writer = new StreamWriter(Path.ChangeExtension(path, ".dat"), false, Encoding.UTF8))
                        {
                            writer.WriteLine($"Focus {hv_CameraParameters[1].D}");
                            writer.WriteLine($"Kappa {hv_CameraParameters[2].D}");
                            writer.WriteLine($"Sx {hv_CameraParameters[3].D}");
                            writer.WriteLine($"Sy {hv_CameraParameters[4].D}");
                            writer.WriteLine($"Cx {hv_CameraParameters[5].D}");
                            writer.WriteLine($"Cy {hv_CameraParameters[6].D}");
                            writer.WriteLine($"ImageWidth {hv_CameraParameters[7].D}");
                            writer.WriteLine($"ImageHeight {hv_CameraParameters[1].D}");
                            writer.Close();
                        }
                        ShowMessage("保存内参成功");
                    }
                    catch (Exception ex)
                    {
                        ShowMessage(ex.Message, Color.Red);
                    }
                }
                sfd.Dispose();
            }
        }
        private void button浏览描述文件_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择要加载的描述文件";
            openFileDialog.Filter = "描述文件|*.descr";
            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                textBox描述文件路径.Text = openFileDialog.FileName;
            }
            openFileDialog.Dispose();
        }



        private HTuple GetCalibHandle(HTuple imageW, HTuple imageH)
        {
            HTuple hv_StartParameters = new HTuple();
            if (checkBox手动输入.Checked)
            {
                try
                {
                    //hv_StartParameters[0] = "area_scan_division";
                    hv_StartParameters[0] = double.Parse(textBox焦距.Text) * 0.001;
                    hv_StartParameters[1] = 0;
                    hv_StartParameters[2] = double.Parse(textBox像元宽.Text) * 1e-06;
                    hv_StartParameters[3] = double.Parse(textBox像元高.Text) * 1e-06;
                    hv_StartParameters[4] = imageW / 2;//图像中心x
                    hv_StartParameters[5] = imageH / 2;//图像中心y
                    hv_StartParameters[6] = imageW;//图像宽
                    hv_StartParameters[7] = imageH;//图像高
                    //hv_StartParameters[8] = 
                }
                catch (Exception ex)
                {
                    throw new Exception("内参输入格式错误：" + ex.Message);
                }
            }
            else
            {
                if (hv_CameraParameters == null)
                {
                    throw new Exception("未加载相机内参");
                }
                if (hv_CameraParameters.Length == 8)
                {
                    hv_StartParameters = hv_CameraParameters;
                }
                else if (hv_CameraParameters.Length == 9)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        hv_StartParameters[i] = hv_CameraParameters[i + 1];
                    }
                }
                else
                {
                    throw new Exception("相机内参格式长度异常");
                }
            }

            HOperatorSet.CreateCalibData("hand_eye_moving_cam", 1, 1, out HTuple hv_CalibHandle); //创建一个标定数据对象
            HOperatorSet.SetCalibDataCamParam(hv_CalibHandle, 0, "area_scan_division", hv_StartParameters);
            if (textBox描述文件路径.Text == "")
            {
                throw new Exception("未加载描述文件");
            }
            else
            {
                try
                {
                    HOperatorSet.SetCalibDataCalibObject(hv_CalibHandle, 0, textBox描述文件路径.Text);
                }
                catch (Exception ex)
                {
                    throw new Exception("描述文件异常：" + ex.Message);
                }
            }
            HOperatorSet.SetCalibData(hv_CalibHandle, "model", "general", "optimization_method", "nonlinear");//设置标定所使用的方法
            return hv_CalibHandle;
        }

        private void listBox图像列表_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox图像列表.SelectedIndex != -1)
            {
                string key = (string)listBox图像列表.SelectedItem;
                ShowImage(null);
                if (radioButton_平面图.Checked)
                {
                    ShowCalibImage(ImagesCalib[key]);
                }
                else
                {
                    ShowImage(ImagesLight[key]);
                }
            }
        }

        private void ShowCalibImage(HObject ho_Image, bool 显示异常信息 = true)
        {
            try
            {
                HTuple hv_TmpCtrl_FindCalObjParNames = new HTuple();
                hv_TmpCtrl_FindCalObjParNames[0] = "gap_tolerance";
                hv_TmpCtrl_FindCalObjParNames[1] = "alpha";
                hv_TmpCtrl_FindCalObjParNames[2] = "skip_find_caltab";
                HTuple hv_TmpCtrl_FindCalObjParValues = new HTuple();
                hv_TmpCtrl_FindCalObjParValues[0] = 1;
                hv_TmpCtrl_FindCalObjParValues[1] = 1;
                hv_TmpCtrl_FindCalObjParValues[2] = "false";

                HOperatorSet.GetImageSize(ho_Image, out HTuple width, out HTuple height);
                HTuple hv_CalibHandle = GetCalibHandle(width, height);

                //HOperatorSet.FindCalibObject(ho_Image, hv_CalibHandle, 0, 0, ImageID, hv_TmpCtrl_FindCalObjParNames, hv_TmpCtrl_FindCalObjParValues);
                HOperatorSet.FindCalibObject(ho_Image, hv_CalibHandle, 0, 0, 0, hv_TmpCtrl_FindCalObjParNames, hv_TmpCtrl_FindCalObjParValues);
                //HOperatorSet.GetCalibDataObservPoints(hv_CalibHandle, 0, 0, ImageID, out HTuple hv_TmpCtrl_MarkRows, out HTuple hv_TmpCtrl_MarkColumns, out HTuple hv_TmpCtrl_Ind, out HTuple hv_CameraPose);
                HOperatorSet.GetCalibDataObservPoints(hv_CalibHandle, 0, 0, 0, out HTuple hv_TmpCtrl_MarkRows, out HTuple hv_TmpCtrl_MarkColumns, out HTuple hv_TmpCtrl_Ind, out HTuple hv_CameraPose);
                HOperatorSet.GenCrossContourXld(out HObject ho_Cross, hv_TmpCtrl_MarkRows, hv_TmpCtrl_MarkColumns, 16, 0.785398);
                int m_index = hv_TmpCtrl_MarkRows.Length / 2;
                int x_index = m_index + (int)Math.Sqrt(hv_TmpCtrl_MarkRows.Length) / 2;
                int y_index = hv_TmpCtrl_MarkRows.Length - (int)Math.Sqrt(hv_TmpCtrl_MarkRows.Length) / 2 - 1;
                HOperatorSet.GenContourPolygonXld(out HObject xline, new HTuple(hv_TmpCtrl_MarkRows[m_index].D, hv_TmpCtrl_MarkRows[x_index].D), new HTuple(hv_TmpCtrl_MarkColumns[m_index].D, hv_TmpCtrl_MarkColumns[x_index].D));
                HOperatorSet.GenContourPolygonXld(out HObject yline, new HTuple(hv_TmpCtrl_MarkRows[m_index].D, hv_TmpCtrl_MarkRows[y_index].D), new HTuple(hv_TmpCtrl_MarkColumns[m_index].D, hv_TmpCtrl_MarkColumns[y_index].D));

                ShowImage(ho_Image);
                HOperatorSet.SetColored(hv_WindowHandle, 12);
                ShowHObject(ho_Cross);
                HOperatorSet.SetColor(hv_WindowHandle, "red");
                ShowHObject(xline);
                HOperatorSet.SetTposition(hv_WindowHandle, hv_TmpCtrl_MarkRows[x_index], hv_TmpCtrl_MarkColumns[x_index]);
                HOperatorSet.WriteString(hv_WindowHandle, "X");
                HOperatorSet.SetColor(hv_WindowHandle, "green");
                ShowHObject(yline);
                HOperatorSet.SetTposition(hv_WindowHandle, hv_TmpCtrl_MarkRows[y_index], hv_TmpCtrl_MarkColumns[y_index]);
                HOperatorSet.WriteString(hv_WindowHandle, "Y");
            }
            catch (Exception ex)
            {
                ShowImage(ho_Image);
                if (显示异常信息)
                {
                    ShowMessage(ex.Message, Color.Red);
                }
            }
        }

        private void radioButton_平面图_CheckedChanged(object sender, EventArgs e)
        {
            listBox图像列表_SelectedIndexChanged(null, null);
        }

        private void button移除_Click(object sender, EventArgs e)
        {
            if (listBox图像列表.SelectedIndex != -1)
            {
                string key = (string)listBox图像列表.SelectedItem;
                ImagesCalib.Remove(key);
                ImagesLight.Remove(key);

                listBox图像列表.Items.Remove(listBox图像列表.SelectedItem);
            }
        }

        private void button移除全部_Click(object sender, EventArgs e)
        {
            ImagesLight.Clear();
            ImagesCalib.Clear();
            listBox图像列表.Items.Clear();
            Image序号 = -1;
        }
        /// <summary>
        /// 选择板图并按配对文件名查找激光图，加载成功的配对归入主窗口标定列表。
        /// </summary>
        /// <param name="sender">触发导入的按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        /// <remarks>在 UI 线程更新标定列表。单组导入失败时记录原因后继续其余文件。</remarks>
        private void button加载图像_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;
            openFileDialog.Title = "请选择名称以_0结尾的图片";
            openFileDialog.Filter = "所有文件|*_0.*";
            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                foreach (var imagePath in openFileDialog.FileNames)
                {
                    try
                    {
                        string lightPath = LightPlaneImageProcessing.GetProfilePath(imagePath);
                        if (File.Exists(lightPath))
                        {
                            HOperatorSet.ReadImage(out HObject ho_Image, imagePath);
                            HOperatorSet.ReadImage(out HObject ho_ImageLight, lightPath);
                            string FileName = Path.GetFileNameWithoutExtension(imagePath);
                            string key = FileName.Substring(0, FileName.Length - 2);
                            ImagesCalib.Add(key, ho_Image);
                            ImagesLight.Add(key, ho_ImageLight);
                            listBox图像列表.Items.Add(key);
                            listBox图像列表.SelectedIndex = listBox图像列表.Items.Count - 1;
                            Image序号++;
                        }
                        else
                        {
                            ShowMessage($"对应激光图{lightPath}文件不存在", Color.Red);
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowMessage($"加载{imagePath}失败：" + ex.Message, Color.Red);
                    }
                }
            }
            openFileDialog.Dispose();
        }
        private void button保存图像_Click(object sender, EventArgs e)
        {
            if (listBox图像列表.SelectedIndex != -1)
            {
                string key = (string)listBox图像列表.SelectedItem;
                HObject ho_Image = ImagesCalib[key];
                HObject ho_ImageLight = ImagesLight[key];
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Title = "选择要保存的位置";
                sfd.Filter = "PNG(*.png)|*.png|Bitmap(*.bmp)|*.bmp|Tiff(*.tif)|*.tif|JPEG(*.jpg)|*.jpg|所有文件(*.*)|*.*";
                if (DialogResult.OK == sfd.ShowDialog())
                {
                    string Directory = Path.GetDirectoryName(sfd.FileName);
                    string FileName = Path.GetFileNameWithoutExtension(sfd.FileName);
                    string format = Path.GetExtension(sfd.FileName);
                    string imagePath = $"{Directory}\\{FileName}_0{format}";
                    string lightPath = $"{Directory}\\{FileName}_1{format}";
                    try
                    {
                        switch (format)
                        {
                            case ".png":
                                HOperatorSet.WriteImage(ho_Image, "png", 0, imagePath);//=png 6
                                HOperatorSet.WriteImage(ho_ImageLight, "png", 0, lightPath);//=png 6
                                break;
                            case ".bmp":
                                HOperatorSet.WriteImage(ho_Image, "bmp", 0, imagePath);
                                HOperatorSet.WriteImage(ho_ImageLight, "bmp", 0, lightPath);
                                break;
                            case ".tif":
                                HOperatorSet.WriteImage(ho_Image, "tiff", 0, imagePath);
                                HOperatorSet.WriteImage(ho_ImageLight, "tiff", 0, lightPath);
                                break;
                            case ".jpg":
                                HOperatorSet.WriteImage(ho_Image, "jpeg", 0, imagePath);//=jpeg 50~60
                                HOperatorSet.WriteImage(ho_ImageLight, "jpeg", 0, lightPath);//=jpeg 50~60
                                break;
                            default:
                                return;
                        }

                        ShowMessage("图片保存成功");
                    }
                    catch (Exception ex)
                    {
                        ShowMessage(ex.Message, Color.Red);
                    }
                }
                sfd.Dispose();
            }
        }
        private void button保存全部图像_Click(object sender, EventArgs e)
        {
            if (ImagesLight.Count > 0)
            {
                FolderBrowserDialog folder = new FolderBrowserDialog();
                folder.Description = "选择要保存的文件夹位置";
                if (DialogResult.OK == folder.ShowDialog())
                {
                    foreach (var name in ImagesLight.Keys)
                    {
                        try
                        {
                            if (ImagesCalib.ContainsKey(name))
                            {
                                string imagePath = $"{folder.SelectedPath}\\{name}_0.png";
                                HOperatorSet.WriteImage(ImagesCalib[name], "png", 0, imagePath);//=png 6
                                string lightPath = $"{folder.SelectedPath}\\{name}_1.png";
                                HOperatorSet.WriteImage(ImagesLight[name], "png", 0, lightPath);//=png 6
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowMessage(ex.Message, Color.Red);
                        }
                    }
                    ShowMessage("全部图片保存完成");
                }
            }
        }

        HTuple hv_CameraParameters = null;
        HTuple hv_CameraParameters_out = null;
        private void ShowCameraParameters()
        {
            if (hv_CameraParameters != null)
            {
                if (hv_CameraParameters.Length == 8)
                {
                    //ShowMessage($"像元宽:{hv_CameraParameters[2].D * 1e06},像元高:{hv_CameraParameters[3].D * 1e06},焦距:{hv_CameraParameters[0].D * 1000:0.0000},Kappa:{hv_CameraParameters[1].D:0.0000}," +
                    //    $"Cx:{hv_CameraParameters[4].D:0.00},Cy:{hv_CameraParameters[5].D:0.00},图像宽:{hv_CameraParameters[6].D},图像高:{hv_CameraParameters[7].D},");

                    textBox像元宽.Text = $"{hv_CameraParameters[2].D * 1e06:G6}";
                    textBox像元高.Text = $"{hv_CameraParameters[3].D * 1e06:G6}";
                    textBox焦距.Text = $"{hv_CameraParameters[0].D * 1000:G6}";
                    textBoxKappa.Text = $"{hv_CameraParameters[1].D:G6}";
                    textBox中心x.Text = $"{hv_CameraParameters[4].D:G6}";
                    textBox中心y.Text = $"{hv_CameraParameters[5].D:G6}";
                    textBox图像宽.Text = $"{hv_CameraParameters[6].D}";
                    textBox图像高.Text = $"{hv_CameraParameters[7].D}";
                }
                else if (hv_CameraParameters.Length == 9)
                {
                    //ShowMessage($"像元宽:{hv_CameraParameters[3].D * 1e06},像元高:{hv_CameraParameters[4].D * 1e06},焦距:{hv_CameraParameters[1].D * 1000:0.0000},Kappa:{hv_CameraParameters[2].D:0.0000}," +
                    //    $"Cx:{hv_CameraParameters[5].D:0.00},Cy:{hv_CameraParameters[6].D:0.00},图像宽:{hv_CameraParameters[7].D},图像高:{hv_CameraParameters[8].D},");

                    textBox像元宽.Text = $"{hv_CameraParameters[3].D * 1e06:G6}";
                    textBox像元高.Text = $"{hv_CameraParameters[4].D * 1e06:G6}";
                    textBox焦距.Text = $"{hv_CameraParameters[1].D * 1000:G6}";
                    textBoxKappa.Text = $"{hv_CameraParameters[2].D:G6}";
                    textBox中心x.Text = $"{hv_CameraParameters[5].D:G6}";
                    textBox中心y.Text = $"{hv_CameraParameters[6].D:G6}";
                    textBox图像宽.Text = $"{hv_CameraParameters[7].D}";
                    textBox图像高.Text = $"{hv_CameraParameters[8].D}";
                }

                checkBox_mapImage.Enabled = true;
            }
        }
        private void ClearCameraParameters()
        {
            textBox像元宽.Text = "";
            textBox像元高.Text = "";
            textBox焦距.Text = "";
            textBoxKappa.Text = "";
            textBox中心x.Text = "";
            textBox中心y.Text = "";
            textBox图像宽.Text = "";
            textBox图像高.Text = "";
        }

        /// <summary>
        /// 在主界面线程处理光面标定。逐组提取标定板上的激光点，将点转换到相机坐标系，
        /// 完成拟合后记录实际参与拟合的图像，更新外参与图像坐标标记，并切换到光平面三维页。
        /// </summary>
        /// <param name="sender">触发标定的按钮，处理过程无需读取该对象。</param>
        /// <param name="e">按钮的单击事件数据，处理过程无须读取其内容。</param>
        /// <remarks>没有标定图像时直接返回。单组图像识别失败或标定过程异常时，在主界面日志中记录错误。</remarks>
        /// <summary>
        /// 用标定列表中的板图定位各组板面并反投影板区激光，经相机坐标汇总后拟合光平面并显示结果。
        /// </summary>
        /// <param name="sender">触发标定的按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        /// <remarks>在 UI 线程使用主窗口内参及标定组，更新拟合结果和显示。空列表及求解错误通过原有界面提示处理。</remarks>
        private void button光面标定_Click(object sender, EventArgs e)
        {
            if (ImagesCalib.Count > 0)
            {
                try
                {
                    HTuple width = new HTuple(), height = new HTuple();
                    HTuple hv_CalibHandle = null;
                    HTuple hv_Calib0InCameraPose = null;
                    HTuple hv_Xs = new HTuple(), hv_Ys = new HTuple(), hv_Zs = new HTuple();
                    var fittedBoards = new List<WeakReference<HObject>>();
                    int id = 0;
                    foreach (string item in ImagesCalib.Keys)
                    {
                        if (hv_CalibHandle == null)
                        {
                            HOperatorSet.GetImageSize(ImagesCalib[item], out width, out height);
                            hv_CalibHandle = GetCalibHandle(width, height);
                        }
                        try
                        {
                            HObject hImage = ImagesCalib[item];
                            HObject hMappedLightImage = null;
                            HObject hLightImage = ImagesLight[item];
                            hv_CameraParameters_out = hv_CameraParameters;

                            if (isMapImage)
                            {
                                HImage mapImage = new HImage();

                                // 计算去畸变映射
                                HCamPar camParIn = new HCamPar(hv_CameraParameters);
                                HCamPar camParOut = new HCamPar(hv_CameraParameters_out);


                                mapImage.GenRadialDistortionMap(camParIn, camParOut, "bilinear");

                                // 去畸变标定图，并使用同一映射保持标定图和激光图的区域坐标一致
                                HOperatorSet.MapImage(hImage, mapImage, out hImage);
                                HOperatorSet.MapImage(ImagesLight[item], mapImage, out hMappedLightImage);
                                hLightImage = hMappedLightImage;

                            }
                            LightPlaneImageProcessing.FindBoardObservation(hImage, hv_CalibHandle, id,
                                out HTuple hv_TmpCtrl_MarkRows, out HTuple hv_TmpCtrl_MarkColumns, out HTuple hv_CalibInCameraPose);

                            HTuple hv_X, hv_Y, hv_Z;
                            try
                            {
                                compute_3d_coordinates_of_light_line_in_board_region(hLightImage, hImage, hv_TmpCtrl_MarkRows, hv_TmpCtrl_MarkColumns, (int)numericUpDown_提取阈值.Value, hv_CameraParameters_out, hv_CalibInCameraPose, hv_CalibInCameraPose, out hv_X, out hv_Y, out hv_Z);
                            }
                            finally
                            {
                                hMappedLightImage?.Dispose();
                            }
                            //转Cam
                            HOperatorSet.PoseToHomMat3d(hv_CalibInCameraPose, out HTuple homMat3D);
                            HOperatorSet.AffineTransPoint3d(homMat3D, hv_X, hv_Y, hv_Z, out HTuple c_X, out HTuple c_Y, out HTuple c_Z);
                            if (c_X.Length > 0 && c_Y.Length > 0 && c_Z.Length > 0)
                            {
                                hv_Xs.Append(c_X);
                                hv_Ys.Append(c_Y);
                                hv_Zs.Append(c_Z);
                                fittedBoards.Add(new WeakReference<HObject>(ImagesCalib[item]));
                            }
                            id++;
                        }
                        catch (Exception ex)
                        {
                            ShowMessage($"图片\"{item}\"识别失败：" + ex.Message, Color.Red);
                        }
                    }

                    HTuple hv_LightPlaneInCameraPoseNew = null;
#if false
                    //常规方法
                    fit_3d_plane_xyz(hv_Xs, hv_Ys, hv_Zs, out HTuple hv_Ox, out HTuple hv_Oy, out HTuple hv_Oz, out HTuple hv_Nx, out HTuple hv_Ny, out HTuple hv_Nz, out HTuple hv_MeanResidual);
                    if (hv_Nx.Length > 0 && hv_Ny.Length > 0 && hv_Nz.Length > 0)
                    {
                        if (hv_MeanResidual.D < 0.00005)
                        {
                            ShowMessage("光平面拟合误差：" + hv_MeanResidual.D);
                        }
                        else
                        {
                            ShowMessage("光平面拟合误差较大：" + hv_MeanResidual.D, Color.Red);
                        }
                        get_light_plane_pose(hv_Ox, hv_Oy, hv_Oz, hv_Nx, hv_Ny, hv_Nz, out HTuple hv_LightPlaneInCameraPose);

                        //转换原点到图像中心
                        HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPose, height / 2d, width / 2d, "m", out HTuple x0, out HTuple y0);
                        HOperatorSet.SetOriginPose(hv_LightPlaneInCameraPose, x0, y0, 0, out HTuple poseNewOrigin);

                        //等效旋转Z轴至0度
                        //HTuple hv_LightPlaneInCameraPoseNew = poseNewOrigin;
                        poseNewOrigin[5] = 0;
                        //旋转Z轴至0度
                        HOperatorSet.PoseToHomMat3d(poseNewOrigin, out HTuple homMat3D);
                        //HOperatorSet.HomMat3dRotateLocal(homMat3D, Math.PI, "x", out homMat3D);
                        //HOperatorSet.HomMat3dRotateLocal(homMat3D, -poseNewOrigin[5].D / 180 * Math.PI, "z", out homMat3D);

                        HOperatorSet.HomMat3dToPose(homMat3D, out hv_LightPlaneInCameraPoseNew);

                        HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPoseNew, height / 2d, width / 2d, "mm", out HTuple x2, out HTuple y2);
                        //HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPoseNew, height / 2d, width / 2d + 200, "mm", out HTuple x2X, out HTuple y2X);
                        //HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPoseNew, height / 2d + 200, width / 2d, "mm", out HTuple x2Y, out HTuple y2Y);
                    }
                    else
                    {
                        ShowMessage("光平面拟合失败", Color.Red);
                    }
#else
                    //其他
                    HOperatorSet.GenObjectModel3dFromPoints(hv_Xs, hv_Ys, hv_Zs, out HTuple objectModel3D);
                    HOperatorSet.FitPrimitivesObjectModel3d(objectModel3D, new HTuple("primitive_type", "fitting_algorithm"), new HTuple("plane", "least_squares"), out HTuple objectModel3DOut);
                    HOperatorSet.GetObjectModel3dParams(objectModel3DOut, "primitive_rms", out HTuple objectModel3D_rms);//几何基元的拟合误差（均方根误差）。
                    HOperatorSet.GetObjectModel3dParams(objectModel3DOut, "primitive_parameter", out HTuple objectModel3D_params);//几何基元的参数（如平面的法向量和距离）。
                    HOperatorSet.GetObjectModel3dParams(objectModel3DOut, "primitive_pose", out HTuple objectModel3D_pose);//几何基元的位姿（位置和方向）。
                    HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters_out, objectModel3D_pose, height / 2d, width / 2d, "m", out HTuple x1, out HTuple y1);
                    HOperatorSet.SetOriginPose(objectModel3D_pose, x1, y1, 0, out HTuple poseNewOrigin1);
                    ShowMessage("光平面拟合误差：" + objectModel3D_rms.D);
                    //旋转X轴
                    if (poseNewOrigin1[3].D > 90 && poseNewOrigin1[3].D < 270)
                    {
                        HOperatorSet.PoseToHomMat3d(poseNewOrigin1, out HTuple homMat3D);
                        HOperatorSet.HomMat3dRotateLocal(homMat3D, -Math.PI, "x", out homMat3D);
                        HOperatorSet.HomMat3dToPose(homMat3D, out hv_LightPlaneInCameraPoseNew);
                    }
                    else
                    {
                        hv_LightPlaneInCameraPoseNew = poseNewOrigin1;
                    }

#endif
                    if (hv_LightPlaneInCameraPoseNew != null && hv_LightPlaneInCameraPoseNew.Length >= 7)
                    {
                        //显示数据
                        ShowCamPose(hv_LightPlaneInCameraPoseNew);
                        currentFitBoards = fittedBoards;
                        ShowMessage(hv_LightPlaneInCameraPoseNew.ToString());
                        ShowLightPlanePreview(hv_LightPlaneInCameraPoseNew, hv_Xs, hv_Ys, hv_Zs);

                        //显示光平面坐标
                        HOperatorSet.ChangeRadialDistortionCamPar("adaptive", hv_CameraParameters_out, 0, out HTuple camParamOut);
                        HOperatorSet.CamParPoseToHomMat3d(camParamOut, hv_LightPlaneInCameraPoseNew, out HTuple homMat3DToCam);
                        HOperatorSet.ProjectPointHomMat3d(homMat3DToCam, 0, 0, 0, out HTuple qxO, out HTuple qyO);
                        HOperatorSet.ProjectPointHomMat3d(homMat3DToCam, 0.02, 0, 0, out HTuple qxX, out HTuple qyX);
                        HOperatorSet.ProjectPointHomMat3d(homMat3DToCam, 0, 0.02, 0, out HTuple qxY, out HTuple qyY);

                        HOperatorSet.GenContourPolygonXld(out HObject xline, new HTuple(qyO, qyX), new HTuple(qxO, qxX));
                        HOperatorSet.GenContourPolygonXld(out HObject yline, new HTuple(qyO, qyY), new HTuple(qxO, qxY));
                        HOperatorSet.SetColored(hv_WindowHandle, 12);
                        HOperatorSet.SetColor(hv_WindowHandle, "red");
                        ShowHObject(xline);
                        HOperatorSet.SetTposition(hv_WindowHandle, qyX, qxX);
                        HOperatorSet.WriteString(hv_WindowHandle, "X");
                        HOperatorSet.SetColor(hv_WindowHandle, "green");
                        ShowHObject(yline);
                        HOperatorSet.SetTposition(hv_WindowHandle, qyY, qxY);
                        HOperatorSet.WriteString(hv_WindowHandle, "Y");
                    }

                }
                catch (Exception ex)
                {
                    ShowMessage(ex.Message, Color.Red);
                }
            }
        }
        /// <summary>
        /// 将 HALCON 拟合输入和最终位姿转换成毫米单位的场景，并在主窗口切换到共用的三维页。
        /// 从齐次变换的旋转部分取出平面局部 X、Y 轴在相机坐标系中的方向，用于保持预览与输出位姿一致。
        /// </summary>
        /// <param name="planePose">标定输出的 HALCON 位姿，将光平面局部坐标变换到相机坐标系，平移单位为米。</param>
        /// <param name="pointXs">参与拟合的点在相机坐标系中的 X 坐标，单位为米。</param>
        /// <param name="pointYs">与 X 坐标逐点对应的 Y 坐标，单位为米。</param>
        /// <param name="pointZs">与 X 坐标逐点对应的 Z 坐标，单位为米。</param>
        /// <remarks>
        /// 在 UI 线程调用。三个点坐标元组须非空且等长，三维页仅持有转换后的场景数据。
        /// 重新标定时替换旧预览。预览出错会记录到主界面日志，已更新的标定位姿仍可保存。
        /// </remarks>
        private void ShowLightPlanePreview(HTuple planePose, HTuple pointXs, HTuple pointYs, HTuple pointZs)
        {
            try
            {
                const double millimetersPerMeter = 1000.0;
                int pointCount = pointXs.Length;
                if (pointCount == 0 || pointYs.Length != pointCount || pointZs.Length != pointCount)
                {
                    throw new ArgumentException("拟合点的三个坐标元组必须非空且等长。");
                }

                double[] xs = pointXs.DArr;
                double[] ys = pointYs.DArr;
                double[] zs = pointZs.DArr;
                // HALCON 的底层数组可能保留追加元组时分配的容量，按元组的实际长度读取。
                var points = new Point3DCollection(pointCount);
                for (int i = 0; i < pointCount; i++)
                {
                    points.Add(new Point3D(xs[i] * millimetersPerMeter, ys[i] * millimetersPerMeter, zs[i] * millimetersPerMeter));
                }
                points.Freeze();

                HOperatorSet.PoseToHomMat3d(planePose, out HTuple planeToCamera);
                using (planeToCamera)
                {
                    // HALCON 按行存储 3×4 矩阵。前三列是局部坐标轴，末列是平面原点在相机坐标系中的位置。
                    double[] matrix = planeToCamera.DArr;
                    var origin = new Point3D(matrix[3] * millimetersPerMeter, matrix[7] * millimetersPerMeter, matrix[11] * millimetersPerMeter);
                    var axisX = new Vector3D(matrix[0], matrix[4], matrix[8]);
                    var axisY = new Vector3D(matrix[1], matrix[5], matrix[9]);
                    ReplaceLightPlanePreview(new LightPlanePreviewControl(new[] { points }, origin, axisX, axisY), false);
                }
                viewTabs.SelectedTab = lightPlanePreviewTab;
            }
            catch (Exception ex)
            {
                ShowMessage("光平面三维预览失败：" + ex.Message, Color.Red);
            }
        }

        /// <summary>
        /// 在共用三维页更新验收场景。验收结果失效时，仅清除该批次的旧场景。
        /// </summary>
        /// <param name="preview">待接管的验收三维控件，为空时请求清除验收场景。</param>
        /// <remarks>由验收页在 UI 线程调用，传入控件后由主窗口接管其生命周期。</remarks>
        private void SetAcceptancePreview(LightPlanePreviewControl preview)
        {
            if (preview != null || previewFromAcceptance)
            {
                ReplaceLightPlanePreview(preview, true);
            }
        }

        /// <summary>
        /// 在主窗口三维页接管新场景，释放被替换的控件，并根据场景是否存在显示空白页提示。
        /// </summary>
        /// <param name="preview">新的三维控件，为空时清除当前场景。</param>
        /// <param name="fromAcceptance">场景是否由独立验收生成，用于后续判断验收结果失效的影响范围。</param>
        /// <remarks>在 UI 线程调用。添加新控件失败时释放该控件并传播异常。</remarks>
        private void ReplaceLightPlanePreview(LightPlanePreviewControl preview, bool fromAcceptance)
        {
            if (preview != null)
            {
                try
                {
                    lightPlanePreviewHost.Controls.Add(preview);
                    preview.BringToFront();
                }
                catch
                {
                    preview.Dispose();
                    throw;
                }
            }

            lightPlanePreview?.Dispose();
            lightPlanePreview = preview;
            previewFromAcceptance = preview != null && fromAcceptance;
            lightPlanePreviewHint.Visible = preview == null;
        }

        private void button光面标定0_Click(object sender, EventArgs e)
        {
            if (ImagesCalib.Count > 0)
            {
                try
                {
                    HTuple hv_TmpCtrl_FindCalObjParNames = new HTuple();
                    hv_TmpCtrl_FindCalObjParNames[0] = "gap_tolerance";
                    hv_TmpCtrl_FindCalObjParNames[1] = "alpha";
                    hv_TmpCtrl_FindCalObjParNames[2] = "skip_find_caltab";
                    HTuple hv_TmpCtrl_FindCalObjParValues = new HTuple();
                    hv_TmpCtrl_FindCalObjParValues[0] = 1;
                    hv_TmpCtrl_FindCalObjParValues[1] = 1;
                    hv_TmpCtrl_FindCalObjParValues[2] = "false";

                    HTuple width = new HTuple(), height = new HTuple();
                    HTuple hv_CalibHandle = null;
                    HTuple hv_Calib0InCameraPose = null;
                    HTuple hv_Xs = new HTuple(), hv_Ys = new HTuple(), hv_Zs = new HTuple();
                    int id = 0;
                    foreach (string item in ImagesCalib.Keys)
                    {
                        if (hv_CalibHandle == null)
                        {
                            HOperatorSet.GetImageSize(ImagesCalib[item], out width, out height);
                            hv_CalibHandle = GetCalibHandle(width, height);
                        }
                        try
                        {
                            HOperatorSet.FindCalibObject(ImagesCalib[item], hv_CalibHandle, 0, 0, id, hv_TmpCtrl_FindCalObjParNames, hv_TmpCtrl_FindCalObjParValues);
                            HOperatorSet.GetCalibDataObservPoints(hv_CalibHandle, 0, 0, id, out HTuple hv_TmpCtrl_MarkRows, out HTuple hv_TmpCtrl_MarkColumns, out HTuple hv_TmpCtrl_Ind, out HTuple hv_CalibInCameraPose);
                            if (id == 0)
                            {
                                hv_Calib0InCameraPose = hv_CalibInCameraPose;
                                compute_3d_coordinates_of_light_line_in_board_region(ImagesLight[item], ImagesCalib[item], hv_TmpCtrl_MarkRows, hv_TmpCtrl_MarkColumns, (int)numericUpDown_提取阈值.Value, hv_CameraParameters, hv_CalibInCameraPose, hv_Calib0InCameraPose, out hv_Xs, out hv_Ys, out hv_Zs);
                            }
                            else
                            {
                                compute_3d_coordinates_of_light_line_in_board_region(ImagesLight[item], ImagesCalib[item], hv_TmpCtrl_MarkRows, hv_TmpCtrl_MarkColumns, (int)numericUpDown_提取阈值.Value, hv_CameraParameters, hv_CalibInCameraPose, hv_Calib0InCameraPose, out HTuple hv_X, out HTuple hv_Y, out HTuple hv_Z);
                                if (hv_X.Length > 0 && hv_Y.Length > 0 && hv_Z.Length > 0)
                                {
                                    hv_Xs.Append(hv_X);
                                    hv_Ys.Append(hv_Y);
                                    hv_Zs.Append(hv_Z);
                                }
                            }
                            id++;
                        }
                        catch (Exception ex)
                        {
                            ShowMessage($"图片\"{item}\"识别失败：" + ex.Message, Color.Red);
                        }
                    }

                    fit_3d_plane_xyz(hv_Xs, hv_Ys, hv_Zs, out HTuple hv_Ox, out HTuple hv_Oy, out HTuple hv_Oz, out HTuple hv_Nx, out HTuple hv_Ny, out HTuple hv_Nz, out HTuple hv_MeanResidual);
                    if (hv_Nx.Length > 0 && hv_Ny.Length > 0 && hv_Nz.Length > 0)
                    {
                        if (hv_MeanResidual.D < 0.00005)
                        {
                            ShowMessage("光平面拟合误差：" + hv_MeanResidual.D);
                        }
                        else
                        {
                            ShowMessage("光平面拟合误差大：" + hv_MeanResidual.D, Color.Red);
                        }
                        get_light_plane_pose(hv_Ox, hv_Oy, hv_Oz, hv_Nx, hv_Ny, hv_Nz, out HTuple hv_LightPlaneInCalib0Pose);

                        HOperatorSet.PoseInvert(hv_Calib0InCameraPose, out HTuple hv_CameraInCalib0Pose);
                        HOperatorSet.PoseCompose(hv_LightPlaneInCalib0Pose, hv_CameraInCalib0Pose, out HTuple hv_LightPlaneInCameraPose);


                        //转换原点到图像中心
                        HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPose, height / 2d, width / 2d, "m", out HTuple x0, out HTuple y0);
                        HOperatorSet.SetOriginPose(hv_LightPlaneInCameraPose, x0, y0, 0, out HTuple poseNewOrigin);


                        HOperatorSet.GenObjectModel3dFromPoints(hv_Xs, hv_Ys, hv_Zs, out HTuple objectModel3D);
                        HOperatorSet.FitPrimitivesObjectModel3d(objectModel3D, new HTuple("primitive_type", "fitting_algorithm"), new HTuple("plane", "least_squares"), out HTuple objectModel3DOut);
                        HOperatorSet.GetObjectModel3dParams(objectModel3DOut, "primitive_parameter", out HTuple objectModel3DParams);
                        HOperatorSet.GetObjectModel3dParams(objectModel3DOut, "primitive_pose", out HTuple objectModel3Dpose);
                        //HOperatorSet.PoseInvert(hv_Calib0InCameraPose, out HTuple hv_CameraInCalib0Pose);
                        HOperatorSet.PoseCompose(objectModel3Dpose, hv_CameraInCalib0Pose, out HTuple hv_LightPlaneInCameraPose1);
                        HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPose1, height / 2d, width / 2d, "m", out HTuple x1, out HTuple y1);
                        HOperatorSet.SetOriginPose(hv_LightPlaneInCameraPose1, x1, y1, 0, out HTuple poseNewOrigin1);


                        //等效旋转Z轴至0度
                        //HTuple hv_LightPlaneInCameraPoseNew = poseNewOrigin;
                        poseNewOrigin[5] = 0;
                        //旋转Z轴至0度
                        HOperatorSet.PoseToHomMat3d(poseNewOrigin, out HTuple homMat3D);
                        //HOperatorSet.HomMat3dRotateLocal(homMat3D, Math.PI, "x", out homMat3D);
                        //HOperatorSet.HomMat3dRotateLocal(homMat3D, -poseNewOrigin[5].D / 180 * Math.PI, "z", out homMat3D);

                        HOperatorSet.HomMat3dToPose(homMat3D, out HTuple hv_LightPlaneInCameraPoseNew);

                        HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPoseNew, height / 2d, width / 2d, "m", out HTuple x2, out HTuple y2);
                        HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPoseNew, height / 2d, width / 2d + 200, "m", out HTuple x2X, out HTuple y2X);
                        HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LightPlaneInCameraPoseNew, height / 2d + 200, width / 2d, "m", out HTuple x2Y, out HTuple y2Y);
                        //显示数据
                        ShowCamPose(hv_LightPlaneInCameraPoseNew);
                        ShowMessage(hv_LightPlaneInCameraPoseNew.ToString());

                        //显示光平面坐标
                        HOperatorSet.ChangeRadialDistortionCamPar("adaptive", hv_CameraParameters, 0, out HTuple camParamOut);
                        HOperatorSet.CamParPoseToHomMat3d(camParamOut, hv_LightPlaneInCameraPoseNew, out HTuple homMat3DToCam);
                        HOperatorSet.ProjectPointHomMat3d(homMat3DToCam, 0, 0, 0, out HTuple qxO, out HTuple qyO);
                        HOperatorSet.ProjectPointHomMat3d(homMat3DToCam, 0.02, 0, 0, out HTuple qxX, out HTuple qyX);
                        HOperatorSet.ProjectPointHomMat3d(homMat3DToCam, 0, 0.02, 0, out HTuple qxY, out HTuple qyY);

                        HOperatorSet.GenContourPolygonXld(out HObject xline, new HTuple(qyO, qyX), new HTuple(qxO, qxX));
                        HOperatorSet.GenContourPolygonXld(out HObject yline, new HTuple(qyO, qyY), new HTuple(qxO, qxY));
                        HOperatorSet.SetColored(hv_WindowHandle, 12);
                        HOperatorSet.SetColor(hv_WindowHandle, "red");
                        ShowHObject(xline);
                        HOperatorSet.SetTposition(hv_WindowHandle, qyX, qxX);
                        HOperatorSet.WriteString(hv_WindowHandle, "X");
                        HOperatorSet.SetColor(hv_WindowHandle, "green");
                        ShowHObject(yline);
                        HOperatorSet.SetTposition(hv_WindowHandle, qyY, qxY);
                        HOperatorSet.WriteString(hv_WindowHandle, "Y");
                    }
                    else
                    {
                        ShowMessage("光平面拟合失败", Color.Red);
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage(ex.Message, Color.Red);
                }
            }
        }

        /// <summary>当前外参栏对应的高精度 HALCON 位姿，由主窗口持有并用于保存与验收。</summary>
        HTuple LightInCamPose = null;

        /// <summary>
        /// 将标定得到或文件加载的 HALCON 位姿写入主窗口外参栏，并保存原位姿的精确副本。
        /// 界面统一以毫米和 gba 欧拉角显示，计算与保存继续使用原位姿类型。
        /// </summary>
        /// <param name="hv_Pose">借用的七元素 HALCON 位姿，平移单位为米。</param>
        /// <param name="sourcePath">加载外参的文件路径，界面标定产生的位姿使用空值。</param>
        /// <exception cref="InvalidDataException">位姿为空、元素数无效或含非有限值。</exception>
        /// <remarks>在 UI 线程调用，替换后释放上一份副本，并清除旧验收结果、三维场景与拟合图像记录。</remarks>
        private void ShowCamPose(HTuple hv_Pose, string sourcePath = null)
        {
            if (hv_Pose == null || hv_Pose.Length != 7)
            {
                throw new InvalidDataException("光平面外参必须为七元素 HALCON 位姿。");
            }
            for (int i = 0; i < hv_Pose.Length; i++)
            {
                double value = hv_Pose[i].D;
                if (double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new InvalidDataException("光平面外参含无效数值。");
                }
            }

            HOperatorSet.ConvertPoseType(hv_Pose, "Rp+T", "gba", "point", out HTuple displayedPose);
            using (displayedPose)
            {
                textBoxX.Text = $"{displayedPose[0].D * 1000:G6}";
                textBoxY.Text = $"{displayedPose[1].D * 1000:G6}";
                textBoxZ.Text = $"{displayedPose[2].D * 1000:G6}";
                textBoxRX.Text = $"{displayedPose[3].D:G6}";
                textBoxRY.Text = $"{displayedPose[4].D:G6}";
                textBoxRZ.Text = $"{displayedPose[5].D:G6}";
            }
            var snapshot = new HTuple(hv_Pose);
            LightInCamPose?.Dispose();
            LightInCamPose = snapshot;
            acceptancePlanePath = sourcePath;
            currentFitBoards = Array.Empty<WeakReference<HObject>>();
            acceptancePanel.ResetParameters();
            ReplaceLightPlanePreview(null, false);
        }
        private void ClearCamPose()
        {
            textBoxX.Text = "";
            textBoxY.Text = "";
            textBoxZ.Text = "";
            textBoxRX.Text = "";
            textBoxRY.Text = "";
            textBoxRZ.Text = "";
        }

        /// <summary>
        /// 从 HALCON 位姿文件加载光平面外参，并使主窗口的显示、保存及独立验收共用该位姿。
        /// </summary>
        /// <param name="sender">加载外参按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        /// <remarks>仅读取选定文件。临时位姿在更新结束后释放，取消或文件无效时保留原外参。</remarks>
        private void button加载外参_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = "加载光平面外参",
                Filter = "HALCON 位姿 (*.dat)|*.dat",
                FileName = "LightInCam.dat"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    HOperatorSet.ReadPose(dialog.FileName, out HTuple pose);
                    using (pose)
                    {
                        ShowCamPose(pose, dialog.FileName);
                    }
                    ShowMessage("已加载光平面外参：" + dialog.FileName);
                }
                catch (Exception ex)
                {
                    ShowMessage("加载光平面外参失败：" + ex.Message, Color.Red);
                }
            }
        }

        private void button保存外参_Click(object sender, EventArgs e)
        {
            if (LightInCamPose != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Title = "选择要保存的位置";
                sfd.Filter = "Pose(*.dat)|*.dat";
                sfd.FileName = "LightInCam.dat";
                if (DialogResult.OK == sfd.ShowDialog())
                {
                    try
                    {
                        string path = sfd.FileName;
                        HOperatorSet.WritePose(LightInCamPose, path);
                        ShowMessage("保存外参成功");
                    }
                    catch (Exception ex)
                    {
                        ShowMessage(ex.Message, Color.Red);
                    }
                }
                sfd.Dispose();
            }
        }

        #region halcon
        /// <summary>
        /// 在标定板范围内提取激光中心并反投影到局部 Z=0 平面，按需转换到参考坐标系。
        /// 保留原标定流程的板区调试图输出。
        /// </summary>
        /// <param name="ho_ProfileImage">借用的激光图，须与板图同尺寸、同坐标。</param>
        /// <param name="ho_CalibImage">借用的同一姿态标定板图。</param>
        /// <param name="hv_MarkRows">板上标记行坐标，单位为像素，至少三个。</param>
        /// <param name="hv_MarkColumns">与标记行一一对应的列坐标，单位为像素。</param>
        /// <param name="hv_MinGray">激光灰度下限，非正值按 1 处理。</param>
        /// <param name="hv_CameraParameters">图像对应的 HALCON 相机内参。</param>
        /// <param name="hv_LocalCameraPose">局部平面相对相机的位姿，平移单位为米，可用空元组表示参考位姿。</param>
        /// <param name="hv_ReferenceCameraPose">参考坐标系相对相机的位姿，平移单位为米。</param>
        /// <param name="hv_X">输出参考系 X 坐标，单位为米，无光条时为空，由调用方释放。</param>
        /// <param name="hv_Y">输出参考系 Y 坐标，单位为米，无光条时为空，由调用方释放。</param>
        /// <param name="hv_Z">输出参考系 Z 坐标，单位为米，无光条时为空，由调用方释放。</param>
        /// <remarks>调试图写到工作目录，同一目录下的标定调用应串行执行。HALCON 图像处理和保存错误向调用方传播。</remarks>
        public void compute_3d_coordinates_of_light_line_in_board_region(HObject ho_ProfileImage, HObject ho_CalibImage,
            HTuple hv_MarkRows, HTuple hv_MarkColumns, HTuple hv_MinGray,
            HTuple hv_CameraParameters, HTuple hv_LocalCameraPose, HTuple hv_ReferenceCameraPose,
            out HTuple hv_X, out HTuple hv_Y, out HTuple hv_Z)
        {
            using (HObject masked = LightPlaneImageProcessing.MaskOutsideBoard(
                ho_ProfileImage, ho_CalibImage, hv_MarkRows, hv_MarkColumns))
            using (HTuple effectiveMinGray = new HTuple(Math.Max(1, hv_MinGray.I)))
            {
                HOperatorSet.WriteImage(masked, "jpg", 0, "ho_ProfileImageInBoard.jpg");
                compute_3d_coordinates_of_light_line(masked, effectiveMinGray, hv_CameraParameters,
                    hv_LocalCameraPose, hv_ReferenceCameraPose, out hv_X, out hv_Y, out hv_Z);
            }
        }

        /// <summary>
        /// 提取近水平激光条的亚像素中心并用相机模型反投影到局部平面。
        /// 若两位姿不同，经相机坐标系将投影结果从局部系变换到参考系。
        /// </summary>
        /// <param name="ho_ProfileImage">借用的激光图。调用方可事先用板区掩膜清零背景。</param>
        /// <param name="hv_MinGray">激光前景灰度下限。</param>
        /// <param name="hv_CameraParameters">图像对应的 HALCON 相机内参。</param>
        /// <param name="hv_LocalCameraPose">局部平面相对相机的位姿，平移单位为米，可用空元组表示参考位姿。</param>
        /// <param name="hv_ReferenceCameraPose">参考坐标系相对相机的位姿，平移单位为米。</param>
        /// <param name="hv_X">输出参考系 X 坐标，单位为米，无光条时为空，由调用方释放。</param>
        /// <param name="hv_Y">输出参考系 Y 坐标，单位为米，无光条时为空，由调用方释放。</param>
        /// <param name="hv_Z">输出参考系 Z 坐标，单位为米，无光条时为空，由调用方释放。</param>
        /// <remarks>调用期间借用输入图像与元组，HALCON 提取或投影错误向调用方传播。</remarks>
        public void compute_3d_coordinates_of_light_line(HObject ho_ProfileImage, HTuple hv_MinGray,
            HTuple hv_CameraParameters, HTuple hv_LocalCameraPose, HTuple hv_ReferenceCameraPose,
            out HTuple hv_X, out HTuple hv_Y, out HTuple hv_Z)
        {
            HTuple localPose = hv_LocalCameraPose.Length == 0 ? hv_ReferenceCameraPose : hv_LocalCameraPose;
            LightPlaneImageProcessing.ExtractProfilePixels(ho_ProfileImage, hv_MinGray, out HTuple rows, out HTuple columns);
            using (rows)
            using (columns)
            using (HTuple samePose = localPose.TupleEqual(hv_ReferenceCameraPose))
            {
                if (rows.Length == 0 || samePose.I != 0)
                {
                    LightPlaneImageProcessing.ProjectToPlane(hv_CameraParameters, localPose, rows, columns,
                        out hv_X, out hv_Y, out hv_Z);
                    return;
                }

                using (HDevDisposeHelper resources = new HDevDisposeHelper())
                {
                    HOperatorSet.PoseToHomMat3d(localPose, out HTuple localToCamera);
                    HOperatorSet.PoseToHomMat3d(hv_ReferenceCameraPose, out HTuple referenceToCamera);
                    HOperatorSet.HomMat3dInvert(referenceToCamera, out HTuple cameraToReference);
                    HOperatorSet.HomMat3dCompose(cameraToReference, localToCamera, out HTuple localToReference);
                    LightPlaneImageProcessing.ProjectToPlane(hv_CameraParameters, localPose, rows, columns,
                        out HTuple x, out HTuple y, out HTuple z);
                    using (x)
                    using (y)
                    using (z)
                    {
                        HOperatorSet.AffineTransPoint3d(localToReference, x, y, z, out hv_X, out hv_Y, out hv_Z);
                    }
                }
            }
        }

        public void fit_3d_plane_xyz(HTuple hv_X, HTuple hv_Y, HTuple hv_Z, out HTuple hv_Ox,
            out HTuple hv_Oy, out HTuple hv_Oz, out HTuple hv_Nx, out HTuple hv_Ny, out HTuple hv_Nz,
            out HTuple hv_MeanResidual)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Size = new HTuple(), hv_MatrixID_Mt = new HTuple();
            HTuple hv_MatrixID_M = new HTuple(), hv_MatrixID_U = new HTuple();
            HTuple hv_MatrixID_S = new HTuple(), hv_MatrixID_V = new HTuple();
            HTuple hv_SingularvaluesOfM = new HTuple(), hv_Indices = new HTuple();
            HTuple hv_N = new HTuple(), hv_MatrixID_N = new HTuple();
            HTuple hv_MatrixID_MN = new HTuple(), hv_Distances = new HTuple();
            // Initialize local and output iconic variables 
            hv_Ox = new HTuple();
            hv_Oy = new HTuple();
            hv_Oz = new HTuple();
            hv_Nx = new HTuple();
            hv_Ny = new HTuple();
            hv_Nz = new HTuple();
            hv_MeanResidual = new HTuple();
            //This procedure fits a 3D-plane into a set of 3D-points
            //
            //The procedure returns the coordinates [Ox, Oy,Oz] of
            //the centroid of the provided input coordinates, and
            //the coordinates [Nx, Ny,Nz] of the normal vector to
            //the fitted plane.
            //
            //WARNING: If the system of equations is under-determined
            //(i.e., if it has too few input coordinates in X, Y, Z),
            //it cannot be solved and the procedure returns empty tuples
            //for X, Y, and Z
            //
            //Perform some initializations
            hv_Ox.Dispose();
            hv_Ox = new HTuple();
            hv_Oy.Dispose();
            hv_Oy = new HTuple();
            hv_Oz.Dispose();
            hv_Oz = new HTuple();
            hv_Nx.Dispose();
            hv_Nx = new HTuple();
            hv_Ny.Dispose();
            hv_Ny = new HTuple();
            hv_Nz.Dispose();
            hv_Nz = new HTuple();
            hv_MeanResidual.Dispose();
            hv_MeanResidual = new HTuple();
            //
            //Test the size of X, Y and Z, and return if necessary
            hv_Size.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_Size = new HTuple(hv_X.TupleLength()
                    );
            }
            if ((int)((new HTuple((new HTuple(hv_Size.TupleLess(3))).TupleOr(new HTuple(hv_Size.TupleNotEqual(
                new HTuple(hv_Y.TupleLength())))))).TupleOr(new HTuple(hv_Size.TupleNotEqual(
                new HTuple(hv_Z.TupleLength()))))) != 0)
            {

                hv_Size.Dispose();
                hv_MatrixID_Mt.Dispose();
                hv_MatrixID_M.Dispose();
                hv_MatrixID_U.Dispose();
                hv_MatrixID_S.Dispose();
                hv_MatrixID_V.Dispose();
                hv_SingularvaluesOfM.Dispose();
                hv_Indices.Dispose();
                hv_N.Dispose();
                hv_MatrixID_N.Dispose();
                hv_MatrixID_MN.Dispose();
                hv_Distances.Dispose();

                return;
            }
            //
            //Compute the coordinates of the centroid point.
            hv_Ox.Dispose();
            HOperatorSet.TupleMean(hv_X, out hv_Ox);
            hv_Oy.Dispose();
            HOperatorSet.TupleMean(hv_Y, out hv_Oy);
            hv_Oz.Dispose();
            HOperatorSet.TupleMean(hv_Z, out hv_Oz);
            //
            //Setup the equation system as a matrix M and compute
            //its singular value decomposition. The singular vector
            //of M corresponding to its smallest singular value provides
            //the coordinates of the normal vector of the fitted plane.
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_MatrixID_Mt.Dispose();
                HOperatorSet.CreateMatrix(3, new HTuple(hv_X.TupleLength()), ((((hv_X - hv_Ox)).TupleConcat(
                    hv_Y - hv_Oy))).TupleConcat(hv_Z - hv_Oz), out hv_MatrixID_Mt);
            }
            hv_MatrixID_M.Dispose();
            HOperatorSet.TransposeMatrix(hv_MatrixID_Mt, out hv_MatrixID_M);
            hv_MatrixID_U.Dispose(); hv_MatrixID_S.Dispose(); hv_MatrixID_V.Dispose();
            HOperatorSet.SvdMatrix(hv_MatrixID_M, "reduced", "right", out hv_MatrixID_U,
                out hv_MatrixID_S, out hv_MatrixID_V);
            hv_SingularvaluesOfM.Dispose();
            HOperatorSet.GetValueMatrix(hv_MatrixID_S, ((new HTuple(0)).TupleConcat(1)).TupleConcat(
                2), ((new HTuple(0)).TupleConcat(1)).TupleConcat(2), out hv_SingularvaluesOfM);
            hv_Indices.Dispose();
            HOperatorSet.TupleSortIndex(hv_SingularvaluesOfM, out hv_Indices);
            //
            //Test if more than one singular value of M is (nearly) equal
            //to zero. This indicates that the provided 3d points are
            //inappropriate to fit the plane (e.g., they are nearly
            //collinear or reduce to a single point).
            if ((int)((new HTuple(((hv_SingularvaluesOfM.TupleSelect(hv_Indices.TupleSelect(
                0)))).TupleLess(1e-9))).TupleAnd(new HTuple(((hv_SingularvaluesOfM.TupleSelect(
                hv_Indices.TupleSelect(1)))).TupleLess(1e-9)))) != 0)
            {

                hv_Size.Dispose();
                hv_MatrixID_Mt.Dispose();
                hv_MatrixID_M.Dispose();
                hv_MatrixID_U.Dispose();
                hv_MatrixID_S.Dispose();
                hv_MatrixID_V.Dispose();
                hv_SingularvaluesOfM.Dispose();
                hv_Indices.Dispose();
                hv_N.Dispose();
                hv_MatrixID_N.Dispose();
                hv_MatrixID_MN.Dispose();
                hv_Distances.Dispose();

                return;
            }
            //
            //Get coordinates of the normal vector to the fitted plane
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_N.Dispose();
                HOperatorSet.GetValueMatrix(hv_MatrixID_V, ((new HTuple(0)).TupleConcat(1)).TupleConcat(
                    2), ((((hv_Indices.TupleSelect(0))).TupleConcat(hv_Indices.TupleSelect(0)))).TupleConcat(
                    hv_Indices.TupleSelect(0)), out hv_N);
            }
            hv_MatrixID_N.Dispose();
            HOperatorSet.CreateMatrix(3, 1, hv_N, out hv_MatrixID_N);
            hv_Nx.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_Nx = hv_N.TupleSelect(
                    0);
            }
            hv_Ny.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_Ny = hv_N.TupleSelect(
                    1);
            }
            hv_Nz.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_Nz = hv_N.TupleSelect(
                    2);
            }
            //
            //Compute the mean residual distance between the 3d points
            //and the fitted plane, in order to guess the quality of
            //the fitted plane:
            hv_MatrixID_MN.Dispose();
            HOperatorSet.MultMatrix(hv_MatrixID_M, hv_MatrixID_N, "AB", out hv_MatrixID_MN);
            hv_Distances.Dispose();
            HOperatorSet.GetFullMatrix(hv_MatrixID_MN, out hv_Distances);
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                {
                    HTuple
                      ExpTmpLocalVar_Distances = hv_Distances.TupleAbs()
                        ;
                    hv_Distances.Dispose();
                    hv_Distances = ExpTmpLocalVar_Distances;
                }
            }
            hv_MeanResidual.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_MeanResidual = (hv_Distances.TupleSum()
                    ) / hv_Size;
            }
            //

            hv_Size.Dispose();
            hv_MatrixID_Mt.Dispose();
            hv_MatrixID_M.Dispose();
            hv_MatrixID_U.Dispose();
            hv_MatrixID_S.Dispose();
            hv_MatrixID_V.Dispose();
            hv_SingularvaluesOfM.Dispose();
            hv_Indices.Dispose();
            hv_N.Dispose();
            hv_MatrixID_N.Dispose();
            hv_MatrixID_MN.Dispose();
            hv_Distances.Dispose();

            return;
        }

        public void get_light_plane_pose(HTuple hv_OriginX, HTuple hv_OriginY, HTuple hv_OriginZ,
            HTuple hv_NormalVectorX, HTuple hv_NormalVectorY, HTuple hv_NormalVectorZ, out HTuple hv_LightPlanePose)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Norm = new HTuple(), hv_HomMat3DIdentity = new HTuple();
            HTuple hv_Alpha = new HTuple(), hv_HomMat3DRotateAlpha = new HTuple();
            HTuple hv_N1x = new HTuple(), hv_N1y = new HTuple(), hv_N1z = new HTuple();
            HTuple hv_Beta = new HTuple(), hv_HomMat3DRotateBeta = new HTuple();
            HTuple hv_HomMat3DTranslate = new HTuple(), hv_HomMat3DTmp = new HTuple();
            HTuple hv_HomMat3DWorldToLightplane = new HTuple();
            // Initialize local and output iconic variables 
            hv_LightPlanePose = new HTuple();
            //This procedure determines a lightplane pose,
            //e.g., a pose whose plane defined by z=0 coincides
            //with the physical light plane.
            //
            //Test that the vector passed at input is not null
            hv_LightPlanePose.Dispose();
            hv_LightPlanePose = new HTuple();
            hv_Norm.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_Norm = ((hv_NormalVectorX * hv_NormalVectorX) + (hv_NormalVectorY * hv_NormalVectorY)) + (hv_NormalVectorZ * hv_NormalVectorZ);
            }
            if ((int)(new HTuple(((hv_Norm.TupleAbs())).TupleLess(1e-8))) != 0)
            {

                hv_Norm.Dispose();
                hv_HomMat3DIdentity.Dispose();
                hv_Alpha.Dispose();
                hv_HomMat3DRotateAlpha.Dispose();
                hv_N1x.Dispose();
                hv_N1y.Dispose();
                hv_N1z.Dispose();
                hv_Beta.Dispose();
                hv_HomMat3DRotateBeta.Dispose();
                hv_HomMat3DTranslate.Dispose();
                hv_HomMat3DTmp.Dispose();
                hv_HomMat3DWorldToLightplane.Dispose();

                return;
            }
            //In order to compute a light-plane pose, we determine
            //two rotations which align the unit vector of the z-axis
            //to the normal vector of the light plane, when applied
            //successively. For example, we can compute the angles
            //Alpha (rotation around the x-axis) and Beta (subsequent
            //rotation around the y-axis) in this successive order.
            //(The rotation around the z-axis is arbitrarily set
            //to zero).
            //
            //Determine the value of the angle Alpha and rotate the
            //normal vector to the plane y=0. This provides the
            //vector N1.
            hv_HomMat3DIdentity.Dispose();
            HOperatorSet.HomMat3dIdentity(out hv_HomMat3DIdentity);
            hv_Alpha.Dispose();
            HOperatorSet.TupleAtan2(hv_NormalVectorY, hv_NormalVectorZ, out hv_Alpha);
            hv_HomMat3DRotateAlpha.Dispose();
            HOperatorSet.HomMat3dRotate(hv_HomMat3DIdentity, hv_Alpha, "x", 0, 0, 0, out hv_HomMat3DRotateAlpha);
            hv_N1x.Dispose(); hv_N1y.Dispose(); hv_N1z.Dispose();
            HOperatorSet.AffineTransPoint3d(hv_HomMat3DRotateAlpha, hv_NormalVectorX, hv_NormalVectorY,
                hv_NormalVectorZ, out hv_N1x, out hv_N1y, out hv_N1z);
            //
            //Determine the value of the angle Beta by using the
            //coordinates of N1. Note that the rotation around the
            //y-axis with angle Beta is carried out in the counter
            //trigonometric direction, therefore we apply -Beta.
            hv_Beta.Dispose();
            HOperatorSet.TupleAtan2(hv_N1x, hv_N1z, out hv_Beta);
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_HomMat3DRotateBeta.Dispose();
                HOperatorSet.HomMat3dRotate(hv_HomMat3DIdentity, -hv_Beta, "y", 0, 0, 0, out hv_HomMat3DRotateBeta);
            }
            //
            //Create the LightPlanePose
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_HomMat3DTranslate.Dispose();
                HOperatorSet.HomMat3dTranslate(hv_HomMat3DIdentity, -hv_OriginX, -hv_OriginY,
                    -hv_OriginZ, out hv_HomMat3DTranslate);
            }
            hv_HomMat3DTmp.Dispose();
            HOperatorSet.HomMat3dCompose(hv_HomMat3DRotateAlpha, hv_HomMat3DTranslate, out hv_HomMat3DTmp);
            hv_HomMat3DWorldToLightplane.Dispose();
            HOperatorSet.HomMat3dCompose(hv_HomMat3DRotateBeta, hv_HomMat3DTmp, out hv_HomMat3DWorldToLightplane);
            hv_LightPlanePose.Dispose();
            HOperatorSet.HomMat3dToPose(hv_HomMat3DWorldToLightplane, out hv_LightPlanePose);

            hv_Norm.Dispose();
            hv_HomMat3DIdentity.Dispose();
            hv_Alpha.Dispose();
            hv_HomMat3DRotateAlpha.Dispose();
            hv_N1x.Dispose();
            hv_N1y.Dispose();
            hv_N1z.Dispose();
            hv_Beta.Dispose();
            hv_HomMat3DRotateBeta.Dispose();
            hv_HomMat3DTranslate.Dispose();
            hv_HomMat3DTmp.Dispose();
            hv_HomMat3DWorldToLightplane.Dispose();

            return;
            //
        }
        #endregion

        private void buttonTestCheck_Click(object sender, EventArgs e)
        {
            if (CheckImage != null)
            {
                //验证精度
                //hv_CameraParameters
                double poseX, poseY, poseZ, poseRX, poseRY, poseRZ;
                poseX = double.Parse(textBoxX.Text) / 1000;
                poseY = double.Parse(textBoxY.Text) / 1000;
                poseZ = double.Parse(textBoxZ.Text) / 1000;
                poseRX = double.Parse(textBoxRX.Text);
                poseRY = double.Parse(textBoxRY.Text);
                poseRZ = double.Parse(textBoxRZ.Text);


                HTuple hv_TmpCtrl_FindCalObjParNames = new HTuple();
                hv_TmpCtrl_FindCalObjParNames[0] = "gap_tolerance";
                hv_TmpCtrl_FindCalObjParNames[1] = "alpha";
                hv_TmpCtrl_FindCalObjParNames[2] = "skip_find_caltab";
                HTuple hv_TmpCtrl_FindCalObjParValues = new HTuple();
                hv_TmpCtrl_FindCalObjParValues[0] = 1;
                hv_TmpCtrl_FindCalObjParValues[1] = 1;
                hv_TmpCtrl_FindCalObjParValues[2] = "false";

                HOperatorSet.CreatePose(poseX, poseY, poseZ, poseRX, poseRY, poseRZ, "Rp+T", "gba", "point", out HTuple Pose);

                HOperatorSet.GetImageSize(CheckImage, out HTuple width, out HTuple height);
                HTuple hv_CalibHandle = GetCalibHandle(width, height);

                HObject hImage = CheckImage;
                if (isMapImage)
                {
                    HImage mapImage = new HImage();

                    // 计算去畸变映射
                    HCamPar camParIn = new HCamPar(hv_CameraParameters);
                    HCamPar camParOut = new HCamPar(hv_CameraParameters_out);


                    mapImage.GenRadialDistortionMap(camParIn, camParOut, "bilinear");

                    // 去畸变
                    HOperatorSet.MapImage(hImage, mapImage, out hImage);
                }
                
                HOperatorSet.FindCalibObject(hImage, hv_CalibHandle, 0, 0, 0, hv_TmpCtrl_FindCalObjParNames, hv_TmpCtrl_FindCalObjParValues);
                HOperatorSet.GetCalibDataObservPoints(hv_CalibHandle, 0, 0, 0, out HTuple hv_TmpCtrl_MarkRows, out HTuple hv_TmpCtrl_MarkColumns, out HTuple hv_TmpCtrl_Ind, out HTuple hv_CalibInCameraPose);


                HTuple X = new HTuple();
                HTuple Y = new HTuple();

                //if (isMapImage)
                //{
                //    HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters_out, Pose, hv_TmpCtrl_MarkRows, hv_TmpCtrl_MarkColumns, "m", out X, out Y);
                //}
                //else
                //{
                    HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, Pose, hv_TmpCtrl_MarkRows, hv_TmpCtrl_MarkColumns, "m", out X, out Y);
                //}


                List<double> dists = new List<double>();


                for (int i = 0; i < X.Length - 1; i++)
                {
                    double dx = (X[i + 1] - X[i]) * 1000;
                    double dy = (Y[i + 1] - Y[i]) * 1000;

                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    dists.Add(dist);

                    ShowMessage($"dists[{i}]:" + dist);

                }

            }
        }

        private void buttonLoadCheckImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择要加载的验证图片";
            openFileDialog.Filter = "PNG(*.png)|*.png|Bitmap(*.bmp)|*.bmp|JPEG(*.jpg)|*.jpg";
            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                try
                {
                    HalconDotNet.HOperatorSet.ReadImage(out CheckImage, openFileDialog.FileName);
                    ShowImage(CheckImage);
                }
                catch (Exception ex)
                {
                    ShowMessage($"加载图片{openFileDialog.FileName}失败：" + ex.Message, Color.Red);
                }
            }
            openFileDialog.Dispose();
        }

        private void buttonShowCheckImage_Click(object sender, EventArgs e)
        {
            ShowImage(CheckImage);
        }

        private void checkBox_mapImage_CheckedChanged(object sender, EventArgs e)
        {
            isMapImage = checkBox_mapImage.Checked;

            if(isMapImage)
            {
                HOperatorSet.ChangeRadialDistortionCamPar("adaptive", hv_CameraParameters, new HTuple(0), out hv_CameraParameters_out);
            }
        }

        private void checkBox_openLight_CheckedChanged(object sender, EventArgs e)
        {
            cam.SetLine1Inverter(checkBox_openLight.Checked);
        }

        private void checkBox_openFrontLight_CheckedChanged(object sender, EventArgs e)
        {
            cam.SetLine2Inverter(checkBox_openFrontLight.Checked);

        }
    }
}

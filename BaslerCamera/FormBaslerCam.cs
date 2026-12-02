using System;
using System.Collections.Generic;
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

        Stopwatch stopWatch = new Stopwatch();
        public FormBaslerCam()
        {
            InitializeComponent();
            dataGridViewLog.Columns[1].Width = panelWindow.Width - dataGridViewLog.Columns[0].Width - 23;
            ButtonsEnable(false);

            HalconDotNet.HWindowControl hWindowControl1 = new HalconDotNet.HWindowControl();
            //hWindowControl1.BackColor = System.Drawing.Color.Black;
            //hWindowControl1.BorderColor = System.Drawing.Color.Black;
            //hWindowControl1.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            hWindowControl1.Location = new System.Drawing.Point(0, 0);
            //hWindowControl1.Name = "hWindowControl1";
            hWindowControl1.Size = panelWindow.Size;
            //hWindowControl1.TabIndex = 0;
            hWindowControl1.WindowSize = panelWindow.Size;
            panelWindow.Controls.Add(hWindowControl1);
            hWindowControl1.Anchor = panelWindow.Anchor;
            HOperatorSet.SetWindowAttr("background_color", "black");
            HOperatorSet.OpenWindow(-1, -1, hWindowControl1.Width - 4, hWindowControl1.Height - 4, hWindowControl1.HalconWindow, "", "", out hv_WindowHandle);
            hWindowControl1.SizeChanged += HWindowControl1_SizeChanged;
        }

        private void HWindowControl1_SizeChanged(object sender, EventArgs e)
        {
            HWindowControl hWindowControl1 = (HWindowControl)sender;
            HOperatorSet.SetWindowExtents(hv_WindowHandle, -1, -1, hWindowControl1.Width - 4, hWindowControl1.Height - 4);

            dataGridViewLog.Columns[1].Width = panelWindow.Width - dataGridViewLog.Columns[0].Width - 23;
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
        private void btn_OneShot_Click(object sender, EventArgs e)
        {
            cam.SetLine2Inverter(false);
            cam.SetLine1Inverter(false);
            Thread.Sleep(100);

            if (cam.SetExposure((float)numericUpDown_time.Value))
            {
                cam.SetLine2Inverter(true);
                if (cam.OneShot(out HImage ho_Image))
                {
                    cam.SetLine2Inverter(false);
                    Thread.Sleep(100);

                    if (cam.SetExposure((float)numericUpDown_lightTime.Value))
                    {
                        cam.SetLine1Inverter(true);

                        if (cam.OneShot(out HImage ho_ImageLight))
                        {
                            cam.SetLine1Inverter(false);
                            Thread.Sleep(100);

                            Image序号++;

                            ImagesCalib.Add(Image序号.ToString(), ho_Image);
                            ImagesLight.Add(Image序号.ToString(), ho_ImageLight);
                            listBox图像列表.Items.Add(Image序号.ToString());
                            listBox图像列表.SelectedIndex = listBox图像列表.Items.Count - 1;
                        }
                        else
                        {
                            ShowMessage($"图像采集失败：" + cam.ErrMsg, Color.Red);
                        }
                    }
                    else
                    {
                        ShowMessage("曝光设置失败:" + cam.ErrMsg, Color.Red);
                    }
                }
                else
                {
                    ShowMessage($"图像采集失败：" + cam.ErrMsg, Color.Red);
                }
            }
            else
            {
                ShowMessage("曝光设置失败:" + cam.ErrMsg, Color.Red);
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


        void ShowImage(HObject hObject)
        {
            if (hObject == null)
            {
                HOperatorSet.ClearWindow(hv_WindowHandle);
                return;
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

        private void mainForm_Load(object sender, EventArgs e)
        {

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
                        int index = imagePath.LastIndexOf("_0.");
                        string lightPath = imagePath.Substring(0, index) + "_1" + imagePath.Substring(index + 2);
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
        /// 完成拟合后更新外参和图像上的坐标标记，并弹出光平面三维预览。
        /// </summary>
        /// <param name="sender">触发标定的按钮，处理过程无需读取该对象。</param>
        /// <param name="e">按钮的单击事件数据，处理过程无须读取其内容。</param>
        /// <remarks>没有标定图像时直接返回。单组图像识别失败或标定过程异常时，在主界面日志中记录错误。</remarks>
        private void button光面标定_Click(object sender, EventArgs e)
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
                            HOperatorSet.FindCalibObject(hImage, hv_CalibHandle, 0, 0, id, hv_TmpCtrl_FindCalObjParNames, hv_TmpCtrl_FindCalObjParValues);
                            HOperatorSet.GetCalibDataObservPoints(hv_CalibHandle, 0, 0, id, out HTuple hv_TmpCtrl_MarkRows, out HTuple hv_TmpCtrl_MarkColumns, out HTuple hv_TmpCtrl_Ind, out HTuple hv_CalibInCameraPose);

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
        /// 将 HALCON 拟合输入和最终位姿转换成毫米单位的三维场景，并在主界面线程打开独立预览窗体。
        /// 从齐次变换的旋转部分取出平面局部 X、Y 轴在相机坐标系中的方向，用于保持预览与输出位姿一致。
        /// </summary>
        /// <param name="planePose">标定输出的 HALCON 位姿，将光平面局部坐标变换到相机坐标系，平移单位为米。</param>
        /// <param name="pointXs">参与拟合的点在相机坐标系中的 X 坐标，单位为米。</param>
        /// <param name="pointYs">与 X 坐标逐点对应的 Y 坐标，单位为米。</param>
        /// <param name="pointZs">与 X 坐标逐点对应的 Z 坐标，单位为米。</param>
        /// <remarks>
        /// 调用期间输入元组必须有效，三个点坐标元组须非空且等长。窗口仅持有转换后的场景数据，
        /// 重新标定时替换旧预览。预览出错会记录到主界面日志，已更新的标定位姿仍可保存。
        /// </remarks>
        private void ShowLightPlanePreview(HTuple planePose, HTuple pointXs, HTuple pointYs, HTuple pointZs)
        {
            LightPlanePreviewForm preview = null;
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
                    preview = new LightPlanePreviewForm(points, origin, axisX, axisY);
                }

                foreach (Form ownedForm in OwnedForms)
                {
                    if (ownedForm is LightPlanePreviewForm)
                    {
                        ownedForm.Close();
                        break;
                    }
                }
                preview.Show(this);
            }
            catch (Exception ex)
            {
                preview?.Dispose();
                ShowMessage("光平面三维预览失败：" + ex.Message, Color.Red);
            }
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

        HTuple LightInCamPose = null;
        private void ShowCamPose(HTuple hv_Pose)
        {
            textBoxX.Text = $"{hv_Pose[0].D * 1000:G6}";
            textBoxY.Text = $"{hv_Pose[1].D * 1000:G6}";
            textBoxZ.Text = $"{hv_Pose[2].D * 1000:G6}";
            textBoxRX.Text = $"{hv_Pose[3].D:G6}";
            textBoxRY.Text = $"{hv_Pose[4].D:G6}";
            textBoxRZ.Text = $"{hv_Pose[5].D:G6}";
            LightInCamPose = hv_Pose;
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
        private double GetCalibrationBoardRegionMargin(HTuple hv_MarkRows, HTuple hv_MarkColumns)
        {
            List<double> nearestNeighborDistances = new List<double>();
            for (int i = 0; i < hv_MarkRows.Length; i++)
            {
                double nearestDistance = double.MaxValue;
                for (int j = 0; j < hv_MarkRows.Length; j++)
                {
                    if (i == j)
                    {
                        continue;
                    }

                    double rowDistance = hv_MarkRows[i].D - hv_MarkRows[j].D;
                    double columnDistance = hv_MarkColumns[i].D - hv_MarkColumns[j].D;
                    double distance = Math.Sqrt(rowDistance * rowDistance + columnDistance * columnDistance);
                    if (distance > 1.0 && distance < nearestDistance)
                    {
                        nearestDistance = distance;
                    }
                }

                if (nearestDistance < double.MaxValue)
                {
                    nearestNeighborDistances.Add(nearestDistance);
                }
            }

            if (nearestNeighborDistances.Count == 0)
            {
                return 5.5;
            }

            nearestNeighborDistances.Sort();
            int percentileIndex = (int)Math.Ceiling(nearestNeighborDistances.Count * 0.9) - 1;
            return Math.Max(5.5, nearestNeighborDistances[percentileIndex] * 0.75);
        }

        public void compute_3d_coordinates_of_light_line_in_board_region(HObject ho_ProfileImage, HObject ho_CalibImage,
            HTuple hv_MarkRows, HTuple hv_MarkColumns, HTuple hv_MinGray,
            HTuple hv_CameraParameters, HTuple hv_LocalCameraPose, HTuple hv_ReferenceCameraPose,
            out HTuple hv_X, out HTuple hv_Y, out HTuple hv_Z)
        {
            hv_X = new HTuple();
            hv_Y = new HTuple();
            hv_Z = new HTuple();

            if (hv_MarkRows == null || hv_MarkColumns == null || hv_MarkRows.Length < 3 || hv_MarkRows.Length != hv_MarkColumns.Length)
            {
                throw new ArgumentException("未能从标定图像中获取足够的标定板特征点，无法限定激光提取区域。");
            }

            HOperatorSet.GetImageSize(ho_ProfileImage, out HTuple profileWidth, out HTuple profileHeight);
            HOperatorSet.GetImageSize(ho_CalibImage, out HTuple calibWidth, out HTuple calibHeight);
            if (profileWidth.I != calibWidth.I || profileHeight.I != calibHeight.I)
            {
                throw new ArgumentException("激光图像与标定图像尺寸不一致，无法使用标定板区域提取激光。");
            }

            HObject ho_MarkRegion = null;
            HObject ho_BoardHull = null;
            HObject ho_BoardRegionDilated = null;
            HObject ho_CalibDomain = null;
            HObject ho_BoardRegion = null;
            HObject ho_ProfileDomain = null;
            HObject ho_ValidBoardRegion = null;
            HObject ho_FullProfileImage = null;
            HObject ho_FullDomain = null;
            HObject ho_OutsideBoard = null;
            HObject ho_ProfileImageInBoard = null;
            try
            {
                // 标定特征点来自当前 hImage；凸包覆盖标定板主体，再按点间距扩张到板边。
                HOperatorSet.GenRegionPoints(out ho_MarkRegion, hv_MarkRows, hv_MarkColumns);
                HOperatorSet.ShapeTrans(ho_MarkRegion, out ho_BoardHull, "convex");
                double boardMargin = GetCalibrationBoardRegionMargin(hv_MarkRows, hv_MarkColumns);
                HOperatorSet.DilationCircle(ho_BoardHull, out ho_BoardRegionDilated, boardMargin);
                HOperatorSet.GetDomain(ho_CalibImage, out ho_CalibDomain);
                HOperatorSet.Intersection(ho_BoardRegionDilated, ho_CalibDomain, out ho_BoardRegion);

                // sheet-of-light 测量使用完整 domain，板外像素置零以避免外接矩形内的背景激光被提取。
                HOperatorSet.GetDomain(ho_ProfileImage, out ho_ProfileDomain);
                HOperatorSet.Intersection(ho_BoardRegion, ho_ProfileDomain, out ho_ValidBoardRegion);
                HOperatorSet.FullDomain(ho_ProfileImage, out ho_FullProfileImage);
                HOperatorSet.GetDomain(ho_FullProfileImage, out ho_FullDomain);
                HOperatorSet.Difference(ho_FullDomain, ho_ValidBoardRegion, out ho_OutsideBoard);
                HOperatorSet.PaintRegion(ho_OutsideBoard, ho_FullProfileImage, out ho_ProfileImageInBoard, 0, "fill");

                HOperatorSet.WriteImage(ho_ProfileImageInBoard, "jpg", 0, "ho_ProfileImageInBoard.jpg");

                HTuple hv_EffectiveMinGray = hv_MinGray.I > 0 ? hv_MinGray : new HTuple(1);
                compute_3d_coordinates_of_light_line(ho_ProfileImageInBoard, hv_EffectiveMinGray, hv_CameraParameters,
                    hv_LocalCameraPose, hv_ReferenceCameraPose, out hv_X, out hv_Y, out hv_Z);
            }
            finally
            {
                ho_MarkRegion?.Dispose();
                ho_BoardHull?.Dispose();
                ho_BoardRegionDilated?.Dispose();
                ho_CalibDomain?.Dispose();
                ho_BoardRegion?.Dispose();
                ho_ProfileDomain?.Dispose();
                ho_ValidBoardRegion?.Dispose();
                ho_FullProfileImage?.Dispose();
                ho_FullDomain?.Dispose();
                ho_OutsideBoard?.Dispose();
                ho_ProfileImageInBoard?.Dispose();
            }
        }
        public void compute_3d_coordinates_of_light_line(HObject ho_ProfileImage, HTuple hv_MinGray,
    HTuple hv_CameraParameters, HTuple hv_LocalCameraPose, HTuple hv_ReferenceCameraPose,
    out HTuple hv_X, out HTuple hv_Y, out HTuple hv_Z)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Region, ho_RegionDilation, ho_ProfileRegion;
            HObject ho_Domain, ho_Disparity, ho_DisparityDomain;

            // Local control variables 

            HTuple hv_DoTransform = new HTuple(), hv_HomMat3D_LocalToCam = new HTuple();
            HTuple hv_HomMat3D_ReferenceToCam = new HTuple(), hv_HomMat3D_CamToReference = new HTuple();
            HTuple hv_HomMat3D_LocalToReference = new HTuple(), hv_Phi = new HTuple();
            HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
            HTuple hv_SheetOfLightHandle = new HTuple(), hv_Rows = new HTuple();
            HTuple hv_Columns = new HTuple(), hv_Disparities = new HTuple();
            HTuple hv_LocalCameraPose_COPY_INP_TMP = new HTuple(hv_LocalCameraPose);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_ProfileRegion);
            HOperatorSet.GenEmptyObj(out ho_Domain);
            HOperatorSet.GenEmptyObj(out ho_Disparity);
            HOperatorSet.GenEmptyObj(out ho_DisparityDomain);
            hv_X = new HTuple();
            hv_Y = new HTuple();
            hv_Z = new HTuple();
            //This procedure computes the 3D-coordinates of the light
            //line points
            //
            //The extraction of the coordinates of light line points in
            //the image coordinate system is performed by using the
            //operator measure_profile_sheet_of_light.
            //The 3D-coordinates are computed by projecting the extracted
            //coordinates to the plane z=0 of the local coordinate system.
            //Then those coordinates are transformed to the reference pose.
            //Note that if no local coordinate system is explicitly
            //provided, the reference coordinate system is used instead.
            //
            //WARNING: if the profile is not oriented roughly horizontal
            //         empty tuples are returned for X, Y and Z.
            //
            //Initialize the output controls
            hv_X.Dispose();
            hv_X = new HTuple();
            hv_Y.Dispose();
            hv_Y = new HTuple();
            hv_Z.Dispose();
            hv_Z = new HTuple();
            //
            //Check LocalCameraPose in order to determine if a transform
            //has to be applied after the projection from the camera to
            //the z=0 plane
            if ((int)(new HTuple(hv_LocalCameraPose_COPY_INP_TMP.TupleEqual(new HTuple()))) != 0)
            {
                hv_DoTransform.Dispose();
                hv_DoTransform = 0;
                hv_LocalCameraPose_COPY_INP_TMP.Dispose();
                hv_LocalCameraPose_COPY_INP_TMP = new HTuple(hv_ReferenceCameraPose);
            }
            else if ((int)(new HTuple(hv_LocalCameraPose_COPY_INP_TMP.TupleEqual(hv_ReferenceCameraPose))) != 0)
            {
                hv_DoTransform.Dispose();
                hv_DoTransform = 0;
                //
            }
            else
            {
                hv_DoTransform.Dispose();
                hv_DoTransform = 1;
            }
            //
            //Compute the pose for the projection of the
            //local coordinate system to the plane z=0
            hv_HomMat3D_LocalToCam.Dispose();
            HOperatorSet.PoseToHomMat3d(hv_LocalCameraPose_COPY_INP_TMP, out hv_HomMat3D_LocalToCam);
            //
            //Compute the homography which transform the 3D-coordinates
            //of points from the local coordinate system to the reference
            //coordinate system
            if ((int)(hv_DoTransform) != 0)
            {
                hv_HomMat3D_ReferenceToCam.Dispose();
                HOperatorSet.PoseToHomMat3d(hv_ReferenceCameraPose, out hv_HomMat3D_ReferenceToCam);
                hv_HomMat3D_CamToReference.Dispose();
                HOperatorSet.HomMat3dInvert(hv_HomMat3D_ReferenceToCam, out hv_HomMat3D_CamToReference);
                hv_HomMat3D_LocalToReference.Dispose();
                HOperatorSet.HomMat3dCompose(hv_HomMat3D_CamToReference, hv_HomMat3D_LocalToCam,
                    out hv_HomMat3D_LocalToReference);
            }
            //
            //Determine the profile region and test if the profile is
            //oriented roughly horizontal
            ho_Region.Dispose();
            HOperatorSet.Threshold(ho_ProfileImage, out ho_Region, hv_MinGray, 999999999);
            hv_Phi.Dispose();
            HOperatorSet.OrientationRegion(ho_Region, out hv_Phi);
            if ((int)((new HTuple(((hv_Phi.TupleCos())).TupleGreater((new HTuple((new HTuple(135)).TupleRad()
                )).TupleCos()))).TupleAnd(new HTuple(((hv_Phi.TupleCos())).TupleLess((new HTuple((new HTuple(45)).TupleRad()
                )).TupleCos())))) != 0)
            {
                //The detected profile is NOT oriented roughly horizontal,
                //therefore return empty tuples X, Y and Z.
                ho_Region.Dispose();
                ho_RegionDilation.Dispose();
                ho_ProfileRegion.Dispose();
                ho_Domain.Dispose();
                ho_Disparity.Dispose();
                ho_DisparityDomain.Dispose();

                hv_LocalCameraPose_COPY_INP_TMP.Dispose();
                hv_DoTransform.Dispose();
                hv_HomMat3D_LocalToCam.Dispose();
                hv_HomMat3D_ReferenceToCam.Dispose();
                hv_HomMat3D_CamToReference.Dispose();
                hv_HomMat3D_LocalToReference.Dispose();
                hv_Phi.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_SheetOfLightHandle.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv_Disparities.Dispose();

                return;
            }
            ho_RegionDilation.Dispose();
            HOperatorSet.DilationCircle(ho_Region, out ho_RegionDilation, 5.5);
            hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
            HOperatorSet.SmallestRectangle1(ho_RegionDilation, out hv_Row1, out hv_Column1,
                out hv_Row2, out hv_Column2);
            ho_ProfileRegion.Dispose();
            HOperatorSet.GenRectangle1(out ho_ProfileRegion, hv_Row1, hv_Column1, hv_Row2,
                hv_Column2);
            ho_Domain.Dispose();
            HOperatorSet.GetDomain(ho_ProfileImage, out ho_Domain);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.Intersection(ho_ProfileRegion, ho_Domain, out ExpTmpOutVar_0);
                ho_ProfileRegion.Dispose();
                ho_ProfileRegion = ExpTmpOutVar_0;
            }
            //
            //Get the 2D-coordinates of the points on the light line
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_SheetOfLightHandle.Dispose();
                HOperatorSet.CreateSheetOfLightModel(ho_ProfileRegion, (new HTuple("min_gray")).TupleConcat(
                    "num_profiles"), hv_MinGray.TupleConcat(1), out hv_SheetOfLightHandle);
            }
            HOperatorSet.MeasureProfileSheetOfLight(ho_ProfileImage, hv_SheetOfLightHandle,
                new HTuple());
            ho_Disparity.Dispose();
            HOperatorSet.GetSheetOfLightResult(out ho_Disparity, hv_SheetOfLightHandle, "disparity");
            //
            //Get the 3D-coordinates of the points on the light line
            //in the coordinate system defined by ReferenceCameraPose
            ho_DisparityDomain.Dispose();
            HOperatorSet.GetDomain(ho_Disparity, out ho_DisparityDomain);
            hv_Rows.Dispose(); hv_Columns.Dispose();
            HOperatorSet.GetRegionPoints(ho_DisparityDomain, out hv_Rows, out hv_Columns);
            hv_Disparities.Dispose();
            HOperatorSet.GetGrayval(ho_Disparity, hv_Rows, hv_Columns, out hv_Disparities);
            //
            //Project those points to the z=0 plane of the WCS
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_X.Dispose(); hv_Y.Dispose();
                HOperatorSet.ImagePointsToWorldPlane(hv_CameraParameters, hv_LocalCameraPose_COPY_INP_TMP,
                    hv_Disparities, hv_Columns + hv_Column1, 1.0, out hv_X, out hv_Y);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_Z.Dispose();
                HOperatorSet.TupleGenConst(new HTuple(hv_Columns.TupleLength()), 0.0, out hv_Z);
            }
            //
            //If necessary, transform the 3D-coordinates from the
            //local coordinate system to the reference coordinate
            //system
            if ((int)(hv_DoTransform) != 0)
            {
                {
                    HTuple ExpTmpOutVar_0; HTuple ExpTmpOutVar_1; HTuple ExpTmpOutVar_2;
                    HOperatorSet.AffineTransPoint3d(hv_HomMat3D_LocalToReference, hv_X, hv_Y, hv_Z,
                        out ExpTmpOutVar_0, out ExpTmpOutVar_1, out ExpTmpOutVar_2);
                    hv_X.Dispose();
                    hv_X = ExpTmpOutVar_0;
                    hv_Y.Dispose();
                    hv_Y = ExpTmpOutVar_1;
                    hv_Z.Dispose();
                    hv_Z = ExpTmpOutVar_2;
                }
            }
            ho_Region.Dispose();
            ho_RegionDilation.Dispose();
            ho_ProfileRegion.Dispose();
            ho_Domain.Dispose();
            ho_Disparity.Dispose();
            ho_DisparityDomain.Dispose();

            hv_LocalCameraPose_COPY_INP_TMP.Dispose();
            hv_DoTransform.Dispose();
            hv_HomMat3D_LocalToCam.Dispose();
            hv_HomMat3D_ReferenceToCam.Dispose();
            hv_HomMat3D_CamToReference.Dispose();
            hv_HomMat3D_LocalToReference.Dispose();
            hv_Phi.Dispose();
            hv_Row1.Dispose();
            hv_Column1.Dispose();
            hv_Row2.Dispose();
            hv_Column2.Dispose();
            hv_SheetOfLightHandle.Dispose();
            hv_Rows.Dispose();
            hv_Columns.Dispose();
            hv_Disparities.Dispose();

            return;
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

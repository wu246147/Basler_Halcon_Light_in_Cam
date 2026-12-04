namespace BaslerCamera
{
    partial class FormBaslerCam
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 释放主窗口持有的外参副本、组件以及图像和验收页的子控件。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                LightInCamPose?.Dispose();
                LightInCamPose = null;
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 初始化主窗口的固定布局、页签和事件绑定，为运行时图像和三维控件保留显示区域。
        /// 由构造函数在 UI 线程调用一次，创建的子控件由主窗口管理。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBaslerCam));
            this.btn_FindCam = new System.Windows.Forms.Button();
            this.btn_OpenCam = new System.Windows.Forms.Button();
            this.comboBox_CamID = new System.Windows.Forms.ComboBox();
            this.btn_OneShot = new System.Windows.Forms.Button();
            this.btn_KeepShot = new System.Windows.Forms.Button();
            this.btn_CloseCam = new System.Windows.Forms.Button();
            this.btn_SetCamExposure = new System.Windows.Forms.Button();
            this.numericUpDown_time = new System.Windows.Forms.NumericUpDown();
            this.btn_GetCamExposure = new System.Windows.Forms.Button();
            this.panelWindow = new System.Windows.Forms.Panel();
            this.viewTabs = new System.Windows.Forms.TabControl();
            this.imageTab = new System.Windows.Forms.TabPage();
            this.imageHost = new System.Windows.Forms.Panel();
            this.acceptanceTab = new System.Windows.Forms.TabPage();
            this.acceptancePanel = new BaslerCamera.LightPlaneAcceptancePanel();
            this.lightPlanePreviewTab = new System.Windows.Forms.TabPage();
            this.lightPlanePreviewHost = new System.Windows.Forms.Panel();
            this.lightPlanePreviewHint = new System.Windows.Forms.Label();
            this.listBox图像列表 = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox描述文件路径 = new System.Windows.Forms.TextBox();
            this.button浏览描述文件 = new System.Windows.Forms.Button();
            this.button移除 = new System.Windows.Forms.Button();
            this.button移除全部 = new System.Windows.Forms.Button();
            this.button加载图像 = new System.Windows.Forms.Button();
            this.button光面标定 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBox_openLight = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.radioButton_激光图 = new System.Windows.Forms.RadioButton();
            this.radioButton_平面图 = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.button保存全部图像 = new System.Windows.Forms.Button();
            this.button保存图像 = new System.Windows.Forms.Button();
            this.numericUpDown_提取阈值 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_lightTime = new System.Windows.Forms.NumericUpDown();
            this.button保存内参 = new System.Windows.Forms.Button();
            this.button保存外参 = new System.Windows.Forms.Button();
            this.button加载外参 = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.checkBox_mapImage = new System.Windows.Forms.CheckBox();
            this.checkBox手动输入 = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.button加载内参 = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox图像高 = new System.Windows.Forms.TextBox();
            this.textBox图像宽 = new System.Windows.Forms.TextBox();
            this.textBox中心y = new System.Windows.Forms.TextBox();
            this.textBox中心x = new System.Windows.Forms.TextBox();
            this.textBoxKappa = new System.Windows.Forms.TextBox();
            this.textBox焦距 = new System.Windows.Forms.TextBox();
            this.textBox像元高 = new System.Windows.Forms.TextBox();
            this.textBox像元宽 = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.textBoxX = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.textBoxRX = new System.Windows.Forms.TextBox();
            this.textBoxY = new System.Windows.Forms.TextBox();
            this.textBoxRY = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.textBoxZ = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.textBoxRZ = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.dataGridViewLog = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.buttonTestCheck = new System.Windows.Forms.Button();
            this.buttonLightPlaneAcceptance = new System.Windows.Forms.Button();
            this.buttonShowCheckImage = new System.Windows.Forms.Button();
            this.buttonLoadCheckImage = new System.Windows.Forms.Button();
            this.checkBox_openFrontLight = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_time)).BeginInit();
            this.panelWindow.SuspendLayout();
            this.viewTabs.SuspendLayout();
            this.imageTab.SuspendLayout();
            this.acceptanceTab.SuspendLayout();
            this.lightPlanePreviewTab.SuspendLayout();
            this.lightPlanePreviewHost.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_提取阈值)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_lightTime)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLog)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_FindCam
            // 
            this.btn_FindCam.Location = new System.Drawing.Point(93, 19);
            this.btn_FindCam.Name = "btn_FindCam";
            this.btn_FindCam.Size = new System.Drawing.Size(75, 23);
            this.btn_FindCam.TabIndex = 1;
            this.btn_FindCam.Text = "扫描相机";
            this.btn_FindCam.UseVisualStyleBackColor = true;
            this.btn_FindCam.Click += new System.EventHandler(this.btn_FindCam_Click);
            // 
            // btn_OpenCam
            // 
            this.btn_OpenCam.Location = new System.Drawing.Point(174, 19);
            this.btn_OpenCam.Name = "btn_OpenCam";
            this.btn_OpenCam.Size = new System.Drawing.Size(75, 23);
            this.btn_OpenCam.TabIndex = 3;
            this.btn_OpenCam.Text = "打开相机";
            this.btn_OpenCam.UseVisualStyleBackColor = true;
            this.btn_OpenCam.Click += new System.EventHandler(this.btn_OpenCam_Click);
            // 
            // comboBox_CamID
            // 
            this.comboBox_CamID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_CamID.FormattingEnabled = true;
            this.comboBox_CamID.Location = new System.Drawing.Point(14, 20);
            this.comboBox_CamID.Name = "comboBox_CamID";
            this.comboBox_CamID.Size = new System.Drawing.Size(73, 20);
            this.comboBox_CamID.TabIndex = 4;
            this.comboBox_CamID.TextChanged += new System.EventHandler(this.comboBox_CamID_TextChanged);
            // 
            // btn_OneShot
            // 
            this.btn_OneShot.Location = new System.Drawing.Point(174, 194);
            this.btn_OneShot.Name = "btn_OneShot";
            this.btn_OneShot.Size = new System.Drawing.Size(75, 23);
            this.btn_OneShot.TabIndex = 5;
            this.btn_OneShot.Text = "单帧采集";
            this.btn_OneShot.UseVisualStyleBackColor = true;
            this.btn_OneShot.Click += new System.EventHandler(this.btn_OneShot_Click);
            // 
            // btn_KeepShot
            // 
            this.btn_KeepShot.Location = new System.Drawing.Point(255, 194);
            this.btn_KeepShot.Name = "btn_KeepShot";
            this.btn_KeepShot.Size = new System.Drawing.Size(75, 23);
            this.btn_KeepShot.TabIndex = 6;
            this.btn_KeepShot.Text = "连续采集";
            this.btn_KeepShot.UseVisualStyleBackColor = true;
            this.btn_KeepShot.Click += new System.EventHandler(this.btn_KeepShot_Click);
            // 
            // btn_CloseCam
            // 
            this.btn_CloseCam.Location = new System.Drawing.Point(255, 19);
            this.btn_CloseCam.Name = "btn_CloseCam";
            this.btn_CloseCam.Size = new System.Drawing.Size(75, 23);
            this.btn_CloseCam.TabIndex = 8;
            this.btn_CloseCam.Text = "关闭相机";
            this.btn_CloseCam.UseVisualStyleBackColor = true;
            this.btn_CloseCam.Click += new System.EventHandler(this.btn_CloseCam_Click);
            // 
            // btn_SetCamExposure
            // 
            this.btn_SetCamExposure.Location = new System.Drawing.Point(132, 49);
            this.btn_SetCamExposure.Name = "btn_SetCamExposure";
            this.btn_SetCamExposure.Size = new System.Drawing.Size(75, 21);
            this.btn_SetCamExposure.TabIndex = 9;
            this.btn_SetCamExposure.Text = "设置曝光";
            this.btn_SetCamExposure.UseVisualStyleBackColor = true;
            this.btn_SetCamExposure.Click += new System.EventHandler(this.btn_SetCamExposure_Click);
            // 
            // numericUpDown_time
            // 
            this.numericUpDown_time.Increment = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDown_time.Location = new System.Drawing.Point(53, 49);
            this.numericUpDown_time.Maximum = new decimal(new int[] {
            1600000,
            0,
            0,
            0});
            this.numericUpDown_time.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown_time.Name = "numericUpDown_time";
            this.numericUpDown_time.Size = new System.Drawing.Size(73, 21);
            this.numericUpDown_time.TabIndex = 10;
            this.numericUpDown_time.Value = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            // 
            // btn_GetCamExposure
            // 
            this.btn_GetCamExposure.Location = new System.Drawing.Point(213, 48);
            this.btn_GetCamExposure.Name = "btn_GetCamExposure";
            this.btn_GetCamExposure.Size = new System.Drawing.Size(75, 23);
            this.btn_GetCamExposure.TabIndex = 11;
            this.btn_GetCamExposure.Text = "获取曝光";
            this.btn_GetCamExposure.UseVisualStyleBackColor = true;
            this.btn_GetCamExposure.Click += new System.EventHandler(this.btn_GetCamExposure_Click);
            // 
            // panelWindow
            // 
            this.panelWindow.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelWindow.Location = new System.Drawing.Point(12, 12);
            this.panelWindow.Controls.Add(this.viewTabs);
            this.panelWindow.Name = "panelWindow";
            this.panelWindow.Size = new System.Drawing.Size(626, 532);
            this.panelWindow.TabIndex = 26;
            //
            // 主显示区页签
            //
            this.viewTabs.Controls.Add(this.imageTab);
            this.viewTabs.Controls.Add(this.acceptanceTab);
            this.viewTabs.Controls.Add(this.lightPlanePreviewTab);
            this.viewTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewTabs.Name = "viewTabs";
            this.viewTabs.SelectedIndex = 0;
            this.viewTabs.Size = new System.Drawing.Size(626, 532);
            this.viewTabs.TabIndex = 0;
            //
            // 图像页
            //
            this.imageTab.Controls.Add(this.imageHost);
            this.imageTab.Location = new System.Drawing.Point(4, 22);
            this.imageTab.Name = "imageTab";
            this.imageTab.Size = new System.Drawing.Size(618, 506);
            this.imageTab.TabIndex = 0;
            this.imageTab.Text = "图像";
            //
            // HALCON 图像宿主
            //
            this.imageHost.BackColor = System.Drawing.Color.Black;
            this.imageHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imageHost.Name = "imageHost";
            this.imageHost.Size = new System.Drawing.Size(618, 506);
            this.imageHost.TabIndex = 0;
            //
            // 独立验收页
            //
            this.acceptanceTab.Controls.Add(this.acceptancePanel);
            this.acceptanceTab.Location = new System.Drawing.Point(4, 22);
            this.acceptanceTab.Name = "acceptanceTab";
            this.acceptanceTab.Size = new System.Drawing.Size(618, 506);
            this.acceptanceTab.TabIndex = 1;
            this.acceptanceTab.Text = "光平面独立验收";
            //
            // 独立验收控件
            //
            this.acceptancePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acceptancePanel.Name = "acceptancePanel";
            this.acceptancePanel.Size = new System.Drawing.Size(618, 506);
            this.acceptancePanel.TabIndex = 0;
            //
            // 光平面三维页
            //
            this.lightPlanePreviewTab.Controls.Add(this.lightPlanePreviewHost);
            this.lightPlanePreviewTab.Location = new System.Drawing.Point(4, 22);
            this.lightPlanePreviewTab.Name = "lightPlanePreviewTab";
            this.lightPlanePreviewTab.Size = new System.Drawing.Size(618, 506);
            this.lightPlanePreviewTab.TabIndex = 2;
            this.lightPlanePreviewTab.Text = "光平面三维";
            //
            // Helix 三维宿主
            //
            this.lightPlanePreviewHost.Controls.Add(this.lightPlanePreviewHint);
            this.lightPlanePreviewHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightPlanePreviewHost.Name = "lightPlanePreviewHost";
            this.lightPlanePreviewHost.Size = new System.Drawing.Size(618, 506);
            this.lightPlanePreviewHost.TabIndex = 0;
            //
            // 三维空白页提示
            //
            this.lightPlanePreviewHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightPlanePreviewHint.Name = "lightPlanePreviewHint";
            this.lightPlanePreviewHint.Size = new System.Drawing.Size(618, 506);
            this.lightPlanePreviewHint.TabIndex = 0;
            this.lightPlanePreviewHint.Text = "完成光平面标定或独立验收后，在此查看三维结果。";
            this.lightPlanePreviewHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // listBox图像列表
            // 
            this.listBox图像列表.FormattingEnabled = true;
            this.listBox图像列表.ItemHeight = 12;
            this.listBox图像列表.Location = new System.Drawing.Point(14, 194);
            this.listBox图像列表.Name = "listBox图像列表";
            this.listBox图像列表.Size = new System.Drawing.Size(151, 112);
            this.listBox图像列表.TabIndex = 30;
            this.listBox图像列表.SelectedIndexChanged += new System.EventHandler(this.listBox图像列表_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 31;
            this.label1.Text = "描述文件:";
            // 
            // textBox描述文件路径
            // 
            this.textBox描述文件路径.Location = new System.Drawing.Point(77, 108);
            this.textBox描述文件路径.Name = "textBox描述文件路径";
            this.textBox描述文件路径.Size = new System.Drawing.Size(172, 21);
            this.textBox描述文件路径.TabIndex = 32;
            // 
            // button浏览描述文件
            // 
            this.button浏览描述文件.Location = new System.Drawing.Point(255, 107);
            this.button浏览描述文件.Name = "button浏览描述文件";
            this.button浏览描述文件.Size = new System.Drawing.Size(75, 23);
            this.button浏览描述文件.TabIndex = 33;
            this.button浏览描述文件.Text = "浏览";
            this.button浏览描述文件.UseVisualStyleBackColor = true;
            this.button浏览描述文件.Click += new System.EventHandler(this.button浏览描述文件_Click);
            // 
            // button移除
            // 
            this.button移除.Location = new System.Drawing.Point(174, 223);
            this.button移除.Name = "button移除";
            this.button移除.Size = new System.Drawing.Size(75, 23);
            this.button移除.TabIndex = 33;
            this.button移除.Text = "移除";
            this.button移除.UseVisualStyleBackColor = true;
            this.button移除.Click += new System.EventHandler(this.button移除_Click);
            // 
            // button移除全部
            // 
            this.button移除全部.Location = new System.Drawing.Point(255, 223);
            this.button移除全部.Name = "button移除全部";
            this.button移除全部.Size = new System.Drawing.Size(75, 23);
            this.button移除全部.TabIndex = 33;
            this.button移除全部.Text = "移除全部";
            this.button移除全部.UseVisualStyleBackColor = true;
            this.button移除全部.Click += new System.EventHandler(this.button移除全部_Click);
            // 
            // button加载图像
            // 
            this.button加载图像.Location = new System.Drawing.Point(174, 252);
            this.button加载图像.Name = "button加载图像";
            this.button加载图像.Size = new System.Drawing.Size(75, 23);
            this.button加载图像.TabIndex = 33;
            this.button加载图像.Text = "加载图像";
            this.button加载图像.UseVisualStyleBackColor = true;
            this.button加载图像.Click += new System.EventHandler(this.button加载图像_Click);
            // 
            // button光面标定
            // 
            this.button光面标定.Location = new System.Drawing.Point(255, 281);
            this.button光面标定.Name = "button光面标定";
            this.button光面标定.Size = new System.Drawing.Size(75, 23);
            this.button光面标定.TabIndex = 33;
            this.button光面标定.Text = "光面标定";
            this.button光面标定.UseVisualStyleBackColor = true;
            this.button光面标定.Click += new System.EventHandler(this.button光面标定_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.checkBox_openFrontLight);
            this.groupBox1.Controls.Add(this.checkBox_openLight);
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Controls.Add(this.comboBox_CamID);
            this.groupBox1.Controls.Add(this.button光面标定);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.btn_FindCam);
            this.groupBox1.Controls.Add(this.btn_OpenCam);
            this.groupBox1.Controls.Add(this.button移除全部);
            this.groupBox1.Controls.Add(this.btn_OneShot);
            this.groupBox1.Controls.Add(this.button保存全部图像);
            this.groupBox1.Controls.Add(this.button保存图像);
            this.groupBox1.Controls.Add(this.button加载图像);
            this.groupBox1.Controls.Add(this.btn_KeepShot);
            this.groupBox1.Controls.Add(this.button移除);
            this.groupBox1.Controls.Add(this.button浏览描述文件);
            this.groupBox1.Controls.Add(this.numericUpDown_提取阈值);
            this.groupBox1.Controls.Add(this.btn_CloseCam);
            this.groupBox1.Controls.Add(this.numericUpDown_lightTime);
            this.groupBox1.Controls.Add(this.btn_SetCamExposure);
            this.groupBox1.Controls.Add(this.numericUpDown_time);
            this.groupBox1.Controls.Add(this.btn_GetCamExposure);
            this.groupBox1.Controls.Add(this.listBox图像列表);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox描述文件路径);
            this.groupBox1.Location = new System.Drawing.Point(652, 180);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(343, 314);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "内参标定工具";
            // 
            // checkBox_openLight
            // 
            this.checkBox_openLight.AutoSize = true;
            this.checkBox_openLight.Location = new System.Drawing.Point(98, 167);
            this.checkBox_openLight.Name = "checkBox_openLight";
            this.checkBox_openLight.Size = new System.Drawing.Size(60, 16);
            this.checkBox_openLight.TabIndex = 35;
            this.checkBox_openLight.Text = "开激光";
            this.checkBox_openLight.UseVisualStyleBackColor = true;
            this.checkBox_openLight.CheckedChanged += new System.EventHandler(this.checkBox_openLight_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.radioButton_激光图);
            this.panel1.Controls.Add(this.radioButton_平面图);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(14, 135);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(210, 26);
            this.panel1.TabIndex = 34;
            // 
            // radioButton_激光图
            // 
            this.radioButton_激光图.AutoSize = true;
            this.radioButton_激光图.Location = new System.Drawing.Point(139, 5);
            this.radioButton_激光图.Name = "radioButton_激光图";
            this.radioButton_激光图.Size = new System.Drawing.Size(59, 16);
            this.radioButton_激光图.TabIndex = 1;
            this.radioButton_激光图.Text = "激光图";
            this.radioButton_激光图.UseVisualStyleBackColor = true;
            // 
            // radioButton_平面图
            // 
            this.radioButton_平面图.AutoSize = true;
            this.radioButton_平面图.Checked = true;
            this.radioButton_平面图.Location = new System.Drawing.Point(74, 5);
            this.radioButton_平面图.Name = "radioButton_平面图";
            this.radioButton_平面图.Size = new System.Drawing.Size(59, 16);
            this.radioButton_平面图.TabIndex = 1;
            this.radioButton_平面图.TabStop = true;
            this.radioButton_平面图.Text = "平面图";
            this.radioButton_平面图.UseVisualStyleBackColor = true;
            this.radioButton_平面图.CheckedChanged += new System.EventHandler(this.radioButton_平面图_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "显示切换：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(159, 83);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 12);
            this.label4.TabIndex = 31;
            this.label4.Text = "提取阈值:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 31;
            this.label2.Text = "激光曝光:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(12, 53);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(35, 12);
            this.label16.TabIndex = 31;
            this.label16.Text = "曝光:";
            // 
            // button保存全部图像
            // 
            this.button保存全部图像.Location = new System.Drawing.Point(255, 252);
            this.button保存全部图像.Name = "button保存全部图像";
            this.button保存全部图像.Size = new System.Drawing.Size(75, 23);
            this.button保存全部图像.TabIndex = 33;
            this.button保存全部图像.Text = "保存全部图像";
            this.button保存全部图像.UseVisualStyleBackColor = true;
            this.button保存全部图像.Click += new System.EventHandler(this.button保存全部图像_Click);
            // 
            // button保存图像
            // 
            this.button保存图像.Location = new System.Drawing.Point(174, 281);
            this.button保存图像.Name = "button保存图像";
            this.button保存图像.Size = new System.Drawing.Size(75, 23);
            this.button保存图像.TabIndex = 33;
            this.button保存图像.Text = "保存图像";
            this.button保存图像.UseVisualStyleBackColor = true;
            this.button保存图像.Click += new System.EventHandler(this.button保存图像_Click);
            // 
            // numericUpDown_提取阈值
            // 
            this.numericUpDown_提取阈值.Increment = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDown_提取阈值.Location = new System.Drawing.Point(224, 79);
            this.numericUpDown_提取阈值.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_提取阈值.Name = "numericUpDown_提取阈值";
            this.numericUpDown_提取阈值.Size = new System.Drawing.Size(73, 21);
            this.numericUpDown_提取阈值.TabIndex = 10;
            this.numericUpDown_提取阈值.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            // 
            // numericUpDown_lightTime
            // 
            this.numericUpDown_lightTime.Increment = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDown_lightTime.Location = new System.Drawing.Point(77, 79);
            this.numericUpDown_lightTime.Maximum = new decimal(new int[] {
            1600000,
            0,
            0,
            0});
            this.numericUpDown_lightTime.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown_lightTime.Name = "numericUpDown_lightTime";
            this.numericUpDown_lightTime.Size = new System.Drawing.Size(73, 21);
            this.numericUpDown_lightTime.TabIndex = 10;
            this.numericUpDown_lightTime.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // button保存内参
            // 
            this.button保存内参.Location = new System.Drawing.Point(255, 128);
            this.button保存内参.Name = "button保存内参";
            this.button保存内参.Size = new System.Drawing.Size(75, 23);
            this.button保存内参.TabIndex = 33;
            this.button保存内参.Text = "保存内参";
            this.button保存内参.UseVisualStyleBackColor = true;
            this.button保存内参.Click += new System.EventHandler(this.button保存内参_Click);
            // 
            // button保存外参
            // 
            this.button保存外参.Location = new System.Drawing.Point(256, 100);
            this.button保存外参.Name = "button保存外参";
            this.button保存外参.Size = new System.Drawing.Size(75, 23);
            this.button保存外参.TabIndex = 33;
            this.button保存外参.Text = "保存外参";
            this.button保存外参.UseVisualStyleBackColor = true;
            this.button保存外参.Click += new System.EventHandler(this.button保存外参_Click);
            //
            // 加载光平面外参按钮
            //
            this.button加载外参.Location = new System.Drawing.Point(175, 100);
            this.button加载外参.Name = "button加载外参";
            this.button加载外参.Size = new System.Drawing.Size(75, 23);
            this.button加载外参.TabIndex = 32;
            this.button加载外参.Text = "加载外参";
            this.button加载外参.UseVisualStyleBackColor = true;
            this.button加载外参.Click += new System.EventHandler(this.button加载外参_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.checkBox_mapImage);
            this.groupBox3.Controls.Add(this.checkBox手动输入);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.button保存内参);
            this.groupBox3.Controls.Add(this.button加载内参);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.textBox图像高);
            this.groupBox3.Controls.Add(this.textBox图像宽);
            this.groupBox3.Controls.Add(this.textBox中心y);
            this.groupBox3.Controls.Add(this.textBox中心x);
            this.groupBox3.Controls.Add(this.textBoxKappa);
            this.groupBox3.Controls.Add(this.textBox焦距);
            this.groupBox3.Controls.Add(this.textBox像元高);
            this.groupBox3.Controls.Add(this.textBox像元宽);
            this.groupBox3.Controls.Add(this.label30);
            this.groupBox3.Controls.Add(this.label32);
            this.groupBox3.Controls.Add(this.label31);
            this.groupBox3.Controls.Add(this.label29);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Location = new System.Drawing.Point(652, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(343, 162);
            this.groupBox3.TabIndex = 36;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "内参";
            // 
            // checkBox_mapImage
            // 
            this.checkBox_mapImage.AutoSize = true;
            this.checkBox_mapImage.Enabled = false;
            this.checkBox_mapImage.Location = new System.Drawing.Point(86, 132);
            this.checkBox_mapImage.Name = "checkBox_mapImage";
            this.checkBox_mapImage.Size = new System.Drawing.Size(84, 16);
            this.checkBox_mapImage.TabIndex = 34;
            this.checkBox_mapImage.Text = "去畸变矫正";
            this.checkBox_mapImage.UseVisualStyleBackColor = true;
            this.checkBox_mapImage.CheckedChanged += new System.EventHandler(this.checkBox_mapImage_CheckedChanged);
            // 
            // checkBox手动输入
            // 
            this.checkBox手动输入.AutoSize = true;
            this.checkBox手动输入.Location = new System.Drawing.Point(10, 132);
            this.checkBox手动输入.Name = "checkBox手动输入";
            this.checkBox手动输入.Size = new System.Drawing.Size(72, 16);
            this.checkBox手动输入.TabIndex = 34;
            this.checkBox手动输入.Text = "手动输入";
            this.checkBox手动输入.UseVisualStyleBackColor = true;
            this.checkBox手动输入.Visible = false;
            this.checkBox手动输入.CheckedChanged += new System.EventHandler(this.checkBox手动输入_CheckedChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(177, 51);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 12);
            this.label10.TabIndex = 31;
            this.label10.Text = "Kappa:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(177, 105);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(47, 12);
            this.label14.TabIndex = 31;
            this.label14.Text = "图像高:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(12, 105);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(47, 12);
            this.label13.TabIndex = 31;
            this.label13.Text = "图像宽:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(177, 78);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(41, 12);
            this.label12.TabIndex = 31;
            this.label12.Text = "中心y:";
            // 
            // button加载内参
            // 
            this.button加载内参.Location = new System.Drawing.Point(174, 128);
            this.button加载内参.Name = "button加载内参";
            this.button加载内参.Size = new System.Drawing.Size(75, 23);
            this.button加载内参.TabIndex = 33;
            this.button加载内参.Text = "加载内参";
            this.button加载内参.UseVisualStyleBackColor = true;
            this.button加载内参.Click += new System.EventHandler(this.button加载内参_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 78);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 12);
            this.label11.TabIndex = 31;
            this.label11.Text = "中心x:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 51);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(35, 12);
            this.label9.TabIndex = 31;
            this.label9.Text = "焦距:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(177, 24);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 12);
            this.label8.TabIndex = 31;
            this.label8.Text = "像元高:";
            // 
            // textBox图像高
            // 
            this.textBox图像高.Enabled = false;
            this.textBox图像高.Location = new System.Drawing.Point(224, 101);
            this.textBox图像高.Name = "textBox图像高";
            this.textBox图像高.Size = new System.Drawing.Size(86, 21);
            this.textBox图像高.TabIndex = 32;
            // 
            // textBox图像宽
            // 
            this.textBox图像宽.Enabled = false;
            this.textBox图像宽.Location = new System.Drawing.Point(59, 101);
            this.textBox图像宽.Name = "textBox图像宽";
            this.textBox图像宽.Size = new System.Drawing.Size(86, 21);
            this.textBox图像宽.TabIndex = 32;
            // 
            // textBox中心y
            // 
            this.textBox中心y.Enabled = false;
            this.textBox中心y.Location = new System.Drawing.Point(224, 74);
            this.textBox中心y.Name = "textBox中心y";
            this.textBox中心y.Size = new System.Drawing.Size(86, 21);
            this.textBox中心y.TabIndex = 32;
            // 
            // textBox中心x
            // 
            this.textBox中心x.Enabled = false;
            this.textBox中心x.Location = new System.Drawing.Point(59, 74);
            this.textBox中心x.Name = "textBox中心x";
            this.textBox中心x.Size = new System.Drawing.Size(86, 21);
            this.textBox中心x.TabIndex = 32;
            // 
            // textBoxKappa
            // 
            this.textBoxKappa.Enabled = false;
            this.textBoxKappa.Location = new System.Drawing.Point(224, 47);
            this.textBoxKappa.Name = "textBoxKappa";
            this.textBoxKappa.Size = new System.Drawing.Size(86, 21);
            this.textBoxKappa.TabIndex = 32;
            // 
            // textBox焦距
            // 
            this.textBox焦距.Enabled = false;
            this.textBox焦距.Location = new System.Drawing.Point(59, 47);
            this.textBox焦距.Name = "textBox焦距";
            this.textBox焦距.Size = new System.Drawing.Size(86, 21);
            this.textBox焦距.TabIndex = 32;
            // 
            // textBox像元高
            // 
            this.textBox像元高.Enabled = false;
            this.textBox像元高.Location = new System.Drawing.Point(224, 20);
            this.textBox像元高.Name = "textBox像元高";
            this.textBox像元高.Size = new System.Drawing.Size(86, 21);
            this.textBox像元高.TabIndex = 32;
            // 
            // textBox像元宽
            // 
            this.textBox像元宽.Enabled = false;
            this.textBox像元宽.Location = new System.Drawing.Point(59, 20);
            this.textBox像元宽.Name = "textBox像元宽";
            this.textBox像元宽.Size = new System.Drawing.Size(86, 21);
            this.textBox像元宽.TabIndex = 32;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(148, 51);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(17, 12);
            this.label30.TabIndex = 31;
            this.label30.Text = "mm";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(309, 50);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(29, 12);
            this.label32.TabIndex = 31;
            this.label32.Text = "1/m²";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(309, 24);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(23, 12);
            this.label31.TabIndex = 31;
            this.label31.Text = "μm";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(144, 24);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(23, 12);
            this.label29.TabIndex = 31;
            this.label29.Text = "μm";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 12);
            this.label7.TabIndex = 31;
            this.label7.Text = "像元宽:";
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.BackColor = System.Drawing.Color.Transparent;
            this.groupBox4.Controls.Add(this.label22);
            this.groupBox4.Controls.Add(this.label25);
            this.groupBox4.Controls.Add(this.label24);
            this.groupBox4.Controls.Add(this.label28);
            this.groupBox4.Controls.Add(this.label27);
            this.groupBox4.Controls.Add(this.label26);
            this.groupBox4.Controls.Add(this.label23);
            this.groupBox4.Controls.Add(this.button保存外参);
            this.groupBox4.Controls.Add(this.button加载外参);
            this.groupBox4.Controls.Add(this.label17);
            this.groupBox4.Controls.Add(this.textBoxX);
            this.groupBox4.Controls.Add(this.label21);
            this.groupBox4.Controls.Add(this.textBoxRX);
            this.groupBox4.Controls.Add(this.textBoxY);
            this.groupBox4.Controls.Add(this.textBoxRY);
            this.groupBox4.Controls.Add(this.label20);
            this.groupBox4.Controls.Add(this.textBoxZ);
            this.groupBox4.Controls.Add(this.label19);
            this.groupBox4.Controls.Add(this.textBoxRZ);
            this.groupBox4.Controls.Add(this.label18);
            this.groupBox4.Location = new System.Drawing.Point(652, 500);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(343, 133);
            this.groupBox4.TabIndex = 37;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "光平面在相机上坐标";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(177, 50);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(23, 12);
            this.label22.TabIndex = 31;
            this.label22.Text = "RY:";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(141, 77);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(17, 12);
            this.label25.TabIndex = 31;
            this.label25.Text = "mm";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(141, 49);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(17, 12);
            this.label24.TabIndex = 31;
            this.label24.Text = "mm";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(312, 77);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(17, 12);
            this.label28.TabIndex = 31;
            this.label28.Text = "°";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(312, 50);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(17, 12);
            this.label27.TabIndex = 31;
            this.label27.Text = "°";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(312, 23);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(17, 12);
            this.label26.TabIndex = 31;
            this.label26.Text = "°";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(140, 23);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(17, 12);
            this.label23.TabIndex = 31;
            this.label23.Text = "mm";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(12, 23);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(17, 12);
            this.label17.TabIndex = 31;
            this.label17.Text = "X:";
            // 
            // textBoxX
            // 
            this.textBoxX.Location = new System.Drawing.Point(35, 19);
            this.textBoxX.Name = "textBoxX";
            this.textBoxX.ReadOnly = true;
            this.textBoxX.Size = new System.Drawing.Size(100, 21);
            this.textBoxX.TabIndex = 32;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(177, 77);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(23, 12);
            this.label21.TabIndex = 31;
            this.label21.Text = "RZ:";
            // 
            // textBoxRX
            // 
            this.textBoxRX.Location = new System.Drawing.Point(206, 20);
            this.textBoxRX.Name = "textBoxRX";
            this.textBoxRX.ReadOnly = true;
            this.textBoxRX.Size = new System.Drawing.Size(100, 21);
            this.textBoxRX.TabIndex = 32;
            // 
            // textBoxY
            // 
            this.textBoxY.Location = new System.Drawing.Point(35, 46);
            this.textBoxY.Name = "textBoxY";
            this.textBoxY.ReadOnly = true;
            this.textBoxY.Size = new System.Drawing.Size(100, 21);
            this.textBoxY.TabIndex = 32;
            // 
            // textBoxRY
            // 
            this.textBoxRY.Location = new System.Drawing.Point(206, 47);
            this.textBoxRY.Name = "textBoxRY";
            this.textBoxRY.ReadOnly = true;
            this.textBoxRY.Size = new System.Drawing.Size(100, 21);
            this.textBoxRY.TabIndex = 32;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(12, 77);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(17, 12);
            this.label20.TabIndex = 31;
            this.label20.Text = "Z:";
            // 
            // textBoxZ
            // 
            this.textBoxZ.Location = new System.Drawing.Point(35, 73);
            this.textBoxZ.Name = "textBoxZ";
            this.textBoxZ.ReadOnly = true;
            this.textBoxZ.Size = new System.Drawing.Size(100, 21);
            this.textBoxZ.TabIndex = 32;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(12, 50);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(17, 12);
            this.label19.TabIndex = 31;
            this.label19.Text = "Y:";
            // 
            // textBoxRZ
            // 
            this.textBoxRZ.Location = new System.Drawing.Point(206, 74);
            this.textBoxRZ.Name = "textBoxRZ";
            this.textBoxRZ.ReadOnly = true;
            this.textBoxRZ.Size = new System.Drawing.Size(100, 21);
            this.textBoxRZ.TabIndex = 32;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(177, 23);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(23, 12);
            this.label18.TabIndex = 31;
            this.label18.Text = "RX:";
            // 
            // dataGridViewLog
            // 
            this.dataGridViewLog.AllowUserToAddRows = false;
            this.dataGridViewLog.AllowUserToDeleteRows = false;
            this.dataGridViewLog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewLog.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewLog.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridViewLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridViewLog.Location = new System.Drawing.Point(12, 550);
            this.dataGridViewLog.Name = "dataGridViewLog";
            this.dataGridViewLog.ReadOnly = true;
            this.dataGridViewLog.RowHeadersVisible = false;
            this.dataGridViewLog.RowHeadersWidth = 51;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewLog.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewLog.RowTemplate.Height = 23;
            this.dataGridViewLog.Size = new System.Drawing.Size(626, 133);
            this.dataGridViewLog.TabIndex = 38;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "时间";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 150;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "消息";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 455;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.buttonTestCheck);
            this.panel2.Controls.Add(this.buttonLightPlaneAcceptance);
            this.panel2.Controls.Add(this.buttonShowCheckImage);
            this.panel2.Controls.Add(this.buttonLoadCheckImage);
            this.panel2.Location = new System.Drawing.Point(652, 638);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(343, 43);
            this.panel2.TabIndex = 41;
            this.panel2.Visible = false;
            // 
            // buttonTestCheck
            // 
            this.buttonTestCheck.Location = new System.Drawing.Point(169, 10);
            this.buttonTestCheck.Name = "buttonTestCheck";
            this.buttonTestCheck.Size = new System.Drawing.Size(75, 23);
            this.buttonTestCheck.TabIndex = 39;
            this.buttonTestCheck.Text = "验证外参";
            this.buttonTestCheck.UseVisualStyleBackColor = true;
            this.buttonTestCheck.Click += new System.EventHandler(this.buttonTestCheck_Click);
            // 
            // 光平面独立验收按钮
            //
            this.buttonLightPlaneAcceptance.Location = new System.Drawing.Point(250, 10);
            this.buttonLightPlaneAcceptance.Name = "buttonLightPlaneAcceptance";
            this.buttonLightPlaneAcceptance.Size = new System.Drawing.Size(91, 23);
            this.buttonLightPlaneAcceptance.TabIndex = 42;
            this.buttonLightPlaneAcceptance.Text = "光平面独立验收";
            this.buttonLightPlaneAcceptance.UseVisualStyleBackColor = true;
            this.buttonLightPlaneAcceptance.Click += new System.EventHandler(this.buttonLightPlaneAcceptance_Click);
            //
            // buttonShowCheckImage
            // 
            this.buttonShowCheckImage.Location = new System.Drawing.Point(88, 10);
            this.buttonShowCheckImage.Name = "buttonShowCheckImage";
            this.buttonShowCheckImage.Size = new System.Drawing.Size(75, 23);
            this.buttonShowCheckImage.TabIndex = 39;
            this.buttonShowCheckImage.Text = "显示验证图片";
            this.buttonShowCheckImage.UseVisualStyleBackColor = true;
            this.buttonShowCheckImage.Click += new System.EventHandler(this.buttonShowCheckImage_Click);
            // 
            // buttonLoadCheckImage
            // 
            this.buttonLoadCheckImage.Location = new System.Drawing.Point(7, 10);
            this.buttonLoadCheckImage.Name = "buttonLoadCheckImage";
            this.buttonLoadCheckImage.Size = new System.Drawing.Size(75, 23);
            this.buttonLoadCheckImage.TabIndex = 39;
            this.buttonLoadCheckImage.Text = "加载验证图片";
            this.buttonLoadCheckImage.UseVisualStyleBackColor = true;
            this.buttonLoadCheckImage.Click += new System.EventHandler(this.buttonLoadCheckImage_Click);
            // 
            // checkBox_openFrontLight
            // 
            this.checkBox_openFrontLight.AutoSize = true;
            this.checkBox_openFrontLight.Location = new System.Drawing.Point(19, 167);
            this.checkBox_openFrontLight.Name = "checkBox_openFrontLight";
            this.checkBox_openFrontLight.Size = new System.Drawing.Size(72, 16);
            this.checkBox_openFrontLight.TabIndex = 39;
            this.checkBox_openFrontLight.Text = "开环形光";
            this.checkBox_openFrontLight.UseVisualStyleBackColor = true;
            this.checkBox_openFrontLight.CheckedChanged += new System.EventHandler(this.checkBox_openFrontLight_CheckedChanged);
            // 
            // FormBaslerCam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1007, 695);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dataGridViewLog);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panelWindow);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormBaslerCam";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "光平面标定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.mainForm_FormClosing);
            this.Load += new System.EventHandler(this.mainForm_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormBaslerCam_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_time)).EndInit();
            this.panelWindow.ResumeLayout(false);
            this.viewTabs.ResumeLayout(false);
            this.imageTab.ResumeLayout(false);
            this.acceptanceTab.ResumeLayout(false);
            this.lightPlanePreviewTab.ResumeLayout(false);
            this.lightPlanePreviewHost.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_提取阈值)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_lightTime)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLog)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_FindCam;
        private System.Windows.Forms.Button btn_OpenCam;
        private System.Windows.Forms.ComboBox comboBox_CamID;
        private System.Windows.Forms.Button btn_OneShot;
        private System.Windows.Forms.Button btn_KeepShot;
        private System.Windows.Forms.Button btn_CloseCam;
        private System.Windows.Forms.Button btn_SetCamExposure;
        private System.Windows.Forms.NumericUpDown numericUpDown_time;
        private System.Windows.Forms.Button btn_GetCamExposure;
        private System.Windows.Forms.Panel panelWindow;
        /// <summary>主窗口图像、验收和三维显示共用的页签。</summary>
        private System.Windows.Forms.TabControl viewTabs;
        /// <summary>主窗口的图像页签。</summary>
        private System.Windows.Forms.TabPage imageTab;
        /// <summary>运行时 HALCON 图像控件的设计器预留区域。</summary>
        private System.Windows.Forms.Panel imageHost;
        /// <summary>主窗口的独立验收页签。</summary>
        private System.Windows.Forms.TabPage acceptanceTab;
        /// <summary>验收配对、逐图结果和整批统计的可设计控件。</summary>
        private LightPlaneAcceptancePanel acceptancePanel;
        /// <summary>标定和验收共用的三维页签。</summary>
        private System.Windows.Forms.TabPage lightPlanePreviewTab;
        /// <summary>运行时 Helix 视图的设计器预留区域。</summary>
        private System.Windows.Forms.Panel lightPlanePreviewHost;
        /// <summary>三维页尚无场景时的提示。</summary>
        private System.Windows.Forms.Label lightPlanePreviewHint;
        private System.Windows.Forms.ListBox listBox图像列表;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox描述文件路径;
        private System.Windows.Forms.Button button浏览描述文件;
        private System.Windows.Forms.Button button移除;
        private System.Windows.Forms.Button button移除全部;
        private System.Windows.Forms.Button button加载图像;
        private System.Windows.Forms.Button button光面标定;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button保存内参;
        private System.Windows.Forms.Button button保存全部图像;
        private System.Windows.Forms.Button button保存图像;
        private System.Windows.Forms.Button button保存外参;
        /// <summary>从 HALCON 位姿文件加载主窗口光平面外参的按钮。</summary>
        private System.Windows.Forms.Button button加载外参;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox像元宽;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button加载内参;
        private System.Windows.Forms.TextBox textBox图像高;
        private System.Windows.Forms.TextBox textBox图像宽;
        private System.Windows.Forms.TextBox textBox中心y;
        private System.Windows.Forms.TextBox textBox中心x;
        private System.Windows.Forms.TextBox textBoxKappa;
        private System.Windows.Forms.TextBox textBox焦距;
        private System.Windows.Forms.TextBox textBox像元高;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox textBoxX;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox textBoxRX;
        private System.Windows.Forms.TextBox textBoxY;
        private System.Windows.Forms.TextBox textBoxRY;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox textBoxZ;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox textBoxRZ;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.DataGridView dataGridViewLog;
        private System.Windows.Forms.CheckBox checkBox手动输入;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown_lightTime;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton radioButton_激光图;
        private System.Windows.Forms.RadioButton radioButton_平面图;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDown_提取阈值;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button buttonTestCheck;
        /// <summary>切换到主窗口的光平面独立验收页。</summary>
        private System.Windows.Forms.Button buttonLightPlaneAcceptance;
        private System.Windows.Forms.Button buttonShowCheckImage;
        private System.Windows.Forms.Button buttonLoadCheckImage;
        private System.Windows.Forms.CheckBox checkBox_mapImage;
        private System.Windows.Forms.CheckBox checkBox_openLight;
        private System.Windows.Forms.CheckBox checkBox_openFrontLight;
    }
}


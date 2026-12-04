namespace BaslerCamera
{
    partial class LightPlaneAcceptancePanel
    {
        /// <summary>
        /// 构建可在 WinForms 设计器中编辑的验收页。布局和列在设计时可见，测量结果在运行时填写。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle gridStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle validPointsStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rejectedPointsStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.inputNote = new System.Windows.Forms.Label();
            this.independent = new System.Windows.Forms.CheckBox();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.import = new System.Windows.Forms.Button();
            this.useCurrent = new System.Windows.Forms.Button();
            this.remove = new System.Windows.Forms.Button();
            this.verify = new System.Windows.Forms.Button();
            this.viewPreview = new System.Windows.Forms.Button();
            this.export = new System.Windows.Forms.Button();
            this.status = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.batchZSummary = new System.Windows.Forms.Label();
            this.columnPose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnValidPoints = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnZMean = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnZRms = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnZP95 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnZMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnFailure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRejectedPoints = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBoardMean = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBoardRms = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBoardP95 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBoardMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRayMean = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRayRms = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRayP95 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRayMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnRowRange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnColumnRange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBoardDepth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnLightDepth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnBoardSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnLightSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.layout.SuspendLayout();
            this.actions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            //
            // 验收页布局
            //
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.inputNote, 0, 0);
            this.layout.Controls.Add(this.independent, 0, 1);
            this.layout.Controls.Add(this.actions, 0, 2);
            this.layout.Controls.Add(this.status, 0, 3);
            this.layout.Controls.Add(this.grid, 0, 4);
            this.layout.Controls.Add(this.batchZSummary, 0, 5);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(6);
            this.layout.RowCount = 6;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.Size = new System.Drawing.Size(618, 506);
            this.layout.TabIndex = 0;
            //
            // 验收输入提示
            //
            this.inputNote.AutoSize = true;
            this.inputNote.Name = "inputNote";
            this.inputNote.TabIndex = 0;
            this.inputNote.Text = "使用主窗口的内参、标定板描述和外参。可加入主窗口已有的板图和激光图。";
            //
            // 独立性确认
            //
            this.independent.AutoSize = true;
            this.independent.Name = "independent";
            this.independent.TabIndex = 1;
            this.independent.Text = "已确认本批配对未参与待验光平面的拟合";
            this.independent.UseVisualStyleBackColor = true;
            //
            // 验收按钮栏
            //
            this.actions.AutoSize = true;
            this.actions.Controls.Add(this.import);
            this.actions.Controls.Add(this.useCurrent);
            this.actions.Controls.Add(this.remove);
            this.actions.Controls.Add(this.verify);
            this.actions.Controls.Add(this.viewPreview);
            this.actions.Controls.Add(this.export);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.Name = "actions";
            this.actions.TabIndex = 2;
            //
            // 导入配对按钮
            //
            this.import.AutoSize = true;
            this.import.Location = new System.Drawing.Point(8, 3);
            this.import.Name = "import";
            this.import.Size = new System.Drawing.Size(75, 23);
            this.import.TabIndex = 0;
            this.import.Text = "导入配对";
            this.import.UseVisualStyleBackColor = true;
            //
            // 使用当前采集图片按钮
            //
            this.useCurrent.AutoSize = true;
            this.useCurrent.Location = new System.Drawing.Point(89, 3);
            this.useCurrent.Name = "useCurrent";
            this.useCurrent.Size = new System.Drawing.Size(113, 23);
            this.useCurrent.TabIndex = 1;
            this.useCurrent.Text = "使用当前采集图片";
            this.useCurrent.UseVisualStyleBackColor = true;
            //
            // 移除所选按钮
            //
            this.remove.AutoSize = true;
            this.remove.Location = new System.Drawing.Point(208, 3);
            this.remove.Name = "remove";
            this.remove.Size = new System.Drawing.Size(75, 23);
            this.remove.TabIndex = 2;
            this.remove.Text = "移除所选";
            this.remove.UseVisualStyleBackColor = true;
            //
            // 开始验证按钮
            //
            this.verify.AutoSize = true;
            this.verify.Location = new System.Drawing.Point(289, 3);
            this.verify.Name = "verify";
            this.verify.Size = new System.Drawing.Size(75, 23);
            this.verify.TabIndex = 3;
            this.verify.Text = "开始验证";
            this.verify.UseVisualStyleBackColor = true;
            //
            // 查看三维按钮
            //
            this.viewPreview.AutoSize = true;
            this.viewPreview.Enabled = false;
            this.viewPreview.Location = new System.Drawing.Point(370, 3);
            this.viewPreview.Name = "viewPreview";
            this.viewPreview.Size = new System.Drawing.Size(75, 23);
            this.viewPreview.TabIndex = 4;
            this.viewPreview.Text = "查看三维";
            this.viewPreview.UseVisualStyleBackColor = true;
            //
            // 导出 CSV按钮
            //
            this.export.AutoSize = true;
            this.export.Enabled = false;
            this.export.Location = new System.Drawing.Point(451, 3);
            this.export.Name = "export";
            this.export.Size = new System.Drawing.Size(75, 23);
            this.export.TabIndex = 5;
            this.export.Text = "导出 CSV";
            this.export.UseVisualStyleBackColor = true;
            //
            // 验收进度
            //
            this.status.AutoSize = true;
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.Name = "status";
            this.status.TabIndex = 3;
            this.status.Text = "相机 Z 偏差 = 光面交点 Z − 板面交点 Z。";
            //
            // 逐姿态结果表
            //
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.ColumnHeadersHeight = 38;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.columnPose,
                this.columnStatus,
                this.columnValidPoints,
                this.columnZMean,
                this.columnZRms,
                this.columnZP95,
                this.columnZMax,
                this.columnFailure,
                this.columnRejectedPoints,
                this.columnBoardMean,
                this.columnBoardRms,
                this.columnBoardP95,
                this.columnBoardMax,
                this.columnRayMean,
                this.columnRayRms,
                this.columnRayP95,
                this.columnRayMax,
                this.columnRowRange,
                this.columnColumnRange,
                this.columnBoardDepth,
                this.columnLightDepth,
                this.columnBoardSource,
                this.columnLightSource
            });
            gridStyle.Format = "F4";
            this.grid.DefaultCellStyle = gridStyle;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.TabIndex = 4;
            //
            // 姿态列
            //
            this.columnPose.Frozen = true;
            this.columnPose.HeaderText = "姿态";
            this.columnPose.Name = "columnPose";
            this.columnPose.ReadOnly = true;
            this.columnPose.Width = 72;
            //
            // 状态列
            //
            this.columnStatus.Frozen = true;
            this.columnStatus.HeaderText = "状态";
            this.columnStatus.Name = "columnStatus";
            this.columnStatus.ReadOnly = true;
            this.columnStatus.Width = 58;
            //
            // 有效点列
            //
            validPointsStyle.Format = "0";
            this.columnValidPoints.DefaultCellStyle = validPointsStyle;
            this.columnValidPoints.HeaderText = "有效点";
            this.columnValidPoints.Name = "columnValidPoints";
            this.columnValidPoints.ReadOnly = true;
            this.columnValidPoints.Width = 60;
            //
            // Z 均值 mm列
            //
            this.columnZMean.HeaderText = "Z 均值 mm";
            this.columnZMean.Name = "columnZMean";
            this.columnZMean.ReadOnly = true;
            this.columnZMean.Width = 95;
            //
            // Z RMS mm列
            //
            this.columnZRms.HeaderText = "Z RMS mm";
            this.columnZRms.Name = "columnZRms";
            this.columnZRms.ReadOnly = true;
            this.columnZRms.Width = 95;
            //
            // Z 绝对 P95 mm列
            //
            this.columnZP95.HeaderText = "Z 绝对 P95 mm";
            this.columnZP95.Name = "columnZP95";
            this.columnZP95.ReadOnly = true;
            this.columnZP95.Width = 95;
            //
            // Z 最大绝对值 mm列
            //
            this.columnZMax.HeaderText = "Z 最大绝对值 mm";
            this.columnZMax.Name = "columnZMax";
            this.columnZMax.ReadOnly = true;
            this.columnZMax.Width = 95;
            //
            // 失败原因列
            //
            this.columnFailure.HeaderText = "失败原因";
            this.columnFailure.Name = "columnFailure";
            this.columnFailure.ReadOnly = true;
            this.columnFailure.Width = 175;
            //
            // 剔除点列
            //
            rejectedPointsStyle.Format = "0";
            this.columnRejectedPoints.DefaultCellStyle = rejectedPointsStyle;
            this.columnRejectedPoints.HeaderText = "剔除点";
            this.columnRejectedPoints.Name = "columnRejectedPoints";
            this.columnRejectedPoints.ReadOnly = true;
            this.columnRejectedPoints.Width = 60;
            //
            // 板面均值 mm列
            //
            this.columnBoardMean.HeaderText = "板面均值 mm";
            this.columnBoardMean.Name = "columnBoardMean";
            this.columnBoardMean.ReadOnly = true;
            this.columnBoardMean.Width = 95;
            //
            // 板面 RMS mm列
            //
            this.columnBoardRms.HeaderText = "板面 RMS mm";
            this.columnBoardRms.Name = "columnBoardRms";
            this.columnBoardRms.ReadOnly = true;
            this.columnBoardRms.Width = 95;
            //
            // 板面绝对 P95 mm列
            //
            this.columnBoardP95.HeaderText = "板面绝对 P95 mm";
            this.columnBoardP95.Name = "columnBoardP95";
            this.columnBoardP95.ReadOnly = true;
            this.columnBoardP95.Width = 95;
            //
            // 板面最大绝对值 mm列
            //
            this.columnBoardMax.HeaderText = "板面最大绝对值 mm";
            this.columnBoardMax.Name = "columnBoardMax";
            this.columnBoardMax.ReadOnly = true;
            this.columnBoardMax.Width = 95;
            //
            // 射线均值 mm列
            //
            this.columnRayMean.HeaderText = "射线均值 mm";
            this.columnRayMean.Name = "columnRayMean";
            this.columnRayMean.ReadOnly = true;
            this.columnRayMean.Width = 95;
            //
            // 射线 RMS mm列
            //
            this.columnRayRms.HeaderText = "射线 RMS mm";
            this.columnRayRms.Name = "columnRayRms";
            this.columnRayRms.ReadOnly = true;
            this.columnRayRms.Width = 95;
            //
            // 射线绝对 P95 mm列
            //
            this.columnRayP95.HeaderText = "射线绝对 P95 mm";
            this.columnRayP95.Name = "columnRayP95";
            this.columnRayP95.ReadOnly = true;
            this.columnRayP95.Width = 95;
            //
            // 射线最大绝对值 mm列
            //
            this.columnRayMax.HeaderText = "射线最大绝对值 mm";
            this.columnRayMax.Name = "columnRayMax";
            this.columnRayMax.ReadOnly = true;
            this.columnRayMax.Width = 95;
            //
            // 行范围 px列
            //
            this.columnRowRange.HeaderText = "行范围 px";
            this.columnRowRange.Name = "columnRowRange";
            this.columnRowRange.ReadOnly = true;
            this.columnRowRange.Width = 95;
            //
            // 列范围 px列
            //
            this.columnColumnRange.HeaderText = "列范围 px";
            this.columnColumnRange.Name = "columnColumnRange";
            this.columnColumnRange.ReadOnly = true;
            this.columnColumnRange.Width = 95;
            //
            // 板面相机 Z mm列
            //
            this.columnBoardDepth.HeaderText = "板面相机 Z mm";
            this.columnBoardDepth.Name = "columnBoardDepth";
            this.columnBoardDepth.ReadOnly = true;
            this.columnBoardDepth.Width = 95;
            //
            // 光面相机 Z mm列
            //
            this.columnLightDepth.HeaderText = "光面相机 Z mm";
            this.columnLightDepth.Name = "columnLightDepth";
            this.columnLightDepth.ReadOnly = true;
            this.columnLightDepth.Width = 95;
            //
            // 板图列
            //
            this.columnBoardSource.HeaderText = "板图";
            this.columnBoardSource.Name = "columnBoardSource";
            this.columnBoardSource.ReadOnly = true;
            this.columnBoardSource.Width = 175;
            //
            // 激光图列
            //
            this.columnLightSource.HeaderText = "激光图";
            this.columnLightSource.Name = "columnLightSource";
            this.columnLightSource.ReadOnly = true;
            this.columnLightSource.Width = 175;
            //
            // 整批相机 Z 汇总
            //
            this.batchZSummary.AutoSize = true;
            this.batchZSummary.BackColor = System.Drawing.Color.FromArgb(232, 240, 249);
            this.batchZSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.batchZSummary.Name = "batchZSummary";
            this.batchZSummary.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.batchZSummary.TabIndex = 5;
            this.batchZSummary.Text = "整批 Z 汇总";
            //
            // 光平面独立验收控件
            //
            this.Controls.Add(this.layout);
            this.Name = "LightPlaneAcceptancePanel";
            this.Size = new System.Drawing.Size(618, 506);
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.actions.ResumeLayout(false);
            this.actions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        /// <summary>验收页的整体布局。</summary>
        private System.Windows.Forms.TableLayoutPanel layout;
        /// <summary>主窗口参数及验收图像来源的说明。</summary>
        private System.Windows.Forms.Label inputNote;
        /// <summary>操作者对当前图像未参与拟合的确认。</summary>
        private System.Windows.Forms.CheckBox independent;
        /// <summary>验收按钮栏。</summary>
        private System.Windows.Forms.FlowLayoutPanel actions;
        /// <summary>导入磁盘图像配对的按钮。</summary>
        private System.Windows.Forms.Button import;
        /// <summary>将主窗口图像配对加入验收的按钮。</summary>
        private System.Windows.Forms.Button useCurrent;
        /// <summary>移除所选验收配对的按钮。</summary>
        private System.Windows.Forms.Button remove;
        /// <summary>开始验证当前批次的按钮。</summary>
        private System.Windows.Forms.Button verify;
        /// <summary>当前结果可查看时打开三维页的按钮。</summary>
        private System.Windows.Forms.Button viewPreview;
        /// <summary>导出当前验收结果的按钮。</summary>
        private System.Windows.Forms.Button export;
        /// <summary>验收进度、状态与失败数量提示。</summary>
        private System.Windows.Forms.Label status;
        /// <summary>逐姿态结果表。</summary>
        private System.Windows.Forms.DataGridView grid;
        /// <summary>整批相机 Z 误差汇总行。</summary>
        private System.Windows.Forms.Label batchZSummary;
        /// <summary>姿态列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPose;
        /// <summary>状态列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnStatus;
        /// <summary>有效点列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnValidPoints;
        /// <summary>Z 均值 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnZMean;
        /// <summary>Z RMS mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnZRms;
        /// <summary>Z 绝对 P95 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnZP95;
        /// <summary>Z 最大绝对值 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnZMax;
        /// <summary>失败原因列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnFailure;
        /// <summary>剔除点列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRejectedPoints;
        /// <summary>板面均值 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBoardMean;
        /// <summary>板面 RMS mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBoardRms;
        /// <summary>板面绝对 P95 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBoardP95;
        /// <summary>板面最大绝对值 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBoardMax;
        /// <summary>射线均值 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRayMean;
        /// <summary>射线 RMS mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRayRms;
        /// <summary>射线绝对 P95 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRayP95;
        /// <summary>射线最大绝对值 mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRayMax;
        /// <summary>行范围 px列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRowRange;
        /// <summary>列范围 px列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnColumnRange;
        /// <summary>板面相机 Z mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBoardDepth;
        /// <summary>光面相机 Z mm列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnLightDepth;
        /// <summary>板图列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnBoardSource;
        /// <summary>激光图列。</summary>
        private System.Windows.Forms.DataGridViewTextBoxColumn columnLightSource;
    }
}

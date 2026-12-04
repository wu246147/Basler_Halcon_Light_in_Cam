using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;

namespace BaslerCamera
{
    /// <summary>
    /// 主窗口的独立验收页，维护独立的图像配对、误差表及报告，并向共用三维页提供验收场景。
    /// 参数在开始验证时从主窗口获取。图像加入与控件更新在 UI 线程执行，测量由主窗口交给后台任务。
    /// </summary>
    public partial class LightPlaneAcceptancePanel : UserControl
    {
        /// <summary>从主窗口已有的图像中取得尚未加入验收列表的内存配对。</summary>
        private Func<IReadOnlyList<LightPlaneAcceptancePair>, IReadOnlyList<LightPlaneAcceptancePair>> snapshotCurrentPairs;
        /// <summary>用主窗口参数快照和当前配对启动后台验证。</summary>
        private Func<bool, IReadOnlyList<LightPlaneAcceptancePair>, Task<LightPlaneAcceptance>> measure;
        /// <summary>将验收场景交由主窗口接管。传空时清除旧验收场景。</summary>
        private Action<LightPlanePreviewControl> publishPreview;
        /// <summary>主窗口图像和导入文件共同组成的验收组，由本页持有，仅在 UI 线程修改。</summary>
        private readonly List<LightPlaneAcceptancePair> pairs = new List<LightPlaneAcceptancePair>();
        /// <summary>按验收模型的字段顺序映射设计器列，显示顺序可以单独调整。</summary>
        private DataGridViewColumn[] summaryColumns;
        /// <summary>与当前界面设置对应的测量快照，待测或输入改变后为空。</summary>
        private LightPlaneAcceptance report;
        /// <summary>主窗口或本页输入变化时递增，后台计算结束后用来识别失效的结果。</summary>
        private int inputVersion;

        /// <summary>创建验收页的固定布局，使设计器和实际程序显示相同的按钮与列。</summary>
        public LightPlaneAcceptancePanel()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 在主窗口实际加载时接入配对、测量和三维预览。根据模型的字段顺序绑定列，
        /// 设计器改变列宽、标题或显示位置时，结果仍会写入对应的列。
        /// </summary>
        /// <param name="snapshotCurrentPairs">UI 线程回调，接收已有的验收组并返回新加入的配对，由本页接管。</param>
        /// <param name="measure">接收独立性确认和配对快照、返回后台测量任务的回调。</param>
        /// <param name="publishPreview">接管三维控件或清除旧验收场景的 UI 线程回调。</param>
        /// <param name="selectPreviewTab">将主窗口切换到三维页的 UI 线程回调。</param>
        /// <remarks>主窗口须在 UI 线程调用一次，设计器无需接入回调。</remarks>
        internal void ConfigureRuntime(Func<IReadOnlyList<LightPlaneAcceptancePair>, IReadOnlyList<LightPlaneAcceptancePair>> snapshotCurrentPairs,
            Func<bool, IReadOnlyList<LightPlaneAcceptancePair>, Task<LightPlaneAcceptance>> measure,
            Action<LightPlanePreviewControl> publishPreview, Action selectPreviewTab)
        {
            this.snapshotCurrentPairs = snapshotCurrentPairs;
            this.measure = measure;
            this.publishPreview = publishPreview;
            summaryColumns = new DataGridViewColumn[]
            {
                columnPose, columnStatus, columnFailure, columnValidPoints, columnRejectedPoints,
                columnZMean, columnZRms, columnZP95, columnZMax,
                columnBoardMean, columnBoardRms, columnBoardP95, columnBoardMax,
                columnRayMean, columnRayRms, columnRayP95, columnRayMax,
                columnRowRange, columnColumnRange, columnBoardDepth, columnLightDepth,
                columnBoardSource, columnLightSource
            };

            import.Click += ImportPairs;
            useCurrent.Click += UseCurrentPairs;
            remove.Click += RemoveSelected;
            verify.Click += Measure;
            viewPreview.Click += (sender, e) => selectPreviewTab();
            export.Click += Export;
            independent.CheckedChanged += InvalidateReport;
            InvalidateReport(null, EventArgs.Empty);
        }

        /// <summary>
        /// 界面参数变化后撤销数据独立性确认，清除待导出的结果和已显示的三维场景。
        /// 后台验证仍可结束，但旧参数的结果不会再显示。
        /// </summary>
        internal void ResetParameters()
        {
            independent.Checked = false;
            InvalidateReport(null, EventArgs.Empty);
        }

        /// <summary>
        /// 批量导入同目录、同扩展名的 _0 板图和 _1 激光图配对，按板图完整路径去重。
        /// 缺图的组保留在列表中，运行时列出失败原因。
        /// </summary>
        /// <param name="sender">导入按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        private void ImportPairs(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = "选择 _0 板图，同目录的 _1 图作为激光图",
                Multiselect = true,
                Filter = "板图 (*_0.*)|*_0.*"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                foreach (string path in dialog.FileNames)
                {
                    try
                    {
                        var pair = new LightPlaneAcceptancePair(path);
                        if (!pairs.Any(existing => string.Equals(existing.BoardPath, pair.BoardPath, StringComparison.OrdinalIgnoreCase)))
                        {
                            pairs.Add(pair);
                        }
                    }
                    catch (ArgumentException ex)
                    {
                        MessageBox.Show(this, path + Environment.NewLine + ex.Message, "导入失败");
                    }
                }
                independent.Checked = false;
                InvalidateReport(null, EventArgs.Empty);
            }
        }

        /// <summary>
        /// 在 UI 线程把主窗口已有的完整配对追加到验收列表，接管图像引用，并使上一批验证结果失效。
        /// </summary>
        /// <param name="sender">使用当前采集图片按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        private void UseCurrentPairs(object sender, EventArgs e)
        {
            try
            {
                IReadOnlyList<LightPlaneAcceptancePair> additions = snapshotCurrentPairs(pairs);
                if (additions.Count == 0)
                {
                    MessageBox.Show(this, "主窗口没有新的完整配对可加入。请先单帧采集或加载成对图像。", "使用当前采集图片");
                    return;
                }

                pairs.AddRange(additions);
                independent.Checked = false;
                InvalidateReport(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "加入当前图像失败");
            }
        }

        /// <summary>移除选中的验收姿态，释放本页持有的图像引用并清除关联结果。</summary>
        /// <param name="sender">移除按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        private void RemoveSelected(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in grid.SelectedRows)
            {
                if (row.Tag is LightPlaneAcceptancePair pair && pairs.Remove(pair))
                {
                    pair.Dispose();
                }
            }
            InvalidateReport(null, EventArgs.Empty);
        }

        /// <summary>
        /// 在输入改变时清除旧快照、逐姿态及整批结果和验收三维场景，并重建待测配对清单。
        /// </summary>
        /// <param name="sender">引发刷新事件的控件，可为空。</param>
        /// <param name="e">刷新事件数据。</param>
        private void InvalidateReport(object sender, EventArgs e)
        {
            inputVersion++;
            report = null;
            export.Enabled = false;
            viewPreview.Enabled = false;
            batchZSummary.Visible = false;
            publishPreview(null);
            grid.Rows.Clear();
            foreach (LightPlaneAcceptancePair pair in pairs)
            {
                var values = new object[LightPlaneAcceptance.SummaryHeaders.Length];
                values[0] = pair.Name;
                values[1] = "待测量";
                values[values.Length - 2] = pair.BoardPath;
                values[values.Length - 1] = pair.ProfilePath;
                AddResultRow(pair, values);
            }
            status.Text = $"待测 {pairs.Count} 组。相机 Z 偏差 = 光面交点 Z − 板面交点 Z。";
        }

        /// <summary>
        /// 按验收模型的字段顺序填充对应列，并使失败原因和路径可通过工具提示查看全文。
        /// </summary>
        /// <param name="pair">行关联的图像配对，用于移除操作。</param>
        /// <param name="values">按汇总表列序填写的单元格值。</param>
        private void AddResultRow(LightPlaneAcceptancePair pair, object[] values)
        {
            DataGridViewRow row = grid.Rows[grid.Rows.Add()];
            for (int i = 0; i < summaryColumns.Length; i++)
            {
                row.Cells[summaryColumns[i].Index].Value = values[i];
            }
            row.Tag = pair;
            row.Cells[columnPose.Index].ToolTipText = pair.Name;
            DataGridViewCell failureCell = row.Cells[columnFailure.Index];
            failureCell.ToolTipText = failureCell.Value as string;
            row.Cells[columnBoardSource.Index].ToolTipText = pair.BoardPath;
            row.Cells[columnLightSource.Index].ToolTipText = pair.ProfilePath;
            if (failureCell.Value is string error && error.Length > 0)
            {
                row.Cells[columnStatus.Index].ToolTipText = error;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
        }

        /// <summary>
        /// 将当前批次交给主窗口取得参数并启动后台测量，在当前页显示逐图及整批误差并更新共用三维页。
        /// 页面已释放或参数已变化时忽略已返回的旧结果。
        /// </summary>
        /// <param name="sender">开始验证按钮。</param>
        /// <param name="e">按钮事件数据。</param>
        private async void Measure(object sender, EventArgs e)
        {
            if (pairs.Count == 0)
            {
                MessageBox.Show(this, "请先导入配对或加入主窗口已有图像。", "缺少验收输入");
                return;
            }

            bool independentConfirmed = independent.Checked;
            LightPlaneAcceptancePair[] batch = pairs.ToArray();
            InvalidateReport(null, EventArgs.Empty);
            int version = inputVersion;
            layout.Enabled = false;
            UseWaitCursor = true;
            status.Text = $"正在验证 {batch.Length} 组图像…";
            try
            {
                LightPlaneAcceptance result = await measure(independentConfirmed, batch);
                if (IsDisposed || Disposing || version != inputVersion)
                {
                    return;
                }

                report = result;
                grid.Rows.Clear();
                for (int i = 0; i < report.Poses.Count; i++)
                {
                    // 结果中的后台配对只用于来源记录，行操作仍指向验收列表持有的原配对。
                    AddResultRow(batch[i], report.Poses[i].GetSummaryValues());
                }
                ShowBatchZSummary(report.BatchZSummary);
                int failed = report.Poses.Count(pose => pose.Error.Length > 0);
                status.Text = $"{report.Provenance}。已测量 {batch.Length - failed} 组，失败 {failed} 组。Z 偏差 = 光面 Z − 板面 Z。";
                export.Enabled = true;

                try
                {
                    ShowPreview(report);
                }
                catch (Exception ex)
                {
                    status.Text += " 三维预览失败：" + ex.Message;
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing && version == inputVersion)
                {
                    InvalidateReport(null, EventArgs.Empty);
                    MessageBox.Show(this, ex.Message, "批次验证失败");
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    UseWaitCursor = false;
                    layout.Enabled = true;
                }
            }
        }

        /// <summary>释放验收列表持有的内存配对及页内控件。后台任务使用独立的图像引用。</summary>
        /// <param name="disposing">为真时释放本页持有的托管对象及图像引用。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (LightPlaneAcceptancePair pair in pairs)
                {
                    pair.Dispose();
                }
                pairs.Clear();
            }
            base.Dispose(disposing);
        }

        /// <summary>在表格底部显示整批有效样本的相机 Z 统计。无有效点时显示对应状态。</summary>
        /// <param name="values">与 CSV 共用的整批汇总行，点数为整数，统计值单位为毫米。</param>
        /// <remarks>在 UI 线程调用。固定行不参与逐姿态列表的选择和滚动。</remarks>
        private void ShowBatchZSummary(IReadOnlyList<object> values)
        {
            int pointCount = (int)values[LightPlaneAcceptance.ValidPointCountColumn];
            int z = LightPlaneAcceptance.ZStatisticsColumn;
            batchZSummary.Text = pointCount > 0
                ? $"整批 Z 汇总（mm）  均值 {values[z]:F4}  RMS {values[z + 1]:F4}  " +
                  $"绝对 P95 {values[z + 2]:F4}  最大绝对值 {values[z + 3]:F4}  有效点 {pointCount:N0}"
                : "整批 Z 汇总  无有效点";
            batchZSummary.Visible = true;
        }

        /// <summary>
        /// 将每组激光的标定板参考位置及光面重建点交给共用的 Helix 三维页，按实际相机坐标显示。
        /// 有效场景就绪后启用跳转按钮。无有效点时，结果仍可在表格中查看。
        /// </summary>
        /// <param name="result">当前批次的快照，提供平面位姿及逐姿态的有效点。</param>
        /// <remarks>在 UI 线程创建视口，发布后由主窗口接管并负责释放。</remarks>
        private void ShowPreview(LightPlaneAcceptance result)
        {
            var groups = new List<Point3DCollection>();
            var reconstructed = new Point3DCollection();
            foreach (LightPlaneAcceptance.PoseResult pose in result.Poses.Where(pose => pose.Points.Count > 0))
            {
                var group = new Point3DCollection(pose.Points.Count);
                foreach (LightPlaneAcceptance.PointResult point in pose.Points)
                {
                    group.Add(point.Board);
                    reconstructed.Add(point.Light);
                }
                group.Freeze();
                groups.Add(group);
            }

            if (groups.Count > 0)
            {
                reconstructed.Freeze();
                publishPreview(new LightPlanePreviewControl(groups, result.PlaneOrigin, result.PlaneAxisX,
                    result.PlaneAxisY, reconstructed));
                viewPreview.Enabled = true;
            }
        }

        /// <summary>将当前测量快照保存为含参数来源、逐姿态汇总和逐点坐标的 CSV。</summary>
        /// <param name="sender">导出按钮，仅有当前计算快照时启用。</param>
        /// <param name="e">按钮事件数据。</param>
        private void Export(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog
            {
                Filter = "CSV 文件 (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = "光平面验收_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv"
            })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        report.ExportCsv(dialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, ex.Message, "导出失败");
                    }
                }
            }
        }
    }
}

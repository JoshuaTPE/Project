using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WeatherProj
{
    public partial class MainForm : Form
    {
        private readonly CwaClient _client = new CwaClient();
        private bool _loading;

        public MainForm()
        {
            InitializeComponent();
        }

        private async void MainForm_Shown(object sender, EventArgs e)
        {
            refreshTimer.Start();
            await RefreshAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshAsync();
        }

        private async void refreshTimer_Tick(object sender, EventArgs e)
        {
            await RefreshAsync();
        }

        private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            refreshTimer.Enabled = chkAutoRefresh.Checked;
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            refreshTimer.Stop();
            _client.Dispose();
        }

        private async System.Threading.Tasks.Task RefreshAsync()
        {
            if (_loading)
                return;

            _loading = true;
            btnRefresh.Enabled = false;
            SetStatus("資料更新中…", false);
            try
            {
                FetchResult result = await _client.FetchAsync();
                if (IsDisposed)
                    return;

                int missing = ShowObservations(result.Observations);

                string status = "更新時間 " + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                if (missing > 0)
                    status += "，" + missing + " 個縣市暫無資料";
                if (result.Warnings.Count > 0)
                    status += "，部分資料下載失敗（" + string.Join("；", result.Warnings) + "）";
                SetStatus(status, missing > 0 || result.Warnings.Count > 0);
            }
            catch (Exception ex)
            {
                // 保留畫面上原有的資料，只在狀態列提示，避免自動更新時一直跳對話框
                if (!IsDisposed)
                    SetStatus("更新失敗：" + ex.Message, true);
            }
            finally
            {
                _loading = false;
                if (!IsDisposed)
                    btnRefresh.Enabled = true;
            }
        }

        /// <summary>更新表格，回傳沒有資料的縣市數。</summary>
        private int ShowObservations(List<StationObservation> observations)
        {
            DataGridViewColumn sortColumn = grid.SortedColumn;
            SortOrder sortOrder = grid.SortOrder;
            int missing = 0;

            grid.Rows.Clear();
            foreach (County county in CountyCatalog.All)
            {
                StationObservation o = CountyCatalog.Pick(county, observations, DateTimeOffset.Now);
                if (o == null)
                {
                    missing++;
                    grid.Rows.Add(county.Name);
                    continue;
                }

                int index = grid.Rows.Add(
                    county.Name, o.Temperature, o.DailyHigh, o.DailyLow, o.Weather, o.Humidity,
                    o.StationName + "（" + o.Town + "）", o.ObsTime.LocalDateTime);

                DataGridViewCellStyle style = grid.Rows[index].Cells[colTemperature.Index].Style;
                style.BackColor = TemperatureColor(o.Temperature.Value);
                style.SelectionBackColor = style.BackColor;
                style.SelectionForeColor = grid.DefaultCellStyle.ForeColor;
            }

            // 沿用使用者先前點選的排序
            if (sortColumn != null && sortOrder != SortOrder.None)
            {
                grid.Sort(sortColumn, sortOrder == SortOrder.Descending
                    ? System.ComponentModel.ListSortDirection.Descending
                    : System.ComponentModel.ListSortDirection.Ascending);
            }
            grid.ClearSelection();
            return missing;
        }

        private static Color TemperatureColor(double t)
        {
            if (t < 10) return Color.FromArgb(158, 197, 240);
            if (t < 15) return Color.FromArgb(190, 220, 245);
            if (t < 20) return Color.FromArgb(205, 236, 228);
            if (t < 25) return Color.FromArgb(221, 240, 200);
            if (t < 30) return Color.FromArgb(255, 236, 179);
            if (t < 35) return Color.FromArgb(255, 204, 153);
            return Color.FromArgb(247, 168, 158);
        }

        private void SetStatus(string text, bool warning)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = warning ? Color.Firebrick : SystemColors.ControlText;
        }
    }
}

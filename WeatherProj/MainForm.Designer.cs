namespace WeatherProj
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle temperatureStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle highStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle lowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle humidityStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle timeStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colCounty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTemperature = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHigh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWeather = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHumidity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSource = new System.Windows.Forms.ToolStripStatusLabel();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // panelTop
            //
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.chkAutoRefresh);
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(864, 52);
            this.panelTop.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(162, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "今日各縣市氣溫";
            //
            // chkAutoRefresh
            //
            this.chkAutoRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkAutoRefresh.Checked = true;
            this.chkAutoRefresh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoRefresh.Location = new System.Drawing.Point(560, 13);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(180, 26);
            this.chkAutoRefresh.TabIndex = 1;
            this.chkAutoRefresh.Text = "每 10 分鐘自動更新";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.chkAutoRefresh_CheckedChanged);
            //
            // btnRefresh
            //
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(752, 11);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "立即更新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // grid
            //
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.SystemColors.Window;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.grid.ColumnHeadersHeight = 32;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCounty,
            this.colTemperature,
            this.colHigh,
            this.colLow,
            this.colWeather,
            this.colHumidity,
            this.colStation,
            this.colTime});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.SystemColors.Window;
            cellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            cellStyle.NullValue = "—";
            cellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            cellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.grid.DefaultCellStyle = cellStyle;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 52);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 27;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(864, 632);
            this.grid.TabIndex = 1;
            //
            // colCounty
            //
            this.colCounty.FillWeight = 80F;
            this.colCounty.HeaderText = "縣市";
            this.colCounty.Name = "colCounty";
            this.colCounty.ReadOnly = true;
            //
            // colTemperature
            //
            temperatureStyle.Format = "0.0";
            this.colTemperature.DefaultCellStyle = temperatureStyle;
            this.colTemperature.FillWeight = 100F;
            this.colTemperature.HeaderText = "目前氣溫 °C";
            this.colTemperature.Name = "colTemperature";
            this.colTemperature.ReadOnly = true;
            //
            // colHigh
            //
            highStyle.Format = "0.0";
            this.colHigh.DefaultCellStyle = highStyle;
            this.colHigh.FillWeight = 100F;
            this.colHigh.HeaderText = "今日最高 °C";
            this.colHigh.Name = "colHigh";
            this.colHigh.ReadOnly = true;
            //
            // colLow
            //
            lowStyle.Format = "0.0";
            this.colLow.DefaultCellStyle = lowStyle;
            this.colLow.FillWeight = 100F;
            this.colLow.HeaderText = "今日最低 °C";
            this.colLow.Name = "colLow";
            this.colLow.ReadOnly = true;
            //
            // colWeather
            //
            this.colWeather.FillWeight = 90F;
            this.colWeather.HeaderText = "天氣";
            this.colWeather.Name = "colWeather";
            this.colWeather.ReadOnly = true;
            //
            // colHumidity
            //
            humidityStyle.Format = "0";
            this.colHumidity.DefaultCellStyle = humidityStyle;
            this.colHumidity.FillWeight = 80F;
            this.colHumidity.HeaderText = "濕度 %";
            this.colHumidity.Name = "colHumidity";
            this.colHumidity.ReadOnly = true;
            //
            // colStation
            //
            this.colStation.FillWeight = 170F;
            this.colStation.HeaderText = "觀測站";
            this.colStation.Name = "colStation";
            this.colStation.ReadOnly = true;
            //
            // colTime
            //
            timeStyle.Format = "MM/dd HH:mm";
            this.colTime.DefaultCellStyle = timeStyle;
            this.colTime.FillWeight = 110F;
            this.colTime.HeaderText = "觀測時間";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblSource});
            this.statusStrip.Location = new System.Drawing.Point(0, 684);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(864, 22);
            this.statusStrip.TabIndex = 2;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(600, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSource
            //
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(200, 17);
            this.lblSource.Text = "資料來源：中央氣象署開放資料平臺";
            //
            // refreshTimer
            //
            this.refreshTimer.Interval = 600000;
            this.refreshTimer.Tick += new System.EventHandler(this.refreshTimer_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(864, 706);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.MinimumSize = new System.Drawing.Size(760, 400);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "各縣市氣溫";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCounty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTemperature;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHigh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeather;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHumidity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblSource;
        private System.Windows.Forms.Timer refreshTimer;
    }
}

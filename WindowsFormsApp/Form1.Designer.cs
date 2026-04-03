namespace WindowsFormsApp
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.dataGridView_DbData = new System.Windows.Forms.DataGridView();
            this.topDashboardLayout = new System.Windows.Forms.TableLayoutPanel();
            this.diskPanel = new System.Windows.Forms.Panel();
            this.diskUsageCard = new WindowsFormsApp.DiskUsageCard();
            this.cpuPanel = new System.Windows.Forms.Panel();
            this.cpuChart = new LiveCharts.WinForms.CartesianChart();
            this.lblCpuValue = new System.Windows.Forms.Label();
            this.lblCpuTitle = new System.Windows.Forms.Label();
            this.memoryPanel = new System.Windows.Forms.Panel();
            this.memoryChart = new LiveCharts.WinForms.CartesianChart();
            this.lblMemoryValue = new System.Windows.Forms.Label();
            this.lblMemoryTitle = new System.Windows.Forms.Label();
            this.downloadPanel = new System.Windows.Forms.Panel();
            this.downloadChart = new LiveCharts.WinForms.CartesianChart();
            this.lblDownloadValue = new System.Windows.Forms.Label();
            this.lblDownloadTitle = new System.Windows.Forms.Label();
            this.uploadPanel = new System.Windows.Forms.Panel();
            this.uploadChart = new LiveCharts.WinForms.CartesianChart();
            this.lblUploadValue = new System.Windows.Forms.Label();
            this.lblUploadTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.updateTimer = new System.Windows.Forms.Timer(this.components);
            this.mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_DbData)).BeginInit();
            this.topDashboardLayout.SuspendLayout();
            this.diskPanel.SuspendLayout();
            this.cpuPanel.SuspendLayout();
            this.memoryPanel.SuspendLayout();
            this.downloadPanel.SuspendLayout();
            this.uploadPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.mainPanel.Controls.Add(this.dataGridView_DbData);
            this.mainPanel.Controls.Add(this.topDashboardLayout);
            this.mainPanel.Controls.Add(this.lblTitle);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(20);
            this.mainPanel.Size = new System.Drawing.Size(1400, 781);
            this.mainPanel.TabIndex = 0;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // dataGridView_DbData
            // 
            this.dataGridView_DbData.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView_DbData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_DbData.Location = new System.Drawing.Point(28, 335);
            this.dataGridView_DbData.Name = "dataGridView_DbData";
            this.dataGridView_DbData.RowTemplate.Height = 23;
            this.dataGridView_DbData.Size = new System.Drawing.Size(700, 330);
            this.dataGridView_DbData.TabIndex = 6;
            // 
            // topDashboardLayout
            // 
            this.topDashboardLayout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.topDashboardLayout.ColumnCount = 5;
            this.topDashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.topDashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this.topDashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this.topDashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.topDashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.topDashboardLayout.Controls.Add(this.diskPanel, 0, 0);
            this.topDashboardLayout.Controls.Add(this.cpuPanel, 1, 0);
            this.topDashboardLayout.Controls.Add(this.memoryPanel, 2, 0);
            this.topDashboardLayout.Controls.Add(this.downloadPanel, 3, 0);
            this.topDashboardLayout.Controls.Add(this.uploadPanel, 4, 0);
            this.topDashboardLayout.Location = new System.Drawing.Point(28, 60);
            this.topDashboardLayout.Name = "topDashboardLayout";
            this.topDashboardLayout.RowCount = 1;
            this.topDashboardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.topDashboardLayout.Size = new System.Drawing.Size(1444, 250);
            this.topDashboardLayout.TabIndex = 1;
            // 
            // diskPanel
            // 
            this.diskPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.diskPanel.Controls.Add(this.diskUsageCard);
            this.diskPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.diskPanel.Location = new System.Drawing.Point(3, 3);
            this.diskPanel.MinimumSize = new System.Drawing.Size(240, 250);
            this.diskPanel.Name = "diskPanel";
            this.diskPanel.Size = new System.Drawing.Size(253, 250);
            this.diskPanel.TabIndex = 0;
            // 
            // diskUsageCard
            // 
            this.diskUsageCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.diskUsageCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.diskUsageCard.DriveLabel = "C:";
            this.diskUsageCard.FreeText = "여유 0 GB / 총 0 GB";
            this.diskUsageCard.Location = new System.Drawing.Point(0, 0);
            this.diskUsageCard.MinimumSize = new System.Drawing.Size(240, 250);
            this.diskUsageCard.Name = "diskUsageCard";
            this.diskUsageCard.Size = new System.Drawing.Size(253, 250);
            this.diskUsageCard.StatusText = "정상";
            this.diskUsageCard.TabIndex = 0;
            this.diskUsageCard.Text = "diskUsageCard";
            this.diskUsageCard.UsedText = "사용 0 GB";
            this.diskUsageCard.UsagePercent = 67F;
            // 
            // cpuPanel
            // 
            this.cpuPanel.BackColor = System.Drawing.Color.White;
            this.cpuPanel.Controls.Add(this.cpuChart);
            this.cpuPanel.Controls.Add(this.lblCpuValue);
            this.cpuPanel.Controls.Add(this.lblCpuTitle);
            this.cpuPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cpuPanel.Location = new System.Drawing.Point(275, 3);
            this.cpuPanel.Name = "cpuPanel";
            this.cpuPanel.Size = new System.Drawing.Size(326, 244);
            this.cpuPanel.TabIndex = 1;
            // 
            // cpuChart
            // 
            this.cpuChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cpuChart.Location = new System.Drawing.Point(10, 48);
            this.cpuChart.Name = "cpuChart";
            this.cpuChart.Size = new System.Drawing.Size(306, 186);
            this.cpuChart.TabIndex = 1;
            // 
            // lblCpuValue
            // 
            this.lblCpuValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCpuValue.AutoSize = true;
            this.lblCpuValue.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblCpuValue.ForeColor = System.Drawing.Color.Gray;
            this.lblCpuValue.Location = new System.Drawing.Point(278, 17);
            this.lblCpuValue.Name = "lblCpuValue";
            this.lblCpuValue.Size = new System.Drawing.Size(38, 15);
            this.lblCpuValue.TabIndex = 2;
            this.lblCpuValue.Text = "100%";
            this.lblCpuValue.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblCpuTitle
            // 
            this.lblCpuTitle.AutoSize = true;
            this.lblCpuTitle.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblCpuTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblCpuTitle.Location = new System.Drawing.Point(15, 15);
            this.lblCpuTitle.Name = "lblCpuTitle";
            this.lblCpuTitle.Size = new System.Drawing.Size(36, 19);
            this.lblCpuTitle.TabIndex = 0;
            this.lblCpuTitle.Text = "CPU";
            // 
            // memoryPanel
            // 
            this.memoryPanel.BackColor = System.Drawing.Color.White;
            this.memoryPanel.Controls.Add(this.memoryChart);
            this.memoryPanel.Controls.Add(this.lblMemoryValue);
            this.memoryPanel.Controls.Add(this.lblMemoryTitle);
            this.memoryPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoryPanel.Location = new System.Drawing.Point(645, 3);
            this.memoryPanel.Name = "memoryPanel";
            this.memoryPanel.Size = new System.Drawing.Size(326, 244);
            this.memoryPanel.TabIndex = 2;
            // 
            // memoryChart
            // 
            this.memoryChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.memoryChart.Location = new System.Drawing.Point(10, 48);
            this.memoryChart.Name = "memoryChart";
            this.memoryChart.Size = new System.Drawing.Size(306, 186);
            this.memoryChart.TabIndex = 2;
            // 
            // lblMemoryValue
            // 
            this.lblMemoryValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMemoryValue.AutoSize = true;
            this.lblMemoryValue.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblMemoryValue.ForeColor = System.Drawing.Color.Gray;
            this.lblMemoryValue.Location = new System.Drawing.Point(270, 17);
            this.lblMemoryValue.Name = "lblMemoryValue";
            this.lblMemoryValue.Size = new System.Drawing.Size(46, 15);
            this.lblMemoryValue.TabIndex = 1;
            this.lblMemoryValue.Text = "12.3GB";
            this.lblMemoryValue.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblMemoryTitle
            // 
            this.lblMemoryTitle.AutoSize = true;
            this.lblMemoryTitle.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblMemoryTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblMemoryTitle.Location = new System.Drawing.Point(15, 15);
            this.lblMemoryTitle.Name = "lblMemoryTitle";
            this.lblMemoryTitle.Size = new System.Drawing.Size(51, 19);
            this.lblMemoryTitle.TabIndex = 0;
            this.lblMemoryTitle.Text = "메모리";
            // 
            // downloadPanel
            // 
            this.downloadPanel.BackColor = System.Drawing.Color.White;
            this.downloadPanel.Controls.Add(this.downloadChart);
            this.downloadPanel.Controls.Add(this.lblDownloadValue);
            this.downloadPanel.Controls.Add(this.lblDownloadTitle);
            this.downloadPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.downloadPanel.Location = new System.Drawing.Point(1015, 3);
            this.downloadPanel.Name = "downloadPanel";
            this.downloadPanel.Size = new System.Drawing.Size(254, 244);
            this.downloadPanel.TabIndex = 3;
            // 
            // downloadChart
            // 
            this.downloadChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.downloadChart.Location = new System.Drawing.Point(10, 48);
            this.downloadChart.Name = "downloadChart";
            this.downloadChart.Size = new System.Drawing.Size(234, 186);
            this.downloadChart.TabIndex = 2;
            // 
            // lblDownloadValue
            // 
            this.lblDownloadValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDownloadValue.AutoSize = true;
            this.lblDownloadValue.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblDownloadValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(255)))));
            this.lblDownloadValue.Location = new System.Drawing.Point(190, 17);
            this.lblDownloadValue.Name = "lblDownloadValue";
            this.lblDownloadValue.Size = new System.Drawing.Size(54, 15);
            this.lblDownloadValue.TabIndex = 1;
            this.lblDownloadValue.Text = "0.0Mbps";
            this.lblDownloadValue.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblDownloadTitle
            // 
            this.lblDownloadTitle.AutoSize = true;
            this.lblDownloadTitle.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblDownloadTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblDownloadTitle.Location = new System.Drawing.Point(15, 15);
            this.lblDownloadTitle.Name = "lblDownloadTitle";
            this.lblDownloadTitle.Size = new System.Drawing.Size(83, 19);
            this.lblDownloadTitle.TabIndex = 0;
            this.lblDownloadTitle.Text = "다운로드 ↓";
            // 
            // uploadPanel
            // 
            this.uploadPanel.BackColor = System.Drawing.Color.White;
            this.uploadPanel.Controls.Add(this.uploadChart);
            this.uploadPanel.Controls.Add(this.lblUploadValue);
            this.uploadPanel.Controls.Add(this.lblUploadTitle);
            this.uploadPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uploadPanel.Location = new System.Drawing.Point(1275, 3);
            this.uploadPanel.Name = "uploadPanel";
            this.uploadPanel.Size = new System.Drawing.Size(166, 244);
            this.uploadPanel.TabIndex = 4;
            // 
            // uploadChart
            // 
            this.uploadChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uploadChart.Location = new System.Drawing.Point(10, 48);
            this.uploadChart.Name = "uploadChart";
            this.uploadChart.Size = new System.Drawing.Size(146, 186);
            this.uploadChart.TabIndex = 2;
            // 
            // lblUploadValue
            // 
            this.lblUploadValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUploadValue.AutoSize = true;
            this.lblUploadValue.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblUploadValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.lblUploadValue.Location = new System.Drawing.Point(102, 17);
            this.lblUploadValue.Name = "lblUploadValue";
            this.lblUploadValue.Size = new System.Drawing.Size(54, 15);
            this.lblUploadValue.TabIndex = 1;
            this.lblUploadValue.Text = "0.0Mbps";
            this.lblUploadValue.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblUploadTitle
            // 
            this.lblUploadTitle.AutoSize = true;
            this.lblUploadTitle.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblUploadTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblUploadTitle.Location = new System.Drawing.Point(15, 15);
            this.lblUploadTitle.Name = "lblUploadTitle";
            this.lblUploadTitle.Size = new System.Drawing.Size(69, 19);
            this.lblUploadTitle.TabIndex = 0;
            this.lblUploadTitle.Text = "업로드 ↑";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(23, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(185, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "사용량 및 서버 상태";
            // 
            // updateTimer
            // 
            this.updateTimer.Interval = 1000;
            this.updateTimer.Tick += new System.EventHandler(this.UpdateTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1500, 860);
            this.Controls.Add(this.mainPanel);
            this.MinimumSize = new System.Drawing.Size(1380, 800);
            this.Name = "Form1";
            this.Text = "시스템 모니터";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_DbData)).EndInit();
            this.topDashboardLayout.ResumeLayout(false);
            this.diskPanel.ResumeLayout(false);
            this.cpuPanel.ResumeLayout(false);
            this.cpuPanel.PerformLayout();
            this.memoryPanel.ResumeLayout(false);
            this.memoryPanel.PerformLayout();
            this.downloadPanel.ResumeLayout(false);
            this.downloadPanel.PerformLayout();
            this.uploadPanel.ResumeLayout(false);
            this.uploadPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.DataGridView dataGridView_DbData;
        private System.Windows.Forms.TableLayoutPanel topDashboardLayout;
        private System.Windows.Forms.Panel diskPanel;
        private WindowsFormsApp.DiskUsageCard diskUsageCard;
        private System.Windows.Forms.Panel cpuPanel;
        private LiveCharts.WinForms.CartesianChart cpuChart;
        private System.Windows.Forms.Label lblCpuValue;
        private System.Windows.Forms.Label lblCpuTitle;
        private System.Windows.Forms.Panel memoryPanel;
        private LiveCharts.WinForms.CartesianChart memoryChart;
        private System.Windows.Forms.Label lblMemoryValue;
        private System.Windows.Forms.Label lblMemoryTitle;
        private System.Windows.Forms.Panel downloadPanel;
        private LiveCharts.WinForms.CartesianChart downloadChart;
        private System.Windows.Forms.Label lblDownloadValue;
        private System.Windows.Forms.Label lblDownloadTitle;
        private System.Windows.Forms.Panel uploadPanel;
        private LiveCharts.WinForms.CartesianChart uploadChart;
        private System.Windows.Forms.Label lblUploadValue;
        private System.Windows.Forms.Label lblUploadTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Timer updateTimer;
    }
}

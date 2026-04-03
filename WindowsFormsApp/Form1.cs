using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.WinForms;
using LiveCharts.Wpf;
using Microsoft.Data.SqlClient;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        private SystemMonitor systemMonitor;
        private ChartValues<ObservableValue> cpuValues;
        private ChartValues<ObservableValue> memoryValues;
        private ChartValues<ObservableValue> uploadValues;
        private ChartValues<ObservableValue> downloadValues;
        private const int maxDataPoints = 60;

        public Form1()
        {
            InitializeComponent();
            systemMonitor = new SystemMonitor();
            InitializeCharts();
            ConfigureDashboardLayout();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 초기 값 읽기 (첫 번째 호출은 0을 반환하므로 한 번 호출)
            systemMonitor.GetCpuUsage();
            systemMonitor.GetNetworkSpeed();

            RefreshSystemMetrics();

            // 타이머 시작
            updateTimer.Start();

            DataTable dt = GetProductsDataTable();
            dataGridView_DbData.DataSource = dt; // 데이터 그리드뷰에 바로 표시            
        }

        private void InitializeCharts()
        {
            // CPU 차트 초기화
            cpuValues = new ChartValues<ObservableValue>();
            for (int i = 0; i < maxDataPoints; i++)
            {
                cpuValues.Add(new ObservableValue(0));
            }

            cpuChart.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Values = cpuValues,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 180, 100)),
                    StrokeThickness = 2,
                    PointGeometry = null
                }
            };
            cpuChart.AxisX.Add(new Axis { ShowLabels = false });
            cpuChart.AxisY.Add(new Axis { MinValue = 0, MaxValue = 100, ShowLabels = false });
            cpuChart.LegendLocation = LegendLocation.None;

            // 메모리 차트 초기화
            memoryValues = new ChartValues<ObservableValue>();
            for (int i = 0; i < maxDataPoints; i++)
            {
                memoryValues.Add(new ObservableValue(0));
            }

            memoryChart.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Values = memoryValues,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(200, 120, 220)),
                    StrokeThickness = 2,
                    PointGeometry = null
                }
            };
            memoryChart.AxisX.Add(new Axis { ShowLabels = false });
            memoryChart.AxisY.Add(new Axis { MinValue = 0, MaxValue = 100, ShowLabels = false });
            memoryChart.LegendLocation = LegendLocation.None;

            // 다운로드 차트 초기화
            downloadValues = new ChartValues<ObservableValue>();
            for (int i = 0; i < maxDataPoints; i++)
            {
                downloadValues.Add(new ObservableValue(0));
            }

            downloadChart.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Values = downloadValues,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 180, 255)),
                    StrokeThickness = 2,
                    PointGeometry = null
                }
            };
            downloadChart.AxisX.Add(new Axis { ShowLabels = false });
            downloadChart.AxisY.Add(new Axis { MinValue = 0, ShowLabels = false });
            downloadChart.LegendLocation = LegendLocation.None;

            // 업로드 차트 초기화
            uploadValues = new ChartValues<ObservableValue>();
            for (int i = 0; i < maxDataPoints; i++)
            {
                uploadValues.Add(new ObservableValue(0));
            }

            uploadChart.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Values = uploadValues,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 130, 130)),
                    StrokeThickness = 2,
                    PointGeometry = null
                }
            };
            uploadChart.AxisX.Add(new Axis { ShowLabels = false });
            uploadChart.AxisY.Add(new Axis { MinValue = 0, ShowLabels = false });
            uploadChart.LegendLocation = LegendLocation.None;
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                RefreshSystemMetrics();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update error: {ex.Message}");
            }
        }

        private void RefreshSystemMetrics()
        {
            float cpuUsage = systemMonitor.GetCpuUsage();
            cpuValues.RemoveAt(0);
            cpuValues.Add(new ObservableValue(cpuUsage));
            lblCpuValue.Text = $"{cpuUsage:F0}%";

            float memoryUsage = systemMonitor.GetMemoryUsage();
            memoryValues.RemoveAt(0);
            memoryValues.Add(new ObservableValue(memoryUsage));
            lblMemoryValue.Text = $"{memoryUsage:F0}%";

            DiskUsageInfo diskUsage = systemMonitor.GetDiskUsageInfo();
            diskUsageCard.UpdateUsage(diskUsage);

            var (upload, download) = systemMonitor.GetNetworkSpeed();

            downloadValues.RemoveAt(0);
            downloadValues.Add(new ObservableValue(download));
            lblDownloadValue.Text = $"{download:F1}Mbps";

            uploadValues.RemoveAt(0);
            uploadValues.Add(new ObservableValue(upload));
            lblUploadValue.Text = $"{upload:F1}Mbps";

            double maxDownload = downloadValues.Max(v => v.Value);
            if (downloadChart.AxisY.Count > 0)
            {
                downloadChart.AxisY[0].MaxValue = Math.Max(10, Math.Ceiling(maxDownload / 10) * 10);
            }

            double maxUpload = uploadValues.Max(v => v.Value);
            if (uploadChart.AxisY.Count > 0)
            {
                uploadChart.AxisY[0].MaxValue = Math.Max(10, Math.Ceiling(maxUpload / 10) * 10);
            }
        }

        private void ConfigureDashboardLayout()
        {
            topDashboardLayout.SuspendLayout();

            topDashboardLayout.ColumnStyles.Clear();
            topDashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            topDashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            topDashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            topDashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            topDashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));

            ConfigureMetricPanel(diskPanel, new Padding(0, 0, 16, 0));
            ConfigureMetricPanel(cpuPanel, new Padding(0, 0, 16, 0));
            ConfigureMetricPanel(memoryPanel, new Padding(0, 0, 16, 0));
            ConfigureMetricPanel(downloadPanel, new Padding(0, 0, 16, 0));
            ConfigureMetricPanel(uploadPanel, new Padding(0));

            diskPanel.MinimumSize = new Size(300, 280);
            diskUsageCard.MinimumSize = new Size(300, 280);
            topDashboardLayout.Height = 280;

            topDashboardLayout.ResumeLayout(false);
        }

        private static void ConfigureMetricPanel(Panel panel, Padding margin)
        {
            panel.Dock = DockStyle.Fill;
            panel.Margin = margin;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            updateTimer.Stop();
            systemMonitor?.Dispose();
            base.OnFormClosing(e);
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
       
        public DataTable GetProductsDataTable()
        {
            // 1. 연결 문자열 설정 (Windows 인증 예시)
            string connectionString = "Server=localhost\\SQLEXPRESS; Database=TESTMDB; Integrated Security=True; TrustServerCertificate=True;";

            // 2. 결과를 담을 빈 DataTable 생성
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // 3. 실행할 SQL 쿼리문
                    string query = "SELECT * FROM Products";

                    // 4. SqlDataAdapter를 생성 (쿼리와 연결 객체 전달)
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    // 5. Fill 메서드를 호출하여 DB 데이터를 DataTable로 채움
                    // 별도의 connection.Open() 호출 없이도 adapter가 내부에서 자동으로 처리함
                    adapter.Fill(dataTable);

                    Console.WriteLine($"조회 성공: {dataTable.Rows.Count}개의 행을 가져왔습니다.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"오류 발생: {ex.Message}");
                }
            }

            return dataTable;
        }

    }
}

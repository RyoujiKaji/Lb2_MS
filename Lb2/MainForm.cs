using System.Windows.Forms.DataVisualization.Charting;

namespace Lb2
{
    public partial class MainForm : Form, IChartShower
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Константы 
        private const double P = 60000, A = 1.1, M = 1000, U = 10, CX = 0.02, CY = 0.001, M1 = 0.05, M2 = 0.01, G = 9.81, T = 13;

        // Модель
        public double[] ModelEquations(double t, double[] x)
        {
            double[] dx = new double[5];
            double denominator = M - U * t;
            dx[0] = -G * Math.Sin(x[1]) + (P - A * CX * Math.Pow(x[0], 2)) / denominator;
            dx[1] = (-G + (P * Math.Sin(x[4] - x[1]) + A * CY * Math.Pow(x[0], 2)) / denominator) / x[0];
            dx[2] = (M1 * A * (x[1] - x[4]) * Math.Pow(x[0], 2) - M2 * A * Math.Pow(x[0], 2) * x[2]) / denominator;
            dx[3] = x[0] * Math.Sin(x[1]);
            dx[4] = x[2];
            return dx;
        }

        public void SetupCharts(int order)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();

            for (int i = 0; i < order; i++)
            {
                string areaName = $"Area{i}";
                ChartArea area = new ChartArea(areaName);

                // --- Настройка оси X (Время) ---
                area.AxisX.LabelStyle.Format = "F1"; // Один знак после запятой для точности
                area.AxisX.Interval = 1.0;
                area.AxisX.MajorGrid.LineColor = Color.LightGray;
                area.AxisX.MinorGrid.Enabled = true; // Включаем мелкую сетку
                area.AxisX.MinorGrid.Interval = 0.5;  // Мелкая сетка каждые 0.5 сек
                area.AxisX.MinorGrid.LineColor = Color.FromArgb(240, 240, 240);

                // --- Настройка оси Y (Значения) ---
                area.AxisY.IsStartedFromZero = false;
                area.AxisY.MajorGrid.LineColor = Color.LightGray;

                // Автоматический расчет интервала для Y
                area.AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;

                // --- Увеличение размера области ---
                area.InnerPlotPosition = new ElementPosition(10, 5, 85, 85);

                chart.ChartAreas.Add(area);

                var s = new Series($"x{i + 1}")
                {
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 2,
                    ChartArea = areaName
                };
                chart.Series.Add(s);
            }
        }

        public void OnNewDataReceived(object sender, CalculationEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => OnNewDataReceived(sender, e)));
                return;
            }

            for (int i = 0; i < e.X.Length; i++)
            {
                if (i < chart.Series.Count)
                    chart.Series[i].Points.AddXY(e.T, e.X[i]);
            }
        }

        private async void solveButton_Click(object sender, EventArgs e)
        {
            solveButton.Enabled = false;

            double[] x0 = { 1500, 1, 0, 0, 1 };
            //double T = 10.0;
            int order = 5;

            SetupCharts(order);
            RungeKuttaSolver solver = new RungeKuttaSolver(order);
            solver.NewDataCalculated += this.OnNewDataReceived;

            await Task.Run(() =>
            {
                // подбираем шаг
                var selection = solver.SolveWithStepSelection(ModelEquations, x0, T, 0.1, 3);

                //рисуем графики
                solver.IsEventsEnabled = true;
                solver.Solve(ModelEquations, 0, x0, T, selection.h, 0.05);

                this.Invoke(new Action(() =>
                {
                    stateVarLabel.Text = $"x4(T) = {selection.result[3]:F6}";
                    deltaLabel.Text = $"delta = {selection.delta:F10}%";
                    stepLabel.Text = $"h = {selection.h:F8}";
                }));
            });

            solveButton.Enabled = true;
        }
    }
}


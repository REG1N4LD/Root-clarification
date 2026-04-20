using NCalc;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Root_clarification
{
    public partial class BisectionMetod : Form
    {
        private int digits;
        private double result;

        public BisectionMetod()
        {
            InitializeComponent();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void одиночноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            NewtonMetod secondForm = new NewtonMetod();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }

        private void параллельноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewtonMetod secondForm = new NewtonMetod();
            secondForm.Show();
        }
        private void btnPlot_Click(object sender, EventArgs e)
        {
            try
            {
                double Xmin = double.Parse(txtXmin.Text, CultureInfo.InvariantCulture);
                double Xmax = double.Parse(txtXmax.Text, CultureInfo.InvariantCulture);
                double Ymin = double.Parse(txtYmin.Text, CultureInfo.InvariantCulture);
                double Ymax = double.Parse(txtYmax.Text, CultureInfo.InvariantCulture);
                double Step = double.Parse(txtStep.Text, CultureInfo.InvariantCulture);
                string formula = txtFormula.Text.Trim();

                if (Xmin >= Xmax || Step <= 0)
                    throw new ArgumentException("Некорректные границы X или шаг.");

                string preparedFormula = Regex.Replace(formula, @"(\w+)\s*\^\s*(\w+)", "Pow($1, $2)");
                preparedFormula = Regex.Replace(preparedFormula, @"\(([^()]+)\)\s*\^\s*(\w+)", "Pow(($1), $2)");

                Expression expr = new Expression(preparedFormula, EvaluateOptions.IgnoreCase);
                expr.Parameters["x"] = 0.0;

                int count = (int)Math.Ceiling((Xmax - Xmin) / Step) + 1;
                double[] x = new double[count];
                double[] y = new double[count];

                for (int i = 0; i < count; i++)
                {
                    x[i] = Xmin + Step * i;
                    expr.Parameters["x"] = x[i];
                    double val;
                    try
                    {
                        val = Convert.ToDouble(expr.Evaluate());
                    }
                    catch
                    {
                        val = double.NaN;
                    }

                    y[i] = (double.IsInfinity(val) || double.IsNaN(val)) ? double.NaN : val;
                }

                var area = Graphs.ChartAreas[0];
                area.AxisX.Minimum = Xmin;
                area.AxisX.Maximum = Xmax;
                area.AxisY.Minimum = Ymin;
                area.AxisY.Maximum = Ymax;
                area.AxisX.Interval = 1;
                area.AxisY.Interval = 1;
                area.AxisX.Crossing = (Xmin <= 0 && Xmax >= 0) ? 0 : double.NaN;
                area.AxisY.Crossing = (Ymin <= 0 && Ymax >= 0) ? 0 : double.NaN;

                Graphs.Series[0].Points.DataBindXY(x, y);
                Graphs.Series[0].ChartType = SeriesChartType.Line;

                var series = Graphs.Series[0];
                series.ChartType = SeriesChartType.Spline;
                series.Color = Color.Blue;
                series.BorderWidth = 3;
                series.MarkerStyle = MarkerStyle.None;

                series.Points.DataBindXY(x, y);
                area.AxisX.MajorGrid.LineColor = Color.LightGray;
                area.AxisX.MajorGrid.LineWidth = 1;
                area.AxisY.MajorGrid.LineColor = Color.LightGray;
                area.AxisY.MajorGrid.LineWidth = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка построения графика", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void калькуляторToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("calc.exe");
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text, CultureInfo.InvariantCulture);
                double b = double.Parse(txtB.Text, CultureInfo.InvariantCulture);
                double eps = double.Parse(txtRound.Text, CultureInfo.InvariantCulture);
                string formula = txtFormula.Text.Trim();

                if (a >= b || eps <= 0) throw new ArgumentException("Некорректные границы или точность");

                Expression expr = new Expression(formula, EvaluateOptions.IgnoreCase);
                expr.Parameters["xОш"] = 0.0;
                double F(double x) { expr.Parameters["x"] = x; return Convert.ToDouble(expr.Evaluate()); }

                if (F(a) * F(b) >= 0) throw new Exception("Корень не найден (f(a)*f(b) >= 0)");
                double c;
                while (b - a > eps)
                {
                    c = (a + b) / 2;
                    if (F(a) * F(c) <= 0) b = c; else a = c;
                }
                c = (a + b) / 2;

                int decimalPlaces = Math.Max(0, (int)Math.Ceiling(-Math.Log10(eps)));
                double roundedResult = Math.Round(c, decimalPlaces);
                txtRoundResult.Text = roundedResult.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFind1_Click(object sender, EventArgs e)
        {
            try
            {
                string formula = txtFormula.Text.Trim();
                double Xmin = double.Parse(txtXmin.Text, CultureInfo.InvariantCulture);
                double Xmax = double.Parse(txtXmax.Text, CultureInfo.InvariantCulture);
                double step = double.Parse(txtStep.Text, CultureInfo.InvariantCulture);

                Expression expr = new Expression(formula, EvaluateOptions.IgnoreCase);
                expr.Parameters["x"] = 0.0;
                double F(double x) { expr.Parameters["x"] = x; return Convert.ToDouble(expr.Evaluate()); }

                txtInterval1.Text = txtInterval2.Text = txtInterval3.Text = "";

                var intervals = new List<string>();
                double x1 = Xmin;
                double f1 = F(x1);

                while (x1 < Xmax && intervals.Count < 3)
                {
                    double x2 = Math.Min(x1 + step, Xmax);
                    double f2 = F(x2);

                    if (f1 * f2 < 0) 
                    {
                        intervals.Add($"[{x1};{x2}]");
                    }

                    x1 = x2;
                    f1 = f2;
                }
                if (intervals.Count > 0) txtInterval1.Text = intervals[0];
                if (intervals.Count > 1) txtInterval2.Text = intervals[1];
                if (intervals.Count > 2) txtInterval3.Text = intervals[2];

                if (intervals.Count == 0)
                    MessageBox.Show("Корней не найдено.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void описаниеМетодаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Метод бисекции (метод деления отрезка пополам) — это численный метод для приближённого нахождения корня непрерывной функции на заданном интервале. \nВ основе процесса лежит итерационный процесс: \n1. Задать начальный интервал [a, b], в котором f(a) · f(b) < 0. \n2. Вычислить среднюю точку интервала: c = (a + b)/2. \n3. Проверить значение функции в средней точке: если f(c) = 0 или длина интервала [a, b] меньше заданной точности, то c — корень. \n4. Выбрать новый интервал: если f(a) · f(c) < 0, то корень находится в интервале [a, c], в противном случае — в интервале [c, b]. \n5. Повторять шаги 2–4, пока не будет достигнута необходимая точность", "Описание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void справкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Pow - возведение в квадрат. \nSqrt - корень. \nExp - экспонента. \nLog - логарифм. \nSin - синус. \nCos - косинус. \nTag - тангенс.", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

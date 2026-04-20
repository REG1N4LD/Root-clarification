using NCalc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Root_clarification
{
    public partial class NewtonMetod : Form
    {
        public NewtonMetod()
        {
            InitializeComponent();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text, CultureInfo.InvariantCulture);
                double b = double.Parse(txtB.Text, CultureInfo.InvariantCulture);
                double eps = double.Parse(txtRound.Text, CultureInfo.InvariantCulture);
                string formula = txtFormula.Text.Trim();

                double x = (a + b) / 2.0;

                Expression expr = new Expression(formula, EvaluateOptions.IgnoreCase);
                expr.Parameters["x"] = 0.0;
                double F(double v) { expr.Parameters["x"] = v; return Convert.ToDouble(expr.Evaluate()); }

                double h = 1e-6;
                double dF(double v) => (F(v + h) - F(v - h)) / (2 * h);

                for (int i = 0; i < 1000; i++)
                {
                    double fx = F(x);
                    double dfx = dF(x);
                    if (Math.Abs(dfx) < 1e-12) throw new Exception("Производная близка к нулю.");
                    double xNew = x - fx / dfx;
                    if (Math.Abs(xNew - x) < eps) { x = xNew; break; }
                    x = xNew;
                }

                int digits = Math.Max(0, (int)Math.Ceiling(-Math.Log10(eps)));
                txtRoundResult.Text = Math.Round(x, digits).ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void описаниеМетодаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Метод касательных (метод Ньютона) — итерационный метод для приближённого нахождения корней (нулей) функции. Он основан на последовательном улучшении приближений за счёт использования касательных к графику функции. \nАлгоритм: \n1. Записать уравнение в виде f(x) = 0. \n2. Выбрать начальное приближение x0 из условия, что f(x0) · f''(x0) > 0. \n3. Вычислить следующее приближение по итерационной формуле. \n4. Повторять процесс до достижения заданной точности.", "Описание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

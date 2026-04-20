using System;

namespace Root_clarification
{
    partial class BisectionMetod
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFormula = new System.Windows.Forms.TextBox();
            this.Graphs = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.txtA = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRound = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRoundResult = new System.Windows.Forms.TextBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.txtXmax = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtXmin = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtYmax = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtYmin = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtStep = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnPlot = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.менюВыбораToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.методНьютонаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.одиночноToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.параллельноToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.калькуляторToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.описаниеМетодаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtInterval1 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtInterval2 = new System.Windows.Forms.TextBox();
            this.txtInterval3 = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Graphs)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(12, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Функция:";
            // 
            // txtFormula
            // 
            this.txtFormula.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtFormula.Location = new System.Drawing.Point(113, 35);
            this.txtFormula.Multiline = true;
            this.txtFormula.Name = "txtFormula";
            this.txtFormula.Size = new System.Drawing.Size(236, 24);
            this.txtFormula.TabIndex = 1;
            this.txtFormula.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Graphs
            // 
            this.Graphs.BackSecondaryColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            this.Graphs.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.Graphs.Legends.Add(legend1);
            this.Graphs.Location = new System.Drawing.Point(372, 38);
            this.Graphs.Name = "Graphs";
            this.Graphs.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SemiTransparent;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.EmptyPointStyle.BorderWidth = 5;
            series1.LabelForeColor = System.Drawing.Color.DarkGray;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.Graphs.Series.Add(series1);
            this.Graphs.Size = new System.Drawing.Size(500, 500);
            this.Graphs.TabIndex = 2;
            this.Graphs.Text = "chart1";
            this.Graphs.Click += new System.EventHandler(this.Graphs_Click);
            // 
            // txtA
            // 
            this.txtA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtA.Location = new System.Drawing.Point(201, 369);
            this.txtA.Multiline = true;
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(148, 24);
            this.txtA.TabIndex = 4;
            this.txtA.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(12, 369);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(183, 24);
            this.label2.TabIndex = 3;
            this.label2.Text = "Начало отрезка (a):";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtB
            // 
            this.txtB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtB.Location = new System.Drawing.Point(202, 415);
            this.txtB.Multiline = true;
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(147, 24);
            this.txtB.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(12, 415);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(176, 24);
            this.label3.TabIndex = 5;
            this.label3.Text = "Конец отрезка (b):";
            // 
            // txtRound
            // 
            this.txtRound.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtRound.Location = new System.Drawing.Point(219, 461);
            this.txtRound.Multiline = true;
            this.txtRound.Name = "txtRound";
            this.txtRound.Size = new System.Drawing.Size(129, 24);
            this.txtRound.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(11, 461);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(208, 24);
            this.label4.TabIndex = 7;
            this.label4.Text = "Точность округления:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(12, 503);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(215, 24);
            this.label5.TabIndex = 9;
            this.label5.Text = "Результат округления:";
            // 
            // txtRoundResult
            // 
            this.txtRoundResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtRoundResult.Location = new System.Drawing.Point(12, 537);
            this.txtRoundResult.Multiline = true;
            this.txtRoundResult.Name = "txtRoundResult";
            this.txtRoundResult.ReadOnly = true;
            this.txtRoundResult.Size = new System.Drawing.Size(337, 24);
            this.txtRoundResult.TabIndex = 10;
            // 
            // btnCalc
            // 
            this.btnCalc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCalc.Location = new System.Drawing.Point(105, 571);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(161, 28);
            this.btnCalc.TabIndex = 11;
            this.btnCalc.Text = "Уточнить корень";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // txtXmax
            // 
            this.txtXmax.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtXmax.Location = new System.Drawing.Point(78, 114);
            this.txtXmax.Multiline = true;
            this.txtXmax.Name = "txtXmax";
            this.txtXmax.Size = new System.Drawing.Size(86, 24);
            this.txtXmax.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(12, 111);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 24);
            this.label6.TabIndex = 14;
            this.label6.Text = "Xmax:";
            // 
            // txtXmin
            // 
            this.txtXmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtXmin.Location = new System.Drawing.Point(78, 72);
            this.txtXmin.Multiline = true;
            this.txtXmin.Name = "txtXmin";
            this.txtXmin.Size = new System.Drawing.Size(86, 24);
            this.txtXmin.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(12, 72);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 24);
            this.label7.TabIndex = 12;
            this.label7.Text = "Xmin:";
            // 
            // txtYmax
            // 
            this.txtYmax.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtYmax.Location = new System.Drawing.Point(263, 117);
            this.txtYmax.Multiline = true;
            this.txtYmax.Name = "txtYmax";
            this.txtYmax.Size = new System.Drawing.Size(86, 24);
            this.txtYmax.TabIndex = 19;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(198, 114);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 24);
            this.label8.TabIndex = 18;
            this.label8.Text = "Ymax:";
            // 
            // txtYmin
            // 
            this.txtYmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtYmin.Location = new System.Drawing.Point(263, 75);
            this.txtYmin.Multiline = true;
            this.txtYmin.Name = "txtYmin";
            this.txtYmin.Size = new System.Drawing.Size(86, 24);
            this.txtYmin.TabIndex = 17;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(197, 72);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 24);
            this.label9.TabIndex = 16;
            this.label9.Text = "Ymin:";
            // 
            // txtStep
            // 
            this.txtStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtStep.Location = new System.Drawing.Point(175, 163);
            this.txtStep.Multiline = true;
            this.txtStep.Name = "txtStep";
            this.txtStep.Size = new System.Drawing.Size(86, 24);
            this.txtStep.TabIndex = 21;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label10.Location = new System.Drawing.Point(109, 160);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(48, 24);
            this.label10.TabIndex = 20;
            this.label10.Text = "Шаг:";
            // 
            // btnPlot
            // 
            this.btnPlot.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPlot.Location = new System.Drawing.Point(105, 208);
            this.btnPlot.Name = "btnPlot";
            this.btnPlot.Size = new System.Drawing.Size(161, 28);
            this.btnPlot.TabIndex = 22;
            this.btnPlot.Text = "Построить график";
            this.btnPlot.UseVisualStyleBackColor = true;
            this.btnPlot.Click += new System.EventHandler(this.btnPlot_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.менюВыбораToolStripMenuItem,
            this.оПрограммеToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(884, 24);
            this.menuStrip1.TabIndex = 23;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // менюВыбораToolStripMenuItem
            // 
            this.менюВыбораToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.методНьютонаToolStripMenuItem,
            this.калькуляторToolStripMenuItem,
            this.выходToolStripMenuItem});
            this.менюВыбораToolStripMenuItem.Name = "менюВыбораToolStripMenuItem";
            this.менюВыбораToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.менюВыбораToolStripMenuItem.Text = "Меню";
            // 
            // методНьютонаToolStripMenuItem
            // 
            this.методНьютонаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.одиночноToolStripMenuItem,
            this.параллельноToolStripMenuItem});
            this.методНьютонаToolStripMenuItem.Name = "методНьютонаToolStripMenuItem";
            this.методНьютонаToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.методНьютонаToolStripMenuItem.Text = "Метод Ньютона";
            this.методНьютонаToolStripMenuItem.Click += new System.EventHandler(this.методНьютонаToolStripMenuItem_Click);
            // 
            // одиночноToolStripMenuItem
            // 
            this.одиночноToolStripMenuItem.Name = "одиночноToolStripMenuItem";
            this.одиночноToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.одиночноToolStripMenuItem.Text = "Одиночно";
            this.одиночноToolStripMenuItem.Click += new System.EventHandler(this.одиночноToolStripMenuItem_Click);
            // 
            // параллельноToolStripMenuItem
            // 
            this.параллельноToolStripMenuItem.Name = "параллельноToolStripMenuItem";
            this.параллельноToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.параллельноToolStripMenuItem.Text = "Параллельно";
            this.параллельноToolStripMenuItem.Click += new System.EventHandler(this.параллельноToolStripMenuItem_Click);
            // 
            // калькуляторToolStripMenuItem
            // 
            this.калькуляторToolStripMenuItem.Name = "калькуляторToolStripMenuItem";
            this.калькуляторToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.калькуляторToolStripMenuItem.Text = "Калькулятор";
            this.калькуляторToolStripMenuItem.Click += new System.EventHandler(this.калькуляторToolStripMenuItem_Click);
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // оПрограммеToolStripMenuItem
            // 
            this.оПрограммеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.описаниеМетодаToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(94, 20);
            this.оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // описаниеМетодаToolStripMenuItem
            // 
            this.описаниеМетодаToolStripMenuItem.Name = "описаниеМетодаToolStripMenuItem";
            this.описаниеМетодаToolStripMenuItem.Size = new System.Drawing.Size(171, 22);
            this.описаниеМетодаToolStripMenuItem.Text = "Описание метода";
            this.описаниеМетодаToolStripMenuItem.Click += new System.EventHandler(this.описаниеМетодаToolStripMenuItem_Click);
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(171, 22);
            this.справкаToolStripMenuItem.Text = "Справка";
            this.справкаToolStripMenuItem.Click += new System.EventHandler(this.справкаToolStripMenuItem_Click);
            // 
            // txtInterval1
            // 
            this.txtInterval1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtInterval1.Location = new System.Drawing.Point(11, 286);
            this.txtInterval1.Multiline = true;
            this.txtInterval1.Name = "txtInterval1";
            this.txtInterval1.ReadOnly = true;
            this.txtInterval1.Size = new System.Drawing.Size(86, 24);
            this.txtInterval1.TabIndex = 25;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label11.Location = new System.Drawing.Point(9, 249);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(127, 24);
            this.label11.TabIndex = 24;
            this.label11.Text = "Промежутки:";
            // 
            // txtInterval2
            // 
            this.txtInterval2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtInterval2.Location = new System.Drawing.Point(141, 286);
            this.txtInterval2.Multiline = true;
            this.txtInterval2.Name = "txtInterval2";
            this.txtInterval2.ReadOnly = true;
            this.txtInterval2.Size = new System.Drawing.Size(86, 24);
            this.txtInterval2.TabIndex = 26;
            // 
            // txtInterval3
            // 
            this.txtInterval3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtInterval3.Location = new System.Drawing.Point(263, 286);
            this.txtInterval3.Multiline = true;
            this.txtInterval3.Name = "txtInterval3";
            this.txtInterval3.ReadOnly = true;
            this.txtInterval3.Size = new System.Drawing.Size(86, 24);
            this.txtInterval3.TabIndex = 27;
            // 
            // btnFind
            // 
            this.btnFind.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnFind.Location = new System.Drawing.Point(105, 321);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(161, 28);
            this.btnFind.TabIndex = 28;
            this.btnFind.Text = "Найти промежутки";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind1_Click);
            // 
            // BisectionMetod
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(884, 611);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.txtInterval3);
            this.Controls.Add(this.txtInterval2);
            this.Controls.Add(this.txtInterval1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnPlot);
            this.Controls.Add(this.txtStep);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtYmax);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtYmin);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtXmax);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtXmin);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.txtRoundResult);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtRound);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Graphs);
            this.Controls.Add(this.txtFormula);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "BisectionMetod";
            this.Text = "Метод бисекции";
            ((System.ComponentModel.ISupportInitialize)(this.Graphs)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnFind2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {

        }

        private void Graphs_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnPlot1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnPlot2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void методНьютонаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFormula;
        private System.Windows.Forms.DataVisualization.Charting.Chart Graphs;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRound;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRoundResult;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.TextBox txtXmax;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtXmin;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtYmax;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtYmin;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtStep;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnPlot;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem менюВыбораToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem методНьютонаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem одиночноToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem параллельноToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem калькуляторToolStripMenuItem;
        private System.Windows.Forms.TextBox txtInterval1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtInterval2;
        private System.Windows.Forms.TextBox txtInterval3;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.ToolStripMenuItem оПрограммеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem описаниеМетодаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
    }
}


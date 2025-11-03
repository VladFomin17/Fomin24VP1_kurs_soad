namespace Fomin24VP1_kurs_soad
{
    partial class SortingForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.arraySize = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.unorderedRadio = new System.Windows.Forms.RadioButton();
            this.orderedRadio = new System.Windows.Forms.RadioButton();
            this.partiallyOrderedRadio = new System.Windows.Forms.RadioButton();
            this.reversOrderedRadio = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.orderPercentage = new System.Windows.Forms.NumericUpDown();
            this.sortButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chartSort = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dataGridSorts = new System.Windows.Forms.DataGridView();
            this.SortType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.arraySize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderPercentage)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSorts)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(86, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Панель управления";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(512, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Результаты работы программы";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(29, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Размерность массива";
            // 
            // arraySize
            // 
            this.arraySize.Location = new System.Drawing.Point(33, 78);
            this.arraySize.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.arraySize.Name = "arraySize";
            this.arraySize.Size = new System.Drawing.Size(148, 22);
            this.arraySize.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Тип массива";
            // 
            // unorderedRadio
            // 
            this.unorderedRadio.AutoSize = true;
            this.unorderedRadio.Location = new System.Drawing.Point(32, 157);
            this.unorderedRadio.Name = "unorderedRadio";
            this.unorderedRadio.Size = new System.Drawing.Size(150, 20);
            this.unorderedRadio.TabIndex = 5;
            this.unorderedRadio.TabStop = true;
            this.unorderedRadio.Text = "Неупорядоченный";
            this.unorderedRadio.UseVisualStyleBackColor = true;
            // 
            // orderedRadio
            // 
            this.orderedRadio.AutoSize = true;
            this.orderedRadio.Location = new System.Drawing.Point(32, 183);
            this.orderedRadio.Name = "orderedRadio";
            this.orderedRadio.Size = new System.Drawing.Size(133, 20);
            this.orderedRadio.TabIndex = 6;
            this.orderedRadio.TabStop = true;
            this.orderedRadio.Text = "Упорядоченный";
            this.orderedRadio.UseVisualStyleBackColor = true;
            // 
            // partiallyOrderedRadio
            // 
            this.partiallyOrderedRadio.AutoSize = true;
            this.partiallyOrderedRadio.Location = new System.Drawing.Point(32, 235);
            this.partiallyOrderedRadio.Name = "partiallyOrderedRadio";
            this.partiallyOrderedRadio.Size = new System.Drawing.Size(198, 20);
            this.partiallyOrderedRadio.TabIndex = 7;
            this.partiallyOrderedRadio.TabStop = true;
            this.partiallyOrderedRadio.Text = "Частично упорядоченный";
            this.partiallyOrderedRadio.UseVisualStyleBackColor = true;
            // 
            // reversOrderedRadio
            // 
            this.reversOrderedRadio.AutoSize = true;
            this.reversOrderedRadio.Location = new System.Drawing.Point(32, 209);
            this.reversOrderedRadio.Name = "reversOrderedRadio";
            this.reversOrderedRadio.Size = new System.Drawing.Size(268, 20);
            this.reversOrderedRadio.TabIndex = 8;
            this.reversOrderedRadio.TabStop = true;
            this.reversOrderedRadio.Text = "Упорядоченный в обратном порядке";
            this.reversOrderedRadio.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(36, 265);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(184, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Процент упорядоченности";
            // 
            // orderPercentage
            // 
            this.orderPercentage.Location = new System.Drawing.Point(34, 291);
            this.orderPercentage.Name = "orderPercentage";
            this.orderPercentage.Size = new System.Drawing.Size(85, 22);
            this.orderPercentage.TabIndex = 10;
            // 
            // sortButton
            // 
            this.sortButton.Location = new System.Drawing.Point(36, 340);
            this.sortButton.Name = "sortButton";
            this.sortButton.Size = new System.Drawing.Size(263, 55);
            this.sortButton.TabIndex = 11;
            this.sortButton.Text = "Сортировать";
            this.sortButton.UseVisualStyleBackColor = true;
            this.sortButton.Click += new System.EventHandler(this.onSortClick);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(35, 423);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(264, 48);
            this.exitButton.TabIndex = 12;
            this.exitButton.Text = "Выйти";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.onCloseClick);
            // 
            // panel1
            // 
            this.panel1.AutoSize = true;
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.chartSort);
            this.panel1.Location = new System.Drawing.Point(325, 48);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(603, 462);
            this.panel1.TabIndex = 13;
            // 
            // chartSort
            // 
            chartArea2.AxisX.Interval = 10D;
            chartArea2.AxisX.LabelStyle.Format = "0 \'%\'";
            chartArea2.AxisX.Maximum = 100D;
            chartArea2.AxisX.Minimum = 0D;
            chartArea2.AxisY.Title = "Время сортировки";
            chartArea2.Name = "ChartArea1";
            this.chartSort.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartSort.Legends.Add(legend2);
            this.chartSort.Location = new System.Drawing.Point(-1, -1);
            this.chartSort.Name = "chartSort";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Color = System.Drawing.Color.Blue;
            series4.Legend = "Legend1";
            series4.LegendText = "Пирамидальная";
            series4.Name = "heapSort";
            series5.ChartArea = "ChartArea1";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series5.Color = System.Drawing.Color.Red;
            series5.Legend = "Legend1";
            series5.LegendText = "Методом Шелла";
            series5.Name = "shellSort";
            series6.ChartArea = "ChartArea1";
            series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series6.Color = System.Drawing.Color.Yellow;
            series6.Legend = "Legend1";
            series6.LegendText = "Быстрая";
            series6.Name = "quickSort";
            this.chartSort.Series.Add(series4);
            this.chartSort.Series.Add(series5);
            this.chartSort.Series.Add(series6);
            this.chartSort.Size = new System.Drawing.Size(599, 261);
            this.chartSort.TabIndex = 0;
            this.chartSort.Text = "chart1";
            // 
            // dataGridSorts
            // 
            this.dataGridSorts.AllowUserToAddRows = false;
            this.dataGridSorts.AllowUserToDeleteRows = false;
            this.dataGridSorts.AllowUserToResizeColumns = false;
            this.dataGridSorts.AllowUserToResizeRows = false;
            this.dataGridSorts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridSorts.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridSorts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridSorts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridSorts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SortType,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column10});
            this.dataGridSorts.Location = new System.Drawing.Point(324, 340);
            this.dataGridSorts.Name = "dataGridSorts";
            this.dataGridSorts.ReadOnly = true;
            this.dataGridSorts.RowHeadersVisible = false;
            this.dataGridSorts.RowHeadersWidth = 51;
            this.dataGridSorts.RowTemplate.Height = 24;
            this.dataGridSorts.Size = new System.Drawing.Size(604, 169);
            this.dataGridSorts.TabIndex = 14;
            // 
            // SortType
            // 
            this.SortType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.SortType.HeaderText = "Тип сортировки";
            this.SortType.MinimumWidth = 6;
            this.SortType.Name = "SortType";
            this.SortType.ReadOnly = true;
            this.SortType.Width = 129;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "10%";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "20%";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "30%";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "40%";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "50%";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "60%";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "70%";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "80%";
            this.Column8.MinimumWidth = 6;
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "90%";
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // Column10
            // 
            this.Column10.HeaderText = "100%";
            this.Column10.MinimumWidth = 6;
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            // 
            // SortingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(942, 537);
            this.Controls.Add(this.dataGridSorts);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.sortButton);
            this.Controls.Add(this.orderPercentage);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.reversOrderedRadio);
            this.Controls.Add(this.partiallyOrderedRadio);
            this.Controls.Add(this.orderedRadio);
            this.Controls.Add(this.unorderedRadio);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.arraySize);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "SortingForm";
            this.Text = "Фомин 24ВП1";
            this.Load += new System.EventHandler(this.onLoad);
            ((System.ComponentModel.ISupportInitialize)(this.arraySize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderPercentage)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSorts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown arraySize;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton unorderedRadio;
        private System.Windows.Forms.RadioButton orderedRadio;
        private System.Windows.Forms.RadioButton partiallyOrderedRadio;
        private System.Windows.Forms.RadioButton reversOrderedRadio;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown orderPercentage;
        private System.Windows.Forms.Button sortButton;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSort;
        private System.Windows.Forms.DataGridView dataGridSorts;
        private System.Windows.Forms.DataGridViewTextBoxColumn SortType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
    }
}


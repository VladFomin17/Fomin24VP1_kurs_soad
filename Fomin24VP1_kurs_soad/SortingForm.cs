using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Fomin24VP1_kurs_soad
{
    public partial class SortingForm : Form
    {
        public SortingForm()
        {
            InitializeComponent();
        }

        private void onLoad(object sender, EventArgs e)
        {
            foreach (var s in chartSort.Series)
            {
                s.ChartType = SeriesChartType.Spline; 
                s.BorderWidth = 2; 

                // Цвет задаем через обычный switch
                switch (s.Name)
                {
                    case "heapSort":
                        s.Color = Color.Red;
                        break;
                    case "shellSort":
                        s.Color = Color.Blue;
                        break;
                    case "quickSort":
                        s.Color = Color.Green;
                        break;
                    default:
                        s.Color = Color.Black;
                        break;
                }
            }

            dataGridSorts.Rows.Clear();
            dataGridSorts.Rows.Add("Пирамидальная");
            dataGridSorts.Rows.Add("Метод Шелла");
            dataGridSorts.Rows.Add("Быстрая");

            chartSort.ChartAreas[0].RecalculateAxesScale();
            chartSort.Invalidate();
        }

        private void onSortClick(object sender, EventArgs e)
        {
            if (chartSort.ChartAreas.Count == 0)
                chartSort.ChartAreas.Add("ChartArea1");
            var areaName = chartSort.ChartAreas[0].Name;

            // Создадим / переиспользуем серии и настроим их
            chartSort.Series.Clear();

            var sHeap = chartSort.Series.Add("heapSort");
            sHeap.LegendText = "Пирамидальная";
            sHeap.ChartArea = areaName;
            sHeap.ChartType = SeriesChartType.Spline;
            sHeap.BorderWidth = 3;
            sHeap.Color = Color.Red;
            sHeap.IsXValueIndexed = false;

            var sShell = chartSort.Series.Add("shellSort");
            sShell.LegendText = "Метод Шелла";
            sShell.ChartArea = areaName;
            sShell.ChartType = SeriesChartType.Spline;
            sShell.BorderWidth = 3;
            sShell.Color = Color.Blue;
            sShell.IsXValueIndexed = false;

            var sQuick = chartSort.Series.Add("quickSort");
            sQuick.LegendText = "Быстрая";
            sQuick.ChartArea = areaName;
            sQuick.ChartType = SeriesChartType.Spline;
            sQuick.BorderWidth = 3;
            sQuick.Color = Color.Green;
            sQuick.IsXValueIndexed = false;

            chartSort.ChartAreas[0].AxisX.Minimum = 0;
            chartSort.ChartAreas[0].AxisX.Maximum = Double.NaN;
            chartSort.ChartAreas[0].AxisY.Minimum = 0;
            chartSort.ChartAreas[0].AxisY.Maximum = Double.NaN;
            chartSort.ChartAreas[0].RecalculateAxesScale();
            chartSort.Refresh();
            // Получаем размер массива
            
            int n = (int)arraySize.Value;
            if (n <= 0)
            {
                MessageBox.Show($"Размер массива должен быть больше 0");
                return;
            }
            int[] array;

            // Проверяем выбранный тип упорядоченности
            if (unorderedRadio.Checked) array = ArrayGenerator.generateRandom(n);
            else if (orderedRadio.Checked) array = ArrayGenerator.generateOrdered(n);
            else if (reversOrderedRadio.Checked) array = ArrayGenerator.generateReverseOrdered(n);
            else if (partiallyOrderedRadio.Checked)
            {
                if (orderPercentage.Value != 0) array = ArrayGenerator.generatePartiallyOrdered(n, 50);
                else 
                { 
                    MessageBox.Show($"Процент упорядоченности должен быть больше 0");
                    return;
                }
            }
            else 
            {
                MessageBox.Show($"Не выбран тип массива");
                return;
            }


            // Основной цикл: для каждых 10% измеряем все три алгоритма
            for (int i = 0; i < 10; i++)
            {
                int size = array.Length / 10 * (i + 1);
                int[] subArray = array.Take(size).ToArray();

                // --- Пирамидальная сортировка ---
                int startTime0 = Environment.TickCount;
                Sorter.sortHeap((int[])subArray.Clone());
                int time0 = Environment.TickCount - startTime0;
                chartSort.Series["heapSort"].Points.AddXY(size, time0);
                dataGridSorts.Rows[0].Cells[i + 1].Value = time0.ToString();

                // --- Сортировка Шелла ---
                int startTime1 = Environment.TickCount;
                Sorter.sortShell((int[])subArray.Clone());
                int time1 = Environment.TickCount - startTime1;
                chartSort.Series["shellSort"].Points.AddXY(size, time1);
                dataGridSorts.Rows[1].Cells[i + 1].Value = time1.ToString();

                // --- Быстрая сортировка ---
                int startTime2 = Environment.TickCount;
                Sorter.sortQuick((int[])subArray.Clone());
                int time2 = Environment.TickCount - startTime2;
                chartSort.Series["quickSort"].Points.AddXY(size, time2);
                dataGridSorts.Rows[2].Cells[i + 1].Value = time2.ToString();
            }

            chartSort.ChartAreas[0].AxisX.CustomLabels.Clear();
            for (int i = 1; i <= 10; i++)
            {
                double value = array.Length / 10 * i;
                chartSort.ChartAreas[0].AxisX.CustomLabels.Add(value - array.Length / 20, value + array.Length / 20, (i * 10).ToString() + "%");
            }

            chartSort.ChartAreas[0].RecalculateAxesScale();
            chartSort.Update();
            chartSort.Invalidate();
        }

        private void onCloseClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}

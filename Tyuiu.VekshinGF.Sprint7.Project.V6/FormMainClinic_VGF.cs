using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.VekshinGF.Sprint7.Project.V6.Lib;

namespace Tyuiu.VekshinGF.Sprint7.Project.V6
{
    public partial class FormMainClinic_VGF : Form
    {
        private DataService ds = new DataService();
        private string[,] allData = new string[0, 11];
        private bool isUpdatingGrid = false;

        public FormMainClinic_VGF()
        {
            InitializeComponent();
            SetupGridHeaders_VGF();
            comboBoxSort_VGF.SelectedIndex = 0;
        }

        private void SetupGridHeaders_VGF()
        {
            string[] headers = new string[]
            {
                "№", "ФИО пациента", "Дата рождения", "ФИО врача", "Должность",
                "Специализация", "Диагноз", "Амбулаторно", "Дни нетруд.", "Дисп. учет", "Примечание"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                dataGridViewPatients_VGF.Columns[i].HeaderText = headers[i];
            }
        }

        private void RefreshView_VGF()
        {
            isUpdatingGrid = true;
            dataGridViewPatients_VGF.Rows.Clear();

            string query = textBoxSearch_VGF.Text.Trim().ToLower();
            bool onlyDisp = checkBoxDispensary_VGF.Checked;

            List<string[]> filteredRows = new List<string[]>();
            for (int i = 0; i < allData.GetLength(0); i++)
            {
                if (onlyDisp && allData[i, 9].Trim().ToLower() != "да")
                {
                    continue;
                }

                if (query != "")
                {
                    bool found = allData[i, 1].ToLower().Contains(query) ||
                                 allData[i, 3].ToLower().Contains(query) ||
                                 allData[i, 6].ToLower().Contains(query);
                    if (!found) continue;
                }

                string[] row = new string[11];
                for (int j = 0; j < 11; j++) row[j] = allData[i, j];
                filteredRows.Add(row);
            }

            if (comboBoxSort_VGF.SelectedIndex == 1)
            {
                filteredRows.Sort((a, b) => string.Compare(a[1], b[1]));
            }
            else if (comboBoxSort_VGF.SelectedIndex == 2)
            {
                filteredRows.Sort((a, b) => string.Compare(a[6], b[6]));
            }
            else if (comboBoxSort_VGF.SelectedIndex == 3)
            {
                filteredRows.Sort((a, b) =>
                {
                    int d1 = 0, d2 = 0;
                    int.TryParse(a[8], out d1);
                    int.TryParse(b[8], out d2);
                    return d2.CompareTo(d1);
                });
            }

            string[,] viewMatrix = new string[filteredRows.Count, 11];
            for (int i = 0; i < filteredRows.Count; i++)
            {
                dataGridViewPatients_VGF.Rows.Add(filteredRows[i]);
                for (int j = 0; j < 11; j++)
                {
                    viewMatrix[i, j] = filteredRows[i][j];
                }
            }

            labelCount_VGF.Text = "Записей: " + ds.GetCount(viewMatrix);
            labelSum_VGF.Text = "Сумма дней: " + ds.GetSumDays(viewMatrix);
            labelAvg_VGF.Text = "Среднее: " + ds.GetAvgDays(viewMatrix);
            labelMinMax_VGF.Text = "Мин / Макс: " + ds.GetMinDays(viewMatrix) + " / " + ds.GetMaxDays(viewMatrix);

            chartDiagnosis_VGF.Series.Clear();
            if (viewMatrix.GetLength(0) == 0)
            {
                isUpdatingGrid = false;
                return;
            }

            chartDiagnosis_VGF.ChartAreas[0].AxisX.Interval = 1;
            chartDiagnosis_VGF.ChartAreas[0].AxisY.Interval = 1;
            chartDiagnosis_VGF.ChartAreas[0].AxisX.IsMarginVisible = true;

            Series series = new Series("Пациенты");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.IsXValueIndexed = true;

            Dictionary<string, int> diagCounts = new Dictionary<string, int>();
            for (int i = 0; i < viewMatrix.GetLength(0); i++)
            {
                string diag = viewMatrix[i, 6];
                if (string.IsNullOrWhiteSpace(diag)) continue;

                if (diagCounts.ContainsKey(diag))
                    diagCounts[diag]++;
                else
                    diagCounts[diag] = 1;
            }

            foreach (var item in diagCounts)
            {
                series.Points.AddXY(item.Key, item.Value);
            }

            chartDiagnosis_VGF.Series.Add(series);
            chartDiagnosis_VGF.ChartAreas[0].RecalculateAxesScale();

            isUpdatingGrid = false;
        }

        private void buttonOpen_VGF_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "CSV файлы (*.csv)|*.csv";
            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    allData = ds.LoadFromFileData(openDialog.FileName);
                    RefreshView_VGF();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonSave_VGF_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV файлы (*.csv)|*.csv";
            saveDialog.FileName = "Clinic.csv";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<string> lines = new List<string>();
                    lines.Add("Номер;ФИО пациента;Дата рождения;ФИО врача;Должность;Специализация;Диагноз;Амбулаторно;Дни нетрудоспособности;Диспансерный учет;Примечание");

                    for (int i = 0; i < allData.GetLength(0); i++)
                    {
                        string[] row = new string[11];
                        for (int j = 0; j < 11; j++) row[j] = allData[i, j];
                        lines.Add(string.Join(";", row));
                    }

                    File.WriteAllLines(saveDialog.FileName, lines, Encoding.UTF8);
                    MessageBox.Show("Файл успешно сохранен!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonAddRow_VGF_Click(object sender, EventArgs e)
        {
            int oldRows = allData.GetLength(0);
            string[,] newData = new string[oldRows + 1, 11];

            for (int i = 0; i < oldRows; i++)
            {
                for (int j = 0; j < 11; j++) newData[i, j] = allData[i, j];
            }

            newData[oldRows, 0] = (oldRows + 1).ToString();
            newData[oldRows, 1] = "Новый пациент";
            newData[oldRows, 2] = "01.01.1990";
            newData[oldRows, 3] = "Врач";
            newData[oldRows, 4] = "Терапевт";
            newData[oldRows, 5] = "Терапия";
            newData[oldRows, 6] = "ОРВИ";
            newData[oldRows, 7] = "Да";
            newData[oldRows, 8] = "5";
            newData[oldRows, 9] = "Нет";
            newData[oldRows, 10] = "-";

            allData = newData;
            RefreshView_VGF();
        }

        private void buttonDeleteRow_VGF_Click(object sender, EventArgs e)
        {
            if (dataGridViewPatients_VGF.CurrentRow == null) return;

            string idToDelete = dataGridViewPatients_VGF.CurrentRow.Cells[0].Value?.ToString();
            int oldRows = allData.GetLength(0);
            if (oldRows == 0) return;

            List<string[]> remaining = new List<string[]>();
            for (int i = 0; i < oldRows; i++)
            {
                if (allData[i, 0] != idToDelete)
                {
                    string[] row = new string[11];
                    for (int j = 0; j < 11; j++) row[j] = allData[i, j];
                    remaining.Add(row);
                }
            }

            allData = new string[remaining.Count, 11];
            for (int i = 0; i < remaining.Count; i++)
            {
                for (int j = 0; j < 11; j++) allData[i, j] = remaining[i][j];
            }

            RefreshView_VGF();
        }

        private void dataGridViewPatients_VGF_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (isUpdatingGrid || e.RowIndex < 0) return;

            string editedId = dataGridViewPatients_VGF.Rows[e.RowIndex].Cells[0].Value?.ToString();
            for (int i = 0; i < allData.GetLength(0); i++)
            {
                if (allData[i, 0] == editedId)
                {
                    for (int j = 0; j < 11; j++)
                    {
                        allData[i, j] = dataGridViewPatients_VGF.Rows[e.RowIndex].Cells[j].Value?.ToString() ?? "";
                    }
                    break;
                }
            }
            RefreshView_VGF();
        }

        private void FilterChanged_VGF(object sender, EventArgs e)
        {
            RefreshView_VGF();
        }

        private void menuGuide_VGF_Click(object sender, EventArgs e)
        {
            MessageBox.Show("1. Нажмите «Открыть файл» для загрузки CSV.\n" +
                            "2. Редактировать данные можно прямо в ячейках таблицы.\n" +
                            "3. Кнопки «Добавить строку» и «Удалить строку» изменяют состав записей.\n" +
                            "4. Нажмите «Сохранить файл», чтобы записать изменения в CSV.",
                            "Руководство пользователя", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuAbout_VGF_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Приложение «Поликлиника»\nСпринт 7, Вариант 6\nВыполнил: Векшин Г.Ф.",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void menuExit_VGF_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
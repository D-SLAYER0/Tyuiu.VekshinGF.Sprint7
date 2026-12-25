using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.VekshinGF.Sprint7.Project.V6
{
    partial class FormMainClinic_VGF
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStripMain_VGF;
        private ToolStripMenuItem toolStripMenuItemFile_VGF;
        private ToolStripMenuItem toolStripMenuItemOpen_VGF;
        private ToolStripMenuItem toolStripMenuItemSave_VGF;
        private ToolStripMenuItem toolStripMenuItemExit_VGF;
        private ToolStripMenuItem toolStripMenuItemHelp_VGF;
        private ToolStripMenuItem toolStripMenuItemGuide_VGF;
        private ToolStripMenuItem toolStripMenuItemAbout_VGF;

        private ToolStrip toolStripButtons_VGF;
        private ToolStripButton toolStripButtonOpen_VGF;
        private ToolStripButton toolStripButtonSave_VGF;
        private ToolStripButton toolStripButtonAddRow_VGF;
        private ToolStripButton toolStripButtonDeleteRow_VGF;

        private Panel panelControls_VGF;
        private Label labelSearch_VGF;
        private TextBox textBoxSearch_VGF;
        private Label labelSort_VGF;
        private ComboBox comboBoxSort_VGF;
        private CheckBox checkBoxDispensary_VGF;

        private Label labelCount_VGF;
        private Label labelSum_VGF;
        private Label labelAvg_VGF;
        private Label labelMinMax_VGF;

        private SplitContainer splitContainerMain_VGF;
        private DataGridView dataGridViewPatients_VGF;
        private Chart chartDiagnosis_VGF;
        private ToolTip toolTipInfo_VGF;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            ChartArea chartAreaMain_VGF = new ChartArea();

            this.menuStripMain_VGF = new MenuStrip();
            this.toolStripMenuItemFile_VGF = new ToolStripMenuItem();
            this.toolStripMenuItemOpen_VGF = new ToolStripMenuItem();
            this.toolStripMenuItemSave_VGF = new ToolStripMenuItem();
            this.toolStripMenuItemExit_VGF = new ToolStripMenuItem();
            this.toolStripMenuItemHelp_VGF = new ToolStripMenuItem();
            this.toolStripMenuItemGuide_VGF = new ToolStripMenuItem();
            this.toolStripMenuItemAbout_VGF = new ToolStripMenuItem();

            this.toolStripButtons_VGF = new ToolStrip();
            this.toolStripButtonOpen_VGF = new ToolStripButton();
            this.toolStripButtonSave_VGF = new ToolStripButton();
            this.toolStripButtonAddRow_VGF = new ToolStripButton();
            this.toolStripButtonDeleteRow_VGF = new ToolStripButton();

            this.panelControls_VGF = new Panel();
            this.labelSearch_VGF = new Label();
            this.textBoxSearch_VGF = new TextBox();
            this.labelSort_VGF = new Label();
            this.comboBoxSort_VGF = new ComboBox();
            this.checkBoxDispensary_VGF = new CheckBox();
            this.labelCount_VGF = new Label();
            this.labelSum_VGF = new Label();
            this.labelAvg_VGF = new Label();
            this.labelMinMax_VGF = new Label();

            this.splitContainerMain_VGF = new SplitContainer();
            this.dataGridViewPatients_VGF = new DataGridView();
            this.chartDiagnosis_VGF = new Chart();
            this.toolTipInfo_VGF = new ToolTip(this.components);

            this.menuStripMain_VGF.SuspendLayout();
            this.toolStripButtons_VGF.SuspendLayout();
            this.panelControls_VGF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain_VGF)).BeginInit();
            this.splitContainerMain_VGF.Panel1.SuspendLayout();
            this.splitContainerMain_VGF.Panel2.SuspendLayout();
            this.splitContainerMain_VGF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPatients_VGF)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDiagnosis_VGF)).BeginInit();
            this.SuspendLayout();

            this.menuStripMain_VGF.Items.AddRange(new ToolStripItem[] { this.toolStripMenuItemFile_VGF, this.toolStripMenuItemHelp_VGF });
            this.menuStripMain_VGF.Location = new Point(0, 0);
            this.menuStripMain_VGF.Name = "menuStripMain_VGF";
            this.menuStripMain_VGF.Size = new Size(1184, 24);

            this.toolStripMenuItemFile_VGF.DropDownItems.AddRange(new ToolStripItem[] {
                this.toolStripMenuItemOpen_VGF,
                this.toolStripMenuItemSave_VGF,
                this.toolStripMenuItemExit_VGF
            });
            this.toolStripMenuItemFile_VGF.Name = "toolStripMenuItemFile_VGF";
            this.toolStripMenuItemFile_VGF.Text = "Файл";

            this.toolStripMenuItemOpen_VGF.Name = "toolStripMenuItemOpen_VGF";
            this.toolStripMenuItemOpen_VGF.Text = "Открыть CSV...";
            this.toolStripMenuItemOpen_VGF.Click += this.buttonOpen_VGF_Click;

            this.toolStripMenuItemSave_VGF.Name = "toolStripMenuItemSave_VGF";
            this.toolStripMenuItemSave_VGF.Text = "Сохранить CSV...";
            this.toolStripMenuItemSave_VGF.Click += this.buttonSave_VGF_Click;

            this.toolStripMenuItemExit_VGF.Name = "toolStripMenuItemExit_VGF";
            this.toolStripMenuItemExit_VGF.Text = "Выход";
            this.toolStripMenuItemExit_VGF.Click += this.menuExit_VGF_Click;

            this.toolStripMenuItemHelp_VGF.DropDownItems.AddRange(new ToolStripItem[] {
                this.toolStripMenuItemGuide_VGF,
                this.toolStripMenuItemAbout_VGF
            });
            this.toolStripMenuItemHelp_VGF.Name = "toolStripMenuItemHelp_VGF";
            this.toolStripMenuItemHelp_VGF.Text = "Справка";

            this.toolStripMenuItemGuide_VGF.Name = "toolStripMenuItemGuide_VGF";
            this.toolStripMenuItemGuide_VGF.Text = "Руководство пользователя";
            this.toolStripMenuItemGuide_VGF.Click += this.menuGuide_VGF_Click;

            this.toolStripMenuItemAbout_VGF.Name = "toolStripMenuItemAbout_VGF";
            this.toolStripMenuItemAbout_VGF.Text = "О программе";
            this.toolStripMenuItemAbout_VGF.Click += this.menuAbout_VGF_Click;

            this.toolStripButtons_VGF.Items.AddRange(new ToolStripItem[] {
                this.toolStripButtonOpen_VGF,
                this.toolStripButtonSave_VGF,
                this.toolStripButtonAddRow_VGF,
                this.toolStripButtonDeleteRow_VGF
            });
            this.toolStripButtons_VGF.Location = new Point(0, 24);
            this.toolStripButtons_VGF.Name = "toolStripButtons_VGF";
            this.toolStripButtons_VGF.Size = new Size(1184, 25);

            this.toolStripButtonOpen_VGF.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.toolStripButtonOpen_VGF.Name = "toolStripButtonOpen_VGF";
            this.toolStripButtonOpen_VGF.Text = "Открыть файл";
            this.toolStripButtonOpen_VGF.ToolTipText = "Загрузить данные из CSV";
            this.toolStripButtonOpen_VGF.Click += this.buttonOpen_VGF_Click;

            this.toolStripButtonSave_VGF.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.toolStripButtonSave_VGF.Name = "toolStripButtonSave_VGF";
            this.toolStripButtonSave_VGF.Text = "Сохранить файл";
            this.toolStripButtonSave_VGF.ToolTipText = "Сохранить таблицу в CSV";
            this.toolStripButtonSave_VGF.Click += this.buttonSave_VGF_Click;

            this.toolStripButtonAddRow_VGF.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.toolStripButtonAddRow_VGF.Name = "toolStripButtonAddRow_VGF";
            this.toolStripButtonAddRow_VGF.Text = "Добавить строку";
            this.toolStripButtonAddRow_VGF.ToolTipText = "Добавить новую запись в таблицу";
            this.toolStripButtonAddRow_VGF.Click += this.buttonAddRow_VGF_Click;

            this.toolStripButtonDeleteRow_VGF.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.toolStripButtonDeleteRow_VGF.Name = "toolStripButtonDeleteRow_VGF";
            this.toolStripButtonDeleteRow_VGF.Text = "Удалить строку";
            this.toolStripButtonDeleteRow_VGF.ToolTipText = "Удалить выбранную строку";
            this.toolStripButtonDeleteRow_VGF.Click += this.buttonDeleteRow_VGF_Click;

            this.panelControls_VGF.Controls.Add(this.labelMinMax_VGF);
            this.panelControls_VGF.Controls.Add(this.labelAvg_VGF);
            this.panelControls_VGF.Controls.Add(this.labelSum_VGF);
            this.panelControls_VGF.Controls.Add(this.labelCount_VGF);
            this.panelControls_VGF.Controls.Add(this.checkBoxDispensary_VGF);
            this.panelControls_VGF.Controls.Add(this.comboBoxSort_VGF);
            this.panelControls_VGF.Controls.Add(this.labelSort_VGF);
            this.panelControls_VGF.Controls.Add(this.textBoxSearch_VGF);
            this.panelControls_VGF.Controls.Add(this.labelSearch_VGF);
            this.panelControls_VGF.Dock = DockStyle.Top;
            this.panelControls_VGF.Location = new Point(0, 49);
            this.panelControls_VGF.Name = "panelControls_VGF";
            this.panelControls_VGF.Size = new Size(1184, 75);

            this.labelSearch_VGF.AutoSize = true;
            this.labelSearch_VGF.Location = new Point(12, 14);
            this.labelSearch_VGF.Name = "labelSearch_VGF";
            this.labelSearch_VGF.Text = "Поиск:";

            this.textBoxSearch_VGF.Location = new Point(62, 11);
            this.textBoxSearch_VGF.Name = "textBoxSearch_VGF";
            this.textBoxSearch_VGF.Size = new Size(210, 23);
            this.toolTipInfo_VGF.SetToolTip(this.textBoxSearch_VGF, "Введите ФИО пациента, врача или диагноз");
            this.textBoxSearch_VGF.TextChanged += this.FilterChanged_VGF;
            this.labelSort_VGF.AutoSize = true;
            this.labelSort_VGF.Location = new Point(290, 14);
            this.labelSort_VGF.Name = "labelSort_VGF";
            this.labelSort_VGF.Text = "Сортировка:";
            this.comboBoxSort_VGF.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxSort_VGF.Items.AddRange(new object[] { "Без сортировки", "По ФИО пациента", "По диагнозу", "По дням нетрудоспособности" });
            this.comboBoxSort_VGF.Location = new Point(370, 11);
            this.comboBoxSort_VGF.Name = "comboBoxSort_VGF";
            this.comboBoxSort_VGF.Size = new Size(210, 23);
            this.comboBoxSort_VGF.SelectedIndexChanged += this.FilterChanged_VGF;
            this.checkBoxDispensary_VGF.AutoSize = true;
            this.checkBoxDispensary_VGF.Location = new Point(600, 13);
            this.checkBoxDispensary_VGF.Name = "checkBoxDispensary_VGF";
            this.checkBoxDispensary_VGF.Text = "Только диспансерный учет";
            this.checkBoxDispensary_VGF.CheckedChanged += this.FilterChanged_VGF;
            this.labelCount_VGF.AutoSize = true;
            this.labelCount_VGF.Location = new Point(12, 45);
            this.labelCount_VGF.Name = "labelCount_VGF";
            this.labelCount_VGF.Text = "Записей: 0";
            this.labelSum_VGF.AutoSize = true;
            this.labelSum_VGF.Location = new Point(140, 45);
            this.labelSum_VGF.Name = "labelSum_VGF";
            this.labelSum_VGF.Text = "Сумма дней: 0";
            this.labelAvg_VGF.AutoSize = true;
            this.labelAvg_VGF.Location = new Point(290, 45);
            this.labelAvg_VGF.Name = "labelAvg_VGF";
            this.labelAvg_VGF.Text = "Среднее: 0";
            this.labelMinMax_VGF.AutoSize = true;
            this.labelMinMax_VGF.Location = new Point(440, 45);
            this.labelMinMax_VGF.Name = "labelMinMax_VGF";
            this.labelMinMax_VGF.Text = "Мин / Макс: 0 / 0";
            this.splitContainerMain_VGF.Dock = DockStyle.Fill;
            this.splitContainerMain_VGF.Location = new Point(0, 124);
            this.splitContainerMain_VGF.Name = "splitContainerMain_VGF";
            this.splitContainerMain_VGF.Panel1.Controls.Add(this.dataGridViewPatients_VGF);
            this.splitContainerMain_VGF.Panel2.Controls.Add(this.chartDiagnosis_VGF);
            this.splitContainerMain_VGF.Size = new Size(1184, 537);
            this.splitContainerMain_VGF.SplitterDistance = 760;
            this.dataGridViewPatients_VGF.AllowUserToAddRows = false;
            this.dataGridViewPatients_VGF.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPatients_VGF.ColumnCount = 11;
            this.dataGridViewPatients_VGF.Dock = DockStyle.Fill;
            this.dataGridViewPatients_VGF.Name = "dataGridViewPatients_VGF";
            this.dataGridViewPatients_VGF.CellValueChanged += this.dataGridViewPatients_VGF_CellValueChanged;
            chartAreaMain_VGF.Name = "ChartAreaMain_VGF";
            this.chartDiagnosis_VGF.ChartAreas.Add(chartAreaMain_VGF);
            this.chartDiagnosis_VGF.Dock = DockStyle.Fill;
            this.chartDiagnosis_VGF.Name = "chartDiagnosis_VGF";
            this.chartDiagnosis_VGF.Titles.Add("Пациенты по диагнозам");
            this.ClientSize = new Size(1184, 661);
            this.Controls.Add(this.splitContainerMain_VGF);
            this.Controls.Add(this.panelControls_VGF);
            this.Controls.Add(this.toolStripButtons_VGF);
            this.Controls.Add(this.menuStripMain_VGF);
            this.MainMenuStrip = this.menuStripMain_VGF;
            this.Name = "FormMainClinic_VGF";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Поликлиника — Учет пациентов";
            this.menuStripMain_VGF.ResumeLayout(false);
            this.menuStripMain_VGF.PerformLayout();
            this.toolStripButtons_VGF.ResumeLayout(false);
            this.toolStripButtons_VGF.PerformLayout();
            this.panelControls_VGF.ResumeLayout(false);
            this.panelControls_VGF.PerformLayout();
            this.splitContainerMain_VGF.Panel1.ResumeLayout(false);
            this.splitContainerMain_VGF.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain_VGF)).EndInit();
            this.splitContainerMain_VGF.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPatients_VGF)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDiagnosis_VGF)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

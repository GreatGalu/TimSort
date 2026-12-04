using System.Drawing;
using System.Windows.Forms;
using TimSort.Services;

namespace TimSort
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            grpMetrics = new GroupBox();
            btnCopyMetrics = new Button();
            lblMetricVerification = new Label();
            lblMetricMovements = new Label();
            lblMetricComparisons = new Label();
            lblMetricTime = new Label();
            grpExecution = new GroupBox();
            lblSpeed = new Label();
            tbSpeed = new TrackBar();
            chkSound = new CheckBox();
            chkRecordTrace = new CheckBox();
            btnStopVisualSort = new Button();
            btnLiveVisualSort = new Button();
            btnSort = new Button();
            grpSortDirection = new GroupBox();
            rbDescending = new RadioButton();
            rbAscending = new RadioButton();
            grpDataConfig = new GroupBox();
            btnSaveFile = new Button();
            btnLoadFile = new Button();
            btnGenerate = new Button();
            numElementCount = new NumericUpDown();
            lblCount = new Label();
            cmbDataType = new ComboBox();
            lblDataType = new Label();
            pnlMainContainer = new Panel();
            tabControlMain = new TabControl();
            tabVisualizer = new TabPage();
            pnlVisualizer = new DoubleBufferedPanel();
            pnlVisualizerHeader = new Panel();
            lblVisualizerStatus = new Label();
            tabMatrix = new TabPage();
            dgvMatrix = new DataGridView();
            pnlMatrixControls = new Panel();
            lblMatrixLegend = new Label();
            cmbMatrixViewMode = new ComboBox();
            lblMatrixMode = new Label();
            tabData = new TabPage();
            tlpDataComparison = new TableLayoutPanel();
            lblOriginalHeader = new Label();
            lblSortedHeader = new Label();
            listBoxOriginal = new ListBox();
            listBoxResults = new ListBox();
            tabMovements = new TabPage();
            listBoxMovements = new ListBox();
            pnlMovementsHeader = new Panel();
            btnExportMovements = new Button();
            lblMovementsTitle = new Label();
            tabTrace = new TabPage();
            listBoxTrace = new ListBox();
            panelTraceHeader = new Panel();
            btnSaveTrace = new Button();
            lblTraceSummary = new Label();
            statusStripMain = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            pnlSidebar.SuspendLayout();
            grpMetrics.SuspendLayout();
            grpExecution.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbSpeed).BeginInit();
            grpSortDirection.SuspendLayout();
            grpDataConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numElementCount).BeginInit();
            pnlMainContainer.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabVisualizer.SuspendLayout();
            pnlVisualizerHeader.SuspendLayout();
            tabMatrix.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatrix).BeginInit();
            pnlMatrixControls.SuspendLayout();
            tabData.SuspendLayout();
            tlpDataComparison.SuspendLayout();
            tabMovements.SuspendLayout();
            pnlMovementsHeader.SuspendLayout();
            tabTrace.SuspendLayout();
            panelTraceHeader.SuspendLayout();
            statusStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.AutoScroll = true;
            pnlSidebar.BackColor = Color.FromArgb(248, 250, 252);
            pnlSidebar.Controls.Add(grpMetrics);
            pnlSidebar.Controls.Add(grpExecution);
            pnlSidebar.Controls.Add(grpSortDirection);
            pnlSidebar.Controls.Add(grpDataConfig);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12);
            pnlSidebar.Size = new Size(320, 700);
            pnlSidebar.TabIndex = 0;
            // 
            // grpMetrics
            // 
            grpMetrics.BackColor = Color.White;
            grpMetrics.Controls.Add(btnCopyMetrics);
            grpMetrics.Controls.Add(lblMetricVerification);
            grpMetrics.Controls.Add(lblMetricMovements);
            grpMetrics.Controls.Add(lblMetricComparisons);
            grpMetrics.Controls.Add(lblMetricTime);
            grpMetrics.Dock = DockStyle.Top;
            grpMetrics.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpMetrics.ForeColor = Color.FromArgb(15, 23, 42);
            grpMetrics.Location = new Point(12, 540);
            grpMetrics.Name = "grpMetrics";
            grpMetrics.Padding = new Padding(10);
            grpMetrics.Size = new Size(296, 182);
            grpMetrics.TabIndex = 3;
            grpMetrics.TabStop = false;
            grpMetrics.Text = "Metricas y Verificacion";
            // 
            // btnCopyMetrics
            // 
            btnCopyMetrics.BackColor = Color.FromArgb(248, 250, 252);
            btnCopyMetrics.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCopyMetrics.FlatStyle = FlatStyle.Flat;
            btnCopyMetrics.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCopyMetrics.ForeColor = Color.FromArgb(15, 23, 42);
            btnCopyMetrics.Location = new Point(12, 140);
            btnCopyMetrics.Name = "btnCopyMetrics";
            btnCopyMetrics.Size = new Size(272, 28);
            btnCopyMetrics.TabIndex = 4;
            btnCopyMetrics.Text = "Copiar métricas";
            btnCopyMetrics.UseVisualStyleBackColor = false;
            btnCopyMetrics.Click += btnCopyMetrics_Click;
            // 
            // lblMetricVerification
            // 
            lblMetricVerification.AutoEllipsis = true;
            lblMetricVerification.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMetricVerification.ForeColor = Color.FromArgb(71, 85, 105);
            lblMetricVerification.Location = new Point(12, 96);
            lblMetricVerification.Name = "lblMetricVerification";
            lblMetricVerification.Size = new Size(272, 44);
            lblMetricVerification.TabIndex = 3;
            lblMetricVerification.Text = "Estado: Pendiente de ordenamiento.";
            // 
            // lblMetricMovements
            // 
            lblMetricMovements.AutoSize = true;
            lblMetricMovements.Font = new Font("Consolas", 9F, FontStyle.Regular);
            lblMetricMovements.ForeColor = Color.FromArgb(15, 23, 42);
            lblMetricMovements.Location = new Point(12, 72);
            lblMetricMovements.Name = "lblMetricMovements";
            lblMetricMovements.Size = new Size(168, 14);
            lblMetricMovements.TabIndex = 2;
            lblMetricMovements.Text = "Movimientos (Swaps): 0";
            // 
            // lblMetricComparisons
            // 
            lblMetricComparisons.AutoSize = true;
            lblMetricComparisons.Font = new Font("Consolas", 9F, FontStyle.Regular);
            lblMetricComparisons.ForeColor = Color.FromArgb(15, 23, 42);
            lblMetricComparisons.Location = new Point(12, 48);
            lblMetricComparisons.Name = "lblMetricComparisons";
            lblMetricComparisons.Size = new Size(133, 14);
            lblMetricComparisons.TabIndex = 1;
            lblMetricComparisons.Text = "Comparaciones: 0";
            // 
            // lblMetricTime
            // 
            lblMetricTime.AutoSize = true;
            lblMetricTime.Font = new Font("Consolas", 9F, FontStyle.Regular);
            lblMetricTime.ForeColor = Color.FromArgb(15, 23, 42);
            lblMetricTime.Location = new Point(12, 24);
            lblMetricTime.Name = "lblMetricTime";
            lblMetricTime.Size = new Size(98, 14);
            lblMetricTime.TabIndex = 0;
            lblMetricTime.Text = "Tiempo: 0 ms";
            // 
            // grpExecution
            // 
            grpExecution.BackColor = Color.White;
            grpExecution.Controls.Add(lblSpeed);
            grpExecution.Controls.Add(tbSpeed);
            grpExecution.Controls.Add(chkSound);
            grpExecution.Controls.Add(chkRecordTrace);
            grpExecution.Controls.Add(btnStopVisualSort);
            grpExecution.Controls.Add(btnLiveVisualSort);
            grpExecution.Controls.Add(btnSort);
            grpExecution.Dock = DockStyle.Top;
            grpExecution.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpExecution.ForeColor = Color.FromArgb(15, 23, 42);
            grpExecution.Location = new Point(12, 285);
            grpExecution.Name = "grpExecution";
            grpExecution.Padding = new Padding(10);
            grpExecution.Size = new Size(296, 255);
            grpExecution.TabIndex = 2;
            grpExecution.TabStop = false;
            grpExecution.Text = "Ejecucion de TimSort";
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Font = new Font("Segoe UI", 8.5F);
            lblSpeed.ForeColor = Color.FromArgb(71, 85, 105);
            lblSpeed.Location = new Point(12, 185);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(146, 15);
            lblSpeed.TabIndex = 6;
            lblSpeed.Text = "Velocidad animacion: 20 ms";
            // 
            // tbSpeed
            // 
            tbSpeed.LargeChange = 20;
            tbSpeed.Location = new Point(10, 202);
            tbSpeed.Maximum = 150;
            tbSpeed.Minimum = 2;
            tbSpeed.Name = "tbSpeed";
            tbSpeed.Size = new Size(274, 45);
            tbSpeed.SmallChange = 5;
            tbSpeed.TabIndex = 5;
            tbSpeed.TickFrequency = 20;
            tbSpeed.Value = 20;
            tbSpeed.Scroll += tbSpeed_Scroll;
            // 
            // chkSound
            // 
            chkSound.AutoSize = true;
            chkSound.Checked = true;
            chkSound.CheckState = CheckState.Checked;
            chkSound.Font = new Font("Segoe UI", 8.5F);
            chkSound.ForeColor = Color.FromArgb(71, 85, 105);
            chkSound.Location = new Point(12, 160);
            chkSound.Name = "chkSound";
            chkSound.Size = new Size(192, 19);
            chkSound.TabIndex = 4;
            chkSound.Text = "Sonido en intercambios (Beep)";
            chkSound.UseVisualStyleBackColor = true;
            // 
            // chkRecordTrace
            // 
            chkRecordTrace.AutoSize = true;
            chkRecordTrace.Checked = true;
            chkRecordTrace.CheckState = CheckState.Checked;
            chkRecordTrace.Font = new Font("Segoe UI", 8.5F);
            chkRecordTrace.ForeColor = Color.FromArgb(71, 85, 105);
            chkRecordTrace.Location = new Point(12, 138);
            chkRecordTrace.Name = "chkRecordTrace";
            chkRecordTrace.Size = new Size(173, 19);
            chkRecordTrace.TabIndex = 3;
            chkRecordTrace.Text = "Registrar bitacora de pasos";
            chkRecordTrace.UseVisualStyleBackColor = true;
            // 
            // btnStopVisualSort
            // 
            btnStopVisualSort.BackColor = Color.FromArgb(241, 245, 249);
            btnStopVisualSort.Enabled = false;
            btnStopVisualSort.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnStopVisualSort.FlatStyle = FlatStyle.Flat;
            btnStopVisualSort.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStopVisualSort.ForeColor = Color.FromArgb(153, 27, 27);
            btnStopVisualSort.Location = new Point(12, 98);
            btnStopVisualSort.Name = "btnStopVisualSort";
            btnStopVisualSort.Size = new Size(272, 32);
            btnStopVisualSort.TabIndex = 2;
            btnStopVisualSort.Text = "Detener Animacion";
            btnStopVisualSort.UseVisualStyleBackColor = false;
            btnStopVisualSort.Click += btnStopVisualSort_Click;
            // 
            // btnLiveVisualSort
            // 
            btnLiveVisualSort.BackColor = Color.White;
            btnLiveVisualSort.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnLiveVisualSort.FlatStyle = FlatStyle.Flat;
            btnLiveVisualSort.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLiveVisualSort.ForeColor = Color.FromArgb(29, 78, 216);
            btnLiveVisualSort.Location = new Point(12, 60);
            btnLiveVisualSort.Name = "btnLiveVisualSort";
            btnLiveVisualSort.Size = new Size(272, 32);
            btnLiveVisualSort.TabIndex = 1;
            btnLiveVisualSort.Text = "Visualizar en Tiempo Real";
            btnLiveVisualSort.UseVisualStyleBackColor = false;
            btnLiveVisualSort.Click += btnLiveVisualSort_Click;
            // 
            // btnSort
            // 
            btnSort.BackColor = Color.FromArgb(37, 99, 235);
            btnSort.FlatAppearance.BorderSize = 0;
            btnSort.FlatStyle = FlatStyle.Flat;
            btnSort.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSort.ForeColor = Color.White;
            btnSort.Location = new Point(12, 22);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(272, 32);
            btnSort.TabIndex = 0;
            btnSort.Text = "Ordenar Directo (TimSort)";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += btnSort_Click;
            // 
            // grpSortDirection
            // 
            grpSortDirection.BackColor = Color.White;
            grpSortDirection.Controls.Add(rbDescending);
            grpSortDirection.Controls.Add(rbAscending);
            grpSortDirection.Dock = DockStyle.Top;
            grpSortDirection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpSortDirection.ForeColor = Color.FromArgb(15, 23, 42);
            grpSortDirection.Location = new Point(12, 223);
            grpSortDirection.Name = "grpSortDirection";
            grpSortDirection.Padding = new Padding(10);
            grpSortDirection.Size = new Size(296, 62);
            grpSortDirection.TabIndex = 1;
            grpSortDirection.TabStop = false;
            grpSortDirection.Text = "Direccion de Ordenamiento";
            // 
            // rbDescending
            // 
            rbDescending.AutoSize = true;
            rbDescending.Font = new Font("Segoe UI", 9F);
            rbDescending.ForeColor = Color.FromArgb(15, 23, 42);
            rbDescending.Location = new Point(150, 26);
            rbDescending.Name = "rbDescending";
            rbDescending.Size = new Size(94, 19);
            rbDescending.TabIndex = 1;
            rbDescending.Text = "Descendente";
            rbDescending.UseVisualStyleBackColor = true;
            // 
            // rbAscending
            // 
            rbAscending.AutoSize = true;
            rbAscending.Checked = true;
            rbAscending.Font = new Font("Segoe UI", 9F);
            rbAscending.ForeColor = Color.FromArgb(15, 23, 42);
            rbAscending.Location = new Point(16, 26);
            rbAscending.Name = "rbAscending";
            rbAscending.Size = new Size(88, 19);
            rbAscending.TabIndex = 0;
            rbAscending.TabStop = true;
            rbAscending.Text = "Ascendente";
            rbAscending.UseVisualStyleBackColor = true;
            // 
            // grpDataConfig
            // 
            grpDataConfig.BackColor = Color.White;
            grpDataConfig.Controls.Add(btnSaveFile);
            grpDataConfig.Controls.Add(btnLoadFile);
            grpDataConfig.Controls.Add(btnGenerate);
            grpDataConfig.Controls.Add(numElementCount);
            grpDataConfig.Controls.Add(lblCount);
            grpDataConfig.Controls.Add(cmbDataType);
            grpDataConfig.Controls.Add(lblDataType);
            grpDataConfig.Dock = DockStyle.Top;
            grpDataConfig.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDataConfig.ForeColor = Color.FromArgb(15, 23, 42);
            grpDataConfig.Location = new Point(12, 12);
            grpDataConfig.Name = "grpDataConfig";
            grpDataConfig.Padding = new Padding(10);
            grpDataConfig.Size = new Size(296, 211);
            grpDataConfig.TabIndex = 0;
            grpDataConfig.TabStop = false;
            grpDataConfig.Text = "Datos de Entrada";
            // 
            // btnSaveFile
            // 
            btnSaveFile.BackColor = Color.FromArgb(248, 250, 252);
            btnSaveFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSaveFile.FlatStyle = FlatStyle.Flat;
            btnSaveFile.Font = new Font("Segoe UI", 9F);
            btnSaveFile.ForeColor = Color.FromArgb(15, 23, 42);
            btnSaveFile.Location = new Point(152, 170);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(132, 30);
            btnSaveFile.TabIndex = 6;
            btnSaveFile.Text = "Guardar...";
            btnSaveFile.UseVisualStyleBackColor = false;
            btnSaveFile.Click += btnSaveFile_Click;
            // 
            // btnLoadFile
            // 
            btnLoadFile.BackColor = Color.FromArgb(248, 250, 252);
            btnLoadFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLoadFile.FlatStyle = FlatStyle.Flat;
            btnLoadFile.Font = new Font("Segoe UI", 9F);
            btnLoadFile.ForeColor = Color.FromArgb(15, 23, 42);
            btnLoadFile.Location = new Point(12, 170);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(132, 30);
            btnLoadFile.TabIndex = 5;
            btnLoadFile.Text = "Importar...";
            btnLoadFile.UseVisualStyleBackColor = false;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(248, 250, 252);
            btnGenerate.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.FromArgb(15, 23, 42);
            btnGenerate.Location = new Point(12, 130);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(272, 32);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Generar Datos Aleatorios";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // numElementCount
            // 
            numElementCount.Font = new Font("Consolas", 9.5F);
            numElementCount.Location = new Point(12, 95);
            numElementCount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numElementCount.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numElementCount.Name = "numElementCount";
            numElementCount.Size = new Size(272, 22);
            numElementCount.TabIndex = 3;
            numElementCount.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 8.5F);
            lblCount.ForeColor = Color.FromArgb(71, 85, 105);
            lblCount.Location = new Point(12, 76);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(127, 15);
            lblCount.TabIndex = 2;
            lblCount.Text = "Cantidad de elementos:";
            // 
            // cmbDataType
            // 
            cmbDataType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDataType.Font = new Font("Segoe UI", 9F);
            cmbDataType.FormattingEnabled = true;
            cmbDataType.Location = new Point(12, 44);
            cmbDataType.Name = "cmbDataType";
            cmbDataType.Size = new Size(272, 23);
            cmbDataType.TabIndex = 1;
            cmbDataType.SelectedIndexChanged += cmbDataType_SelectedIndexChanged;
            // 
            // lblDataType
            // 
            lblDataType.AutoSize = true;
            lblDataType.Font = new Font("Segoe UI", 8.5F);
            lblDataType.ForeColor = Color.FromArgb(71, 85, 105);
            lblDataType.Location = new Point(12, 25);
            lblDataType.Name = "lblDataType";
            lblDataType.Size = new Size(74, 15);
            lblDataType.TabIndex = 0;
            lblDataType.Text = "Tipo de dato:";
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.BackColor = Color.FromArgb(248, 250, 252);
            pnlMainContainer.Controls.Add(tabControlMain);
            pnlMainContainer.Controls.Add(statusStripMain);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(320, 0);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(0, 12, 12, 0);
            pnlMainContainer.Size = new Size(880, 700);
            pnlMainContainer.TabIndex = 1;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabVisualizer);
            tabControlMain.Controls.Add(tabMatrix);
            tabControlMain.Controls.Add(tabData);
            tabControlMain.Controls.Add(tabMovements);
            tabControlMain.Controls.Add(tabTrace);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            tabControlMain.Location = new Point(0, 12);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(868, 666);
            tabControlMain.TabIndex = 0;
            // 
            // tabVisualizer
            // 
            tabVisualizer.BackColor = Color.FromArgb(248, 250, 252);
            tabVisualizer.Controls.Add(pnlVisualizer);
            tabVisualizer.Controls.Add(pnlVisualizerHeader);
            tabVisualizer.Location = new Point(4, 24);
            tabVisualizer.Name = "tabVisualizer";
            tabVisualizer.Padding = new Padding(6);
            tabVisualizer.Size = new Size(860, 638);
            tabVisualizer.TabIndex = 0;
            tabVisualizer.Text = "Grafica de Barras";
            // 
            // pnlVisualizer
            // 
            pnlVisualizer.BackColor = Color.FromArgb(15, 23, 42);
            pnlVisualizer.Dock = DockStyle.Fill;
            pnlVisualizer.Location = new Point(6, 46);
            pnlVisualizer.Name = "pnlVisualizer";
            pnlVisualizer.Size = new Size(848, 586);
            pnlVisualizer.TabIndex = 1;
            pnlVisualizer.Paint += pnlVisualizer_Paint;
            // 
            // pnlVisualizerHeader
            // 
            pnlVisualizerHeader.BackColor = Color.White;
            pnlVisualizerHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlVisualizerHeader.Controls.Add(lblVisualizerStatus);
            pnlVisualizerHeader.Dock = DockStyle.Top;
            pnlVisualizerHeader.Location = new Point(6, 6);
            pnlVisualizerHeader.Name = "pnlVisualizerHeader";
            pnlVisualizerHeader.Size = new Size(848, 40);
            pnlVisualizerHeader.TabIndex = 0;
            // 
            // lblVisualizerStatus
            // 
            lblVisualizerStatus.AutoSize = true;
            lblVisualizerStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVisualizerStatus.ForeColor = Color.FromArgb(15, 23, 42);
            lblVisualizerStatus.Location = new Point(10, 11);
            lblVisualizerStatus.Name = "lblVisualizerStatus";
            lblVisualizerStatus.Size = new Size(375, 15);
            lblVisualizerStatus.TabIndex = 0;
            lblVisualizerStatus.Text = "Presione 'Visualizar en Tiempo Real' para iniciar la animacion.";
            // 
            // tabMatrix
            // 
            tabMatrix.BackColor = Color.FromArgb(248, 250, 252);
            tabMatrix.Controls.Add(dgvMatrix);
            tabMatrix.Controls.Add(pnlMatrixControls);
            tabMatrix.Location = new Point(4, 24);
            tabMatrix.Name = "tabMatrix";
            tabMatrix.Padding = new Padding(6);
            tabMatrix.Size = new Size(860, 638);
            tabMatrix.TabIndex = 1;
            tabMatrix.Text = "Matriz Horizontal (Pasos)";
            // 
            // dgvMatrix
            // 
            dgvMatrix.AllowUserToAddRows = false;
            dgvMatrix.AllowUserToDeleteRows = false;
            dgvMatrix.BackgroundColor = Color.White;
            dgvMatrix.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMatrix.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Consolas", 8.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvMatrix.DefaultCellStyle = dataGridViewCellStyle2;
            dgvMatrix.Dock = DockStyle.Fill;
            dgvMatrix.EnableHeadersVisualStyles = false;
            dgvMatrix.GridColor = Color.FromArgb(226, 232, 240);
            dgvMatrix.Location = new Point(6, 48);
            dgvMatrix.Name = "dgvMatrix";
            dgvMatrix.ReadOnly = true;
            dgvMatrix.RowHeadersWidth = 155;
            dgvMatrix.Size = new Size(848, 584);
            dgvMatrix.TabIndex = 1;
            // 
            // pnlMatrixControls
            // 
            pnlMatrixControls.BackColor = Color.White;
            pnlMatrixControls.BorderStyle = BorderStyle.FixedSingle;
            pnlMatrixControls.Controls.Add(lblMatrixLegend);
            pnlMatrixControls.Controls.Add(cmbMatrixViewMode);
            pnlMatrixControls.Controls.Add(lblMatrixMode);
            pnlMatrixControls.Dock = DockStyle.Top;
            pnlMatrixControls.Location = new Point(6, 6);
            pnlMatrixControls.Name = "pnlMatrixControls";
            pnlMatrixControls.Size = new Size(848, 42);
            pnlMatrixControls.TabIndex = 0;
            // 
            // lblMatrixLegend
            // 
            lblMatrixLegend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMatrixLegend.AutoSize = true;
            lblMatrixLegend.Font = new Font("Segoe UI", 8.5F);
            lblMatrixLegend.ForeColor = Color.FromArgb(29, 78, 216);
            lblMatrixLegend.Location = new Point(525, 13);
            lblMatrixLegend.Name = "lblMatrixLegend";
            lblMatrixLegend.Size = new Size(310, 15);
            lblMatrixLegend.TabIndex = 2;
            lblMatrixLegend.Text = "Celdas resaltadas en azul = Modificadas en esa pasada";
            // 
            // cmbMatrixViewMode
            // 
            cmbMatrixViewMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMatrixViewMode.FormattingEnabled = true;
            cmbMatrixViewMode.Items.AddRange(new object[] { "Evolucion por Pasadas / Hitos del Algoritmo (Runs y Merges)", "Arreglo en Bloques de 50 Elementos por Fila", "Arreglo en Bloques de 40 Elementos por Fila" });
            cmbMatrixViewMode.Location = new Point(115, 9);
            cmbMatrixViewMode.Name = "cmbMatrixViewMode";
            cmbMatrixViewMode.Size = new Size(380, 23);
            cmbMatrixViewMode.TabIndex = 1;
            cmbMatrixViewMode.SelectedIndexChanged += cmbMatrixViewMode_SelectedIndexChanged;
            // 
            // lblMatrixMode
            // 
            lblMatrixMode.AutoSize = true;
            lblMatrixMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMatrixMode.ForeColor = Color.FromArgb(15, 23, 42);
            lblMatrixMode.Location = new Point(10, 12);
            lblMatrixMode.Name = "lblMatrixMode";
            lblMatrixMode.Size = new Size(99, 15);
            lblMatrixMode.TabIndex = 0;
            lblMatrixMode.Text = "Modo de Matriz:";
            // 
            // tabData
            // 
            tabData.BackColor = Color.FromArgb(248, 250, 252);
            tabData.Controls.Add(tlpDataComparison);
            tabData.Location = new Point(4, 24);
            tabData.Name = "tabData";
            tabData.Padding = new Padding(6);
            tabData.Size = new Size(860, 638);
            tabData.TabIndex = 2;
            tabData.Text = "Original vs Ordenado";
            // 
            // tlpDataComparison
            // 
            tlpDataComparison.ColumnCount = 2;
            tlpDataComparison.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDataComparison.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDataComparison.Controls.Add(lblOriginalHeader, 0, 0);
            tlpDataComparison.Controls.Add(lblSortedHeader, 1, 0);
            tlpDataComparison.Controls.Add(listBoxOriginal, 0, 1);
            tlpDataComparison.Controls.Add(listBoxResults, 1, 1);
            tlpDataComparison.Dock = DockStyle.Fill;
            tlpDataComparison.Location = new Point(6, 6);
            tlpDataComparison.Name = "tlpDataComparison";
            tlpDataComparison.RowCount = 2;
            tlpDataComparison.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpDataComparison.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDataComparison.Size = new Size(848, 626);
            tlpDataComparison.TabIndex = 0;
            // 
            // lblOriginalHeader
            // 
            lblOriginalHeader.Dock = DockStyle.Fill;
            lblOriginalHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOriginalHeader.ForeColor = Color.FromArgb(71, 85, 105);
            lblOriginalHeader.Location = new Point(3, 0);
            lblOriginalHeader.Name = "lblOriginalHeader";
            lblOriginalHeader.Size = new Size(418, 28);
            lblOriginalHeader.TabIndex = 0;
            lblOriginalHeader.Text = "Lista Original (Entrada)";
            lblOriginalHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSortedHeader
            // 
            lblSortedHeader.Dock = DockStyle.Fill;
            lblSortedHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSortedHeader.ForeColor = Color.FromArgb(29, 78, 216);
            lblSortedHeader.Location = new Point(427, 0);
            lblSortedHeader.Name = "lblSortedHeader";
            lblSortedHeader.Size = new Size(418, 28);
            lblSortedHeader.TabIndex = 1;
            lblSortedHeader.Text = "Lista Ordenada (TimSort)";
            lblSortedHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // listBoxOriginal
            // 
            listBoxOriginal.BackColor = Color.White;
            listBoxOriginal.BorderStyle = BorderStyle.FixedSingle;
            listBoxOriginal.Dock = DockStyle.Fill;
            listBoxOriginal.Font = new Font("Consolas", 9F);
            listBoxOriginal.ForeColor = Color.FromArgb(15, 23, 42);
            listBoxOriginal.FormattingEnabled = true;
            listBoxOriginal.ItemHeight = 14;
            listBoxOriginal.Location = new Point(3, 31);
            listBoxOriginal.Name = "listBoxOriginal";
            listBoxOriginal.Size = new Size(418, 592);
            listBoxOriginal.TabIndex = 2;
            // 
            // listBoxResults
            // 
            listBoxResults.BackColor = Color.White;
            listBoxResults.BorderStyle = BorderStyle.FixedSingle;
            listBoxResults.Dock = DockStyle.Fill;
            listBoxResults.Font = new Font("Consolas", 9F);
            listBoxResults.ForeColor = Color.FromArgb(15, 23, 42);
            listBoxResults.FormattingEnabled = true;
            listBoxResults.ItemHeight = 14;
            listBoxResults.Location = new Point(427, 31);
            listBoxResults.Name = "listBoxResults";
            listBoxResults.Size = new Size(418, 592);
            listBoxResults.TabIndex = 3;
            // 
            // tabMovements
            // 
            tabMovements.BackColor = Color.FromArgb(248, 250, 252);
            tabMovements.Controls.Add(listBoxMovements);
            tabMovements.Controls.Add(pnlMovementsHeader);
            tabMovements.Location = new Point(4, 24);
            tabMovements.Name = "tabMovements";
            tabMovements.Padding = new Padding(6);
            tabMovements.Size = new Size(860, 638);
            tabMovements.TabIndex = 3;
            tabMovements.Text = "Bitacora de Movimientos";
            // 
            // listBoxMovements
            // 
            listBoxMovements.BackColor = Color.White;
            listBoxMovements.BorderStyle = BorderStyle.FixedSingle;
            listBoxMovements.Dock = DockStyle.Fill;
            listBoxMovements.Font = new Font("Consolas", 9F);
            listBoxMovements.ForeColor = Color.FromArgb(15, 23, 42);
            listBoxMovements.FormattingEnabled = true;
            listBoxMovements.HorizontalScrollbar = true;
            listBoxMovements.ItemHeight = 14;
            listBoxMovements.Location = new Point(6, 48);
            listBoxMovements.Name = "listBoxMovements";
            listBoxMovements.Size = new Size(848, 584);
            listBoxMovements.TabIndex = 1;
            // 
            // pnlMovementsHeader
            // 
            pnlMovementsHeader.BackColor = Color.White;
            pnlMovementsHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlMovementsHeader.Controls.Add(btnExportMovements);
            pnlMovementsHeader.Controls.Add(lblMovementsTitle);
            pnlMovementsHeader.Dock = DockStyle.Top;
            pnlMovementsHeader.Location = new Point(6, 6);
            pnlMovementsHeader.Name = "pnlMovementsHeader";
            pnlMovementsHeader.Size = new Size(848, 42);
            pnlMovementsHeader.TabIndex = 0;
            // 
            // btnExportMovements
            // 
            btnExportMovements.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportMovements.BackColor = Color.FromArgb(248, 250, 252);
            btnExportMovements.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExportMovements.FlatStyle = FlatStyle.Flat;
            btnExportMovements.ForeColor = Color.FromArgb(15, 23, 42);
            btnExportMovements.Location = new Point(698, 6);
            btnExportMovements.Name = "btnExportMovements";
            btnExportMovements.Size = new Size(140, 28);
            btnExportMovements.TabIndex = 1;
            btnExportMovements.Text = "Exportar Bitacora";
            btnExportMovements.UseVisualStyleBackColor = false;
            btnExportMovements.Click += btnExportMovements_Click;
            // 
            // lblMovementsTitle
            // 
            lblMovementsTitle.AutoSize = true;
            lblMovementsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMovementsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblMovementsTitle.Location = new Point(10, 12);
            lblMovementsTitle.Name = "lblMovementsTitle";
            lblMovementsTitle.Size = new Size(305, 15);
            lblMovementsTitle.TabIndex = 0;
            lblMovementsTitle.Text = "Registro de desplazamientos, inserciones y fusiones:";
            // 
            // tabTrace
            // 
            tabTrace.BackColor = Color.FromArgb(248, 250, 252);
            tabTrace.Controls.Add(listBoxTrace);
            tabTrace.Controls.Add(panelTraceHeader);
            tabTrace.Location = new Point(4, 24);
            tabTrace.Name = "tabTrace";
            tabTrace.Padding = new Padding(6);
            tabTrace.Size = new Size(860, 638);
            tabTrace.TabIndex = 4;
            tabTrace.Text = "Trazabilidad y Comparaciones";
            // 
            // listBoxTrace
            // 
            listBoxTrace.BackColor = Color.White;
            listBoxTrace.BorderStyle = BorderStyle.FixedSingle;
            listBoxTrace.Dock = DockStyle.Fill;
            listBoxTrace.Font = new Font("Consolas", 9F);
            listBoxTrace.ForeColor = Color.FromArgb(15, 23, 42);
            listBoxTrace.FormattingEnabled = true;
            listBoxTrace.HorizontalScrollbar = true;
            listBoxTrace.ItemHeight = 14;
            listBoxTrace.Location = new Point(6, 48);
            listBoxTrace.Name = "listBoxTrace";
            listBoxTrace.Size = new Size(848, 584);
            listBoxTrace.TabIndex = 1;
            // 
            // panelTraceHeader
            // 
            panelTraceHeader.BackColor = Color.White;
            panelTraceHeader.BorderStyle = BorderStyle.FixedSingle;
            panelTraceHeader.Controls.Add(btnSaveTrace);
            panelTraceHeader.Controls.Add(lblTraceSummary);
            panelTraceHeader.Dock = DockStyle.Top;
            panelTraceHeader.Location = new Point(6, 6);
            panelTraceHeader.Name = "panelTraceHeader";
            panelTraceHeader.Size = new Size(848, 42);
            panelTraceHeader.TabIndex = 0;
            // 
            // btnSaveTrace
            // 
            btnSaveTrace.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveTrace.BackColor = Color.FromArgb(248, 250, 252);
            btnSaveTrace.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSaveTrace.FlatStyle = FlatStyle.Flat;
            btnSaveTrace.ForeColor = Color.FromArgb(15, 23, 42);
            btnSaveTrace.Location = new Point(698, 6);
            btnSaveTrace.Name = "btnSaveTrace";
            btnSaveTrace.Size = new Size(140, 28);
            btnSaveTrace.TabIndex = 1;
            btnSaveTrace.Text = "Exportar Traza";
            btnSaveTrace.UseVisualStyleBackColor = false;
            btnSaveTrace.Click += btnSaveTrace_Click;
            // 
            // lblTraceSummary
            // 
            lblTraceSummary.AutoSize = true;
            lblTraceSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTraceSummary.ForeColor = Color.FromArgb(15, 23, 42);
            lblTraceSummary.Location = new Point(10, 12);
            lblTraceSummary.Name = "lblTraceSummary";
            lblTraceSummary.Size = new Size(305, 15);
            lblTraceSummary.TabIndex = 0;
            lblTraceSummary.Text = "Ejecute TimSort para registrar comparaciones y pasos.";
            // 
            // statusStripMain
            // 
            statusStripMain.BackColor = Color.FromArgb(241, 245, 249);
            statusStripMain.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStripMain.Location = new Point(0, 678);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Size = new Size(880, 22);
            statusStripMain.TabIndex = 1;
            statusStripMain.Text = "statusStripMain";
            // 
            // statusLabel
            // 
            statusLabel.ForeColor = Color.FromArgb(71, 85, 105);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(32, 17);
            statusLabel.Text = "Listo";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1020, 620);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TimSort - Analizador y Visualizador de Ordenamiento (.NET 10)";
            pnlSidebar.ResumeLayout(false);
            grpMetrics.ResumeLayout(false);
            grpMetrics.PerformLayout();
            grpExecution.ResumeLayout(false);
            grpExecution.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbSpeed).EndInit();
            grpSortDirection.ResumeLayout(false);
            grpSortDirection.PerformLayout();
            grpDataConfig.ResumeLayout(false);
            grpDataConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numElementCount).EndInit();
            pnlMainContainer.ResumeLayout(false);
            pnlMainContainer.PerformLayout();
            tabControlMain.ResumeLayout(false);
            tabVisualizer.ResumeLayout(false);
            pnlVisualizerHeader.ResumeLayout(false);
            pnlVisualizerHeader.PerformLayout();
            tabMatrix.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMatrix).EndInit();
            pnlMatrixControls.ResumeLayout(false);
            pnlMatrixControls.PerformLayout();
            tabData.ResumeLayout(false);
            tlpDataComparison.ResumeLayout(false);
            tabMovements.ResumeLayout(false);
            pnlMovementsHeader.ResumeLayout(false);
            pnlMovementsHeader.PerformLayout();
            tabTrace.ResumeLayout(false);
            panelTraceHeader.ResumeLayout(false);
            panelTraceHeader.PerformLayout();
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private GroupBox grpDataConfig;
        private Label lblDataType;
        private ComboBox cmbDataType;
        private Label lblCount;
        private NumericUpDown numElementCount;
        private Button btnGenerate;
        private Button btnLoadFile;
        private Button btnSaveFile;
        private GroupBox grpSortDirection;
        private RadioButton rbAscending;
        private RadioButton rbDescending;
        private GroupBox grpExecution;
        private Button btnSort;
        private Button btnLiveVisualSort;
        private Button btnStopVisualSort;
        private CheckBox chkRecordTrace;
        private CheckBox chkSound;
        private Label lblSpeed;
        private TrackBar tbSpeed;
        private GroupBox grpMetrics;
        private Button btnCopyMetrics;
        private Label lblMetricTime;
        private Label lblMetricComparisons;
        private Label lblMetricMovements;
        private Label lblMetricVerification;
        private Panel pnlMainContainer;
        private StatusStrip statusStripMain;
        private ToolStripStatusLabel statusLabel;
        private TabControl tabControlMain;
        private TabPage tabVisualizer;
        private DoubleBufferedPanel pnlVisualizer;
        private Panel pnlVisualizerHeader;
        private Label lblVisualizerStatus;
        private TabPage tabMatrix;
        private Panel pnlMatrixControls;
        private Label lblMatrixMode;
        private ComboBox cmbMatrixViewMode;
        private Label lblMatrixLegend;
        private DataGridView dgvMatrix;
        private TabPage tabData;
        private TableLayoutPanel tlpDataComparison;
        private Label lblOriginalHeader;
        private Label lblSortedHeader;
        private ListBox listBoxOriginal;
        private ListBox listBoxResults;
        private TabPage tabMovements;
        private Panel pnlMovementsHeader;
        private Label lblMovementsTitle;
        private Button btnExportMovements;
        private ListBox listBoxMovements;
        private TabPage tabTrace;
        private Panel panelTraceHeader;
        private Label lblTraceSummary;
        private Button btnSaveTrace;
        private ListBox listBoxTrace;
    }
}

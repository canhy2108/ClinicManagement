namespace ClinicManagement.UI.Forms
{
    partial class frmExaminationDetail
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControl1;
        private TabPage tabPageGeneral;
        private TabPage tabPagePrescription;
        private GroupBox groupBoxGeneral;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtExaminationCode;
        private ComboBox cboPatient;
        private ComboBox cboDoctor;
        private DateTimePicker dtpExaminationDate;
        private TextBox txtSymptoms;
        private TextBox txtDiagnosis;
        private TextBox txtNotes;
        private NumericUpDown numExaminationFee;
        private GroupBox groupBoxPrescriptionList;
        private DataGridView dgvPrescriptions;
        private Button btnAddPrescription;
        private Button btnRemovePrescription;
        private GroupBox groupBoxAddPrescription;
        private Label label8;
        private ComboBox cboMedicine;
        private Label label9;
        private NumericUpDown numQuantity;
        private Label label10;
        private TextBox txtDosage;
        private Label label11;
        private TextBox txtUsageInstructions;
        private Panel panelButtons;
        private Label label13;
        private Label label12;
        private Label lblTotalAmount;
        private Label lblTotalMedicine;
        private Button btnCancel;
        private Button btnSave;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmExaminationDetail));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageGeneral = new System.Windows.Forms.TabPage();
            this.groupBoxGeneral = new System.Windows.Forms.GroupBox();
            this.numExaminationFee = new System.Windows.Forms.NumericUpDown();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.txtSymptoms = new System.Windows.Forms.TextBox();
            this.dtpExaminationDate = new System.Windows.Forms.DateTimePicker();
            this.cboDoctor = new System.Windows.Forms.ComboBox();
            this.cboPatient = new System.Windows.Forms.ComboBox();
            this.txtExaminationCode = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPagePrescription = new System.Windows.Forms.TabPage();
            this.groupBoxPrescriptionList = new System.Windows.Forms.GroupBox();
            this.dgvPrescriptions = new System.Windows.Forms.DataGridView();
            this.groupBoxAddPrescription = new System.Windows.Forms.GroupBox();
            this.txtUsageInstructions = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtDosage = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.cboMedicine = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnRemovePrescription = new System.Windows.Forms.Button();
            this.btnAddPrescription = new System.Windows.Forms.Button();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblTotalMedicine = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageGeneral.SuspendLayout();
            this.groupBoxGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numExaminationFee)).BeginInit();
            this.tabPagePrescription.SuspendLayout();
            this.groupBoxPrescriptionList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptions)).BeginInit();
            this.groupBoxAddPrescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageGeneral);
            this.tabControl1.Controls.Add(this.tabPagePrescription);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(850, 500);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageGeneral
            // 
            this.tabPageGeneral.Controls.Add(this.groupBoxGeneral);
            this.tabPageGeneral.Location = new System.Drawing.Point(4, 25);
            this.tabPageGeneral.Name = "tabPageGeneral";
            this.tabPageGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGeneral.Size = new System.Drawing.Size(842, 471);
            this.tabPageGeneral.TabIndex = 0;
            this.tabPageGeneral.Text = "Thông tin chung";
            this.tabPageGeneral.UseVisualStyleBackColor = true;
            // 
            // groupBoxGeneral
            // 
            this.groupBoxGeneral.Controls.Add(this.numExaminationFee);
            this.groupBoxGeneral.Controls.Add(this.txtNotes);
            this.groupBoxGeneral.Controls.Add(this.txtDiagnosis);
            this.groupBoxGeneral.Controls.Add(this.txtSymptoms);
            this.groupBoxGeneral.Controls.Add(this.dtpExaminationDate);
            this.groupBoxGeneral.Controls.Add(this.cboDoctor);
            this.groupBoxGeneral.Controls.Add(this.cboPatient);
            this.groupBoxGeneral.Controls.Add(this.txtExaminationCode);
            this.groupBoxGeneral.Controls.Add(this.label7);
            this.groupBoxGeneral.Controls.Add(this.label6);
            this.groupBoxGeneral.Controls.Add(this.label5);
            this.groupBoxGeneral.Controls.Add(this.label4);
            this.groupBoxGeneral.Controls.Add(this.label3);
            this.groupBoxGeneral.Controls.Add(this.label2);
            this.groupBoxGeneral.Controls.Add(this.label1);
            this.groupBoxGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxGeneral.Location = new System.Drawing.Point(3, 3);
            this.groupBoxGeneral.Name = "groupBoxGeneral";
            this.groupBoxGeneral.Size = new System.Drawing.Size(836, 465);
            this.groupBoxGeneral.TabIndex = 0;
            this.groupBoxGeneral.TabStop = false;
            this.groupBoxGeneral.Text = "Thông tin phiếu khám";
            // 
            // numExaminationFee
            // 
            this.numExaminationFee.DecimalPlaces = 0;
            this.numExaminationFee.Location = new System.Drawing.Point(150, 320);
            this.numExaminationFee.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numExaminationFee.Name = "numExaminationFee";
            this.numExaminationFee.Size = new System.Drawing.Size(200, 22);
            this.numExaminationFee.TabIndex = 6;
            this.numExaminationFee.ThousandsSeparator = true;
            this.numExaminationFee.ValueChanged += new System.EventHandler(this.numExaminationFee_ValueChanged);
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(150, 280);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(600, 30);
            this.txtNotes.TabIndex = 5;
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.Location = new System.Drawing.Point(150, 240);
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDiagnosis.Size = new System.Drawing.Size(600, 30);
            this.txtDiagnosis.TabIndex = 4;
            // 
            // txtSymptoms
            // 
            this.txtSymptoms.Location = new System.Drawing.Point(150, 200);
            this.txtSymptoms.Multiline = true;
            this.txtSymptoms.Name = "txtSymptoms";
            this.txtSymptoms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSymptoms.Size = new System.Drawing.Size(600, 30);
            this.txtSymptoms.TabIndex = 3;
            // 
            // dtpExaminationDate
            // 
            this.dtpExaminationDate.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpExaminationDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExaminationDate.Location = new System.Drawing.Point(150, 160);
            this.dtpExaminationDate.Name = "dtpExaminationDate";
            this.dtpExaminationDate.Size = new System.Drawing.Size(200, 22);
            this.dtpExaminationDate.TabIndex = 2;
            // 
            // cboDoctor
            // 
            this.cboDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoctor.FormattingEnabled = true;
            this.cboDoctor.Location = new System.Drawing.Point(150, 120);
            this.cboDoctor.Name = "cboDoctor";
            this.cboDoctor.Size = new System.Drawing.Size(300, 24);
            this.cboDoctor.TabIndex = 1;
            // 
            // cboPatient
            // 
            this.cboPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPatient.FormattingEnabled = true;
            this.cboPatient.Location = new System.Drawing.Point(150, 80);
            this.cboPatient.Name = "cboPatient";
            this.cboPatient.Size = new System.Drawing.Size(300, 24);
            this.cboPatient.TabIndex = 0;
            // 
            // txtExaminationCode
            // 
            this.txtExaminationCode.Location = new System.Drawing.Point(150, 40);
            this.txtExaminationCode.Name = "txtExaminationCode";
            this.txtExaminationCode.ReadOnly = true;
            this.txtExaminationCode.Size = new System.Drawing.Size(200, 22);
            this.txtExaminationCode.TabIndex = 7;
            this.txtExaminationCode.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(30, 322);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "Phí khám:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(30, 282);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Ghi chú:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 242);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Chẩn đoán:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 202);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Triệu chứng:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 162);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ngày khám:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Bác sĩ:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bệnh nhân:";
            // 
            // tabPagePrescription
            // 
            this.tabPagePrescription.Controls.Add(this.groupBoxPrescriptionList);
            this.tabPagePrescription.Controls.Add(this.groupBoxAddPrescription);
            this.tabPagePrescription.Location = new System.Drawing.Point(4, 25);
            this.tabPagePrescription.Name = "tabPagePrescription";
            this.tabPagePrescription.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePrescription.Size = new System.Drawing.Size(842, 471);
            this.tabPagePrescription.TabIndex = 1;
            this.tabPagePrescription.Text = "Đơn thuốc";
            this.tabPagePrescription.UseVisualStyleBackColor = true;
            // 
            // groupBoxPrescriptionList
            // 
            this.groupBoxPrescriptionList.Controls.Add(this.dgvPrescriptions);
            this.groupBoxPrescriptionList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxPrescriptionList.Location = new System.Drawing.Point(3, 150);
            this.groupBoxPrescriptionList.Name = "groupBoxPrescriptionList";
            this.groupBoxPrescriptionList.Size = new System.Drawing.Size(836, 318);
            this.groupBoxPrescriptionList.TabIndex = 1;
            this.groupBoxPrescriptionList.TabStop = false;
            this.groupBoxPrescriptionList.Text = "Danh sách thuốc đã kê";
            // 
            // dgvPrescriptions
            // 
            this.dgvPrescriptions.AllowUserToAddRows = false;
            this.dgvPrescriptions.AllowUserToDeleteRows = false;
            this.dgvPrescriptions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrescriptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescriptions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            new System.Windows.Forms.DataGridViewTextBoxColumn() {
                Name = "colMedicineName",
                HeaderText = "Thuốc",
                DataPropertyName = "MedicineName",
                ReadOnly = true
            },
            new System.Windows.Forms.DataGridViewTextBoxColumn() {
                Name = "colQuantity",
                HeaderText = "Số lượng",
                DataPropertyName = "Quantity",
                ReadOnly = true
            },
            new System.Windows.Forms.DataGridViewTextBoxColumn() {
                Name = "colDosage",
                HeaderText = "Liều dùng",
                DataPropertyName = "Dosage",
                ReadOnly = true
            },
            new System.Windows.Forms.DataGridViewTextBoxColumn() {
                Name = "colUnitPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "UnitPrice",
                ReadOnly = true,
                DefaultCellStyle = dataGridViewCellStyle1
            },
            new System.Windows.Forms.DataGridViewTextBoxColumn() {
                Name = "colTotalPrice",
                HeaderText = "Thành tiền",
                DataPropertyName = "TotalPrice",
                ReadOnly = true,
                DefaultCellStyle = dataGridViewCellStyle2
            },
            new System.Windows.Forms.DataGridViewTextBoxColumn() {
                Name = "colUsageInstructions",
                HeaderText = "Hướng dẫn",
                DataPropertyName = "UsageInstructions",
                ReadOnly = true
            }
            });
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.NullValue = null;
            this.dgvPrescriptions.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvPrescriptions_DataError);
            this.dgvPrescriptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPrescriptions.Location = new System.Drawing.Point(3, 18);
            this.dgvPrescriptions.MultiSelect = false;
            this.dgvPrescriptions.Name = "dgvPrescriptions";
            this.dgvPrescriptions.ReadOnly = true;
            this.dgvPrescriptions.RowHeadersWidth = 51;
            this.dgvPrescriptions.RowTemplate.Height = 24;
            this.dgvPrescriptions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrescriptions.Size = new System.Drawing.Size(830, 297);
            this.dgvPrescriptions.TabIndex = 0;
            // 
            // groupBoxAddPrescription
            // 
            this.groupBoxAddPrescription.Controls.Add(this.txtUsageInstructions);
            this.groupBoxAddPrescription.Controls.Add(this.label11);
            this.groupBoxAddPrescription.Controls.Add(this.txtDosage);
            this.groupBoxAddPrescription.Controls.Add(this.label10);
            this.groupBoxAddPrescription.Controls.Add(this.numQuantity);
            this.groupBoxAddPrescription.Controls.Add(this.label9);
            this.groupBoxAddPrescription.Controls.Add(this.cboMedicine);
            this.groupBoxAddPrescription.Controls.Add(this.label8);
            this.groupBoxAddPrescription.Controls.Add(this.btnRemovePrescription);
            this.groupBoxAddPrescription.Controls.Add(this.btnAddPrescription);
            this.groupBoxAddPrescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxAddPrescription.Location = new System.Drawing.Point(3, 3);
            this.groupBoxAddPrescription.Name = "groupBoxAddPrescription";
            this.groupBoxAddPrescription.Size = new System.Drawing.Size(836, 147);
            this.groupBoxAddPrescription.TabIndex = 0;
            this.groupBoxAddPrescription.TabStop = false;
            this.groupBoxAddPrescription.Text = "Thêm thuốc";
            // 
            // txtUsageInstructions
            // 
            this.txtUsageInstructions.Location = new System.Drawing.Point(500, 100);
            this.txtUsageInstructions.Name = "txtUsageInstructions";
            this.txtUsageInstructions.Size = new System.Drawing.Size(250, 22);
            this.txtUsageInstructions.TabIndex = 4;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(430, 103);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(64, 16);
            this.label11.TabIndex = 8;
            this.label11.Text = "Hướng dẫn:";
            // 
            // txtDosage
            // 
            this.txtDosage.Location = new System.Drawing.Point(500, 60);
            this.txtDosage.Name = "txtDosage";
            this.txtDosage.Size = new System.Drawing.Size(250, 22);
            this.txtDosage.TabIndex = 3;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(430, 63);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 16);
            this.label10.TabIndex = 6;
            this.label10.Text = "Liều dùng:";
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(150, 100);
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(120, 22);
            this.numQuantity.TabIndex = 2;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(30, 102);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(64, 16);
            this.label9.TabIndex = 4;
            this.label9.Text = "Số lượng:";
            // 
            // cboMedicine
            // 
            this.cboMedicine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMedicine.FormattingEnabled = true;
            this.cboMedicine.Location = new System.Drawing.Point(150, 60);
            this.cboMedicine.Name = "cboMedicine";
            this.cboMedicine.Size = new System.Drawing.Size(250, 24);
            this.cboMedicine.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(30, 63);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 16);
            this.label8.TabIndex = 2;
            this.label8.Text = "Thuốc:";
            // 
            // btnRemovePrescription
            // 
            this.btnRemovePrescription.Image = ((System.Drawing.Image)(resources.GetObject("btnRemovePrescription.Image")));
            this.btnRemovePrescription.Location = new System.Drawing.Point(750, 95);
            this.btnRemovePrescription.Name = "btnRemovePrescription";
            this.btnRemovePrescription.Size = new System.Drawing.Size(75, 30);
            this.btnRemovePrescription.TabIndex = 6;
            this.btnRemovePrescription.Text = "Xóa";
            this.btnRemovePrescription.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRemovePrescription.UseVisualStyleBackColor = true;
            this.btnRemovePrescription.Click += new System.EventHandler(this.btnRemovePrescription_Click);
            // 
            // btnAddPrescription
            // 
            this.btnAddPrescription.Image = ((System.Drawing.Image)(resources.GetObject("btnAddPrescription.Image")));
            this.btnAddPrescription.Location = new System.Drawing.Point(750, 55);
            this.btnAddPrescription.Name = "btnAddPrescription";
            this.btnAddPrescription.Size = new System.Drawing.Size(75, 30);
            this.btnAddPrescription.TabIndex = 5;
            this.btnAddPrescription.Text = "Thêm";
            this.btnAddPrescription.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddPrescription.UseVisualStyleBackColor = true;
            this.btnAddPrescription.Click += new System.EventHandler(this.btnAddPrescription_Click);
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.label13);
            this.panelButtons.Controls.Add(this.label12);
            this.panelButtons.Controls.Add(this.lblTotalAmount);
            this.panelButtons.Controls.Add(this.lblTotalMedicine);
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnSave);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 500);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(850, 60);
            this.panelButtons.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(30, 30);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(115, 18);
            this.label13.TabIndex = 5;
            this.label13.Text = "Tổng cộng:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(30, 10);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(106, 16);
            this.label12.TabIndex = 4;
            this.label12.Text = "Tổng tiền thuốc:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.ForeColor = System.Drawing.Color.Blue;
            this.lblTotalAmount.Location = new System.Drawing.Point(150, 30);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(40, 18);
            this.lblTotalAmount.TabIndex = 3;
            this.lblTotalAmount.Text = "0 đ";
            // 
            // lblTotalMedicine
            // 
            this.lblTotalMedicine.AutoSize = true;
            this.lblTotalMedicine.Location = new System.Drawing.Point(150, 10);
            this.lblTotalMedicine.Name = "lblTotalMedicine";
            this.lblTotalMedicine.Size = new System.Drawing.Size(24, 16);
            this.lblTotalMedicine.TabIndex = 2;
            this.lblTotalMedicine.Text = "0 đ";
            // 
            // btnCancel
            // 
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.Location = new System.Drawing.Point(750, 15);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 30);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.Location = new System.Drawing.Point(650, 15);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmExaminationDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 560);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelButtons);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmExaminationDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Phiếu Khám";
            this.tabControl1.ResumeLayout(false);
            this.tabPageGeneral.ResumeLayout(false);
            this.groupBoxGeneral.ResumeLayout(false);
            this.groupBoxGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numExaminationFee)).EndInit();
            this.tabPagePrescription.ResumeLayout(false);
            this.groupBoxPrescriptionList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptions)).EndInit();
            this.groupBoxAddPrescription.ResumeLayout(false);
            this.groupBoxAddPrescription.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.panelButtons.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
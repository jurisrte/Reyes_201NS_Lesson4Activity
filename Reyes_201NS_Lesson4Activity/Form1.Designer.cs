namespace Reyes_201NS_Lesson4Activity
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Layout containers
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox groupEmployeeInfo;
        private System.Windows.Forms.GroupBox groupBasicPay;
        private System.Windows.Forms.GroupBox groupHonorarium;
        private System.Windows.Forms.GroupBox groupOtherIncome;
        private System.Windows.Forms.GroupBox groupIncomeSummary;
        private System.Windows.Forms.GroupBox groupRegularDeductions;
        private System.Windows.Forms.GroupBox groupOtherDeductions;
        private System.Windows.Forms.GroupBox groupDeductionSummary;

        // Employee information controls
        private System.Windows.Forms.Label labelEmployeeNumber;
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.Label labelFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label labelMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label labelSurname;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.Label labelCivilStatus;
        private System.Windows.Forms.TextBox txtCivilStatus;
        private System.Windows.Forms.Label labelDesignation;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.Label labelDependents;
        private System.Windows.Forms.TextBox txtDependents;
        private System.Windows.Forms.Label labelPaydate;
        private System.Windows.Forms.DateTimePicker dtpPaydate;
        private System.Windows.Forms.Label labelEmployeeStatus;
        private System.Windows.Forms.TextBox txtEmployeeStatus;
        private System.Windows.Forms.Label labelDepartment;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.PictureBox pictureEmployee;
        private System.Windows.Forms.Button btnBrowsePhoto;

        // Basic pay controls
        private System.Windows.Forms.Label labelRatePerHour;
        private System.Windows.Forms.TextBox txtRatePerHour;
        private System.Windows.Forms.Label labelNoOfHours;
        private System.Windows.Forms.TextBox txtNoOfHours;
        private System.Windows.Forms.Label labelIncomePerCutOff;
        private System.Windows.Forms.TextBox txtIncomePerCutOff;

        // Honorarium controls
        private System.Windows.Forms.Label labelHonorariumRate;
        private System.Windows.Forms.TextBox txtHonorariumRate;
        private System.Windows.Forms.Label labelHonorariumHours;
        private System.Windows.Forms.TextBox txtHonorariumHours;
        private System.Windows.Forms.Label labelTotalHonorarium;
        private System.Windows.Forms.TextBox txtTotalHonorarium;

        // Other income controls
        private System.Windows.Forms.Label labelOtherRate;
        private System.Windows.Forms.TextBox txtOtherRate;
        private System.Windows.Forms.Label labelOtherHours;
        private System.Windows.Forms.TextBox txtOtherHours;
        private System.Windows.Forms.Label labelTotalOtherIncome;
        private System.Windows.Forms.TextBox txtTotalOtherIncome;

        // Income summary controls
        private System.Windows.Forms.Label labelGrossIncome;
        private System.Windows.Forms.TextBox txtGrossIncome;
        private System.Windows.Forms.Label labelNetIncome;
        private System.Windows.Forms.TextBox txtNetIncome;

        // Regular deductions
        private System.Windows.Forms.Label labelSSSContribution;
        private System.Windows.Forms.TextBox txtSSSContribution;
        private System.Windows.Forms.Label labelPhilHealthContribution;
        private System.Windows.Forms.TextBox txtPhilHealthContribution;
        private System.Windows.Forms.Label labelPagibigContribution;
        private System.Windows.Forms.TextBox txtPagibigContribution;

        // Other deductions
        private System.Windows.Forms.Label labelSSSLoan;
        private System.Windows.Forms.TextBox txtSSSLoan;
        private System.Windows.Forms.Label labelPagibigLoan;
        private System.Windows.Forms.TextBox txtPagibigLoan;
        private System.Windows.Forms.Label labelFacultySavingsDeposit;
        private System.Windows.Forms.TextBox txtFacultySavingsDeposit;
        private System.Windows.Forms.Label labelFacultySavingsLoan;
        private System.Windows.Forms.TextBox txtFacultySavingsLoan;
        private System.Windows.Forms.Label labelSalaryLoan;
        private System.Windows.Forms.TextBox txtSalaryLoan;
        private System.Windows.Forms.Label labelOtherDeduction;
        private System.Windows.Forms.ComboBox cboOtherDeduction;
        private System.Windows.Forms.TextBox txtOtherDeductionAmount;

        // Deduction summary
        private System.Windows.Forms.Label labelTotalDeductions;
        private System.Windows.Forms.TextBox txtTotalDeductions;

        // Bottom buttons
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPrintPayslip;
        private System.Windows.Forms.Button btnPreviewPayslip;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.groupEmployeeInfo = new System.Windows.Forms.GroupBox();
            this.labelEmployeeNumber = new System.Windows.Forms.Label();
            this.txtEmployeeNumber = new System.Windows.Forms.TextBox();
            this.labelFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.labelMiddleName = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.labelSurname = new System.Windows.Forms.Label();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.labelCivilStatus = new System.Windows.Forms.Label();
            this.txtCivilStatus = new System.Windows.Forms.TextBox();
            this.labelDesignation = new System.Windows.Forms.Label();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.labelDependents = new System.Windows.Forms.Label();
            this.txtDependents = new System.Windows.Forms.TextBox();
            this.labelPaydate = new System.Windows.Forms.Label();
            this.dtpPaydate = new System.Windows.Forms.DateTimePicker();
            this.labelEmployeeStatus = new System.Windows.Forms.Label();
            this.txtEmployeeStatus = new System.Windows.Forms.TextBox();
            this.labelDepartment = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.pictureEmployee = new System.Windows.Forms.PictureBox();
            this.btnBrowsePhoto = new System.Windows.Forms.Button();
            this.groupBasicPay = new System.Windows.Forms.GroupBox();
            this.labelRatePerHour = new System.Windows.Forms.Label();
            this.txtRatePerHour = new System.Windows.Forms.TextBox();
            this.labelNoOfHours = new System.Windows.Forms.Label();
            this.txtNoOfHours = new System.Windows.Forms.TextBox();
            this.labelIncomePerCutOff = new System.Windows.Forms.Label();
            this.txtIncomePerCutOff = new System.Windows.Forms.TextBox();
            this.groupHonorarium = new System.Windows.Forms.GroupBox();
            this.labelHonorariumRate = new System.Windows.Forms.Label();
            this.txtHonorariumRate = new System.Windows.Forms.TextBox();
            this.labelHonorariumHours = new System.Windows.Forms.Label();
            this.txtHonorariumHours = new System.Windows.Forms.TextBox();
            this.labelTotalHonorarium = new System.Windows.Forms.Label();
            this.txtTotalHonorarium = new System.Windows.Forms.TextBox();
            this.groupOtherIncome = new System.Windows.Forms.GroupBox();
            this.labelOtherRate = new System.Windows.Forms.Label();
            this.txtOtherRate = new System.Windows.Forms.TextBox();
            this.labelOtherHours = new System.Windows.Forms.Label();
            this.txtOtherHours = new System.Windows.Forms.TextBox();
            this.labelTotalOtherIncome = new System.Windows.Forms.Label();
            this.txtTotalOtherIncome = new System.Windows.Forms.TextBox();
            this.groupIncomeSummary = new System.Windows.Forms.GroupBox();
            this.labelGrossIncome = new System.Windows.Forms.Label();
            this.txtGrossIncome = new System.Windows.Forms.TextBox();
            this.labelNetIncome = new System.Windows.Forms.Label();
            this.txtNetIncome = new System.Windows.Forms.TextBox();
            this.groupRegularDeductions = new System.Windows.Forms.GroupBox();
            this.labelSSSContribution = new System.Windows.Forms.Label();
            this.txtSSSContribution = new System.Windows.Forms.TextBox();
            this.labelPhilHealthContribution = new System.Windows.Forms.Label();
            this.txtPhilHealthContribution = new System.Windows.Forms.TextBox();
            this.labelPagibigContribution = new System.Windows.Forms.Label();
            this.txtPagibigContribution = new System.Windows.Forms.TextBox();
            this.groupOtherDeductions = new System.Windows.Forms.GroupBox();
            this.labelSSSLoan = new System.Windows.Forms.Label();
            this.txtSSSLoan = new System.Windows.Forms.TextBox();
            this.labelPagibigLoan = new System.Windows.Forms.Label();
            this.txtPagibigLoan = new System.Windows.Forms.TextBox();
            this.labelFacultySavingsDeposit = new System.Windows.Forms.Label();
            this.txtFacultySavingsDeposit = new System.Windows.Forms.TextBox();
            this.labelFacultySavingsLoan = new System.Windows.Forms.Label();
            this.txtFacultySavingsLoan = new System.Windows.Forms.TextBox();
            this.labelSalaryLoan = new System.Windows.Forms.Label();
            this.txtSalaryLoan = new System.Windows.Forms.TextBox();
            this.labelOtherDeduction = new System.Windows.Forms.Label();
            this.cboOtherDeduction = new System.Windows.Forms.ComboBox();
            this.txtOtherDeductionAmount = new System.Windows.Forms.TextBox();
            this.groupDeductionSummary = new System.Windows.Forms.GroupBox();
            this.labelTotalDeductions = new System.Windows.Forms.Label();
            this.txtTotalDeductions = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnPrintPayslip = new System.Windows.Forms.Button();
            this.btnPreviewPayslip = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupEmployeeInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEmployee)).BeginInit();
            this.groupBasicPay.SuspendLayout();
            this.groupHonorarium.SuspendLayout();
            this.groupOtherIncome.SuspendLayout();
            this.groupIncomeSummary.SuspendLayout();
            this.groupRegularDeductions.SuspendLayout();
            this.groupOtherDeductions.SuspendLayout();
            this.groupDeductionSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(16, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(206, 21);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Lesson 4 Activity - Payslip";
            // 
            // groupEmployeeInfo
            // 
            this.groupEmployeeInfo.Controls.Add(this.labelEmployeeNumber);
            this.groupEmployeeInfo.Controls.Add(this.txtEmployeeNumber);
            this.groupEmployeeInfo.Controls.Add(this.labelFirstName);
            this.groupEmployeeInfo.Controls.Add(this.txtFirstName);
            this.groupEmployeeInfo.Controls.Add(this.labelMiddleName);
            this.groupEmployeeInfo.Controls.Add(this.txtMiddleName);
            this.groupEmployeeInfo.Controls.Add(this.labelSurname);
            this.groupEmployeeInfo.Controls.Add(this.txtSurname);
            this.groupEmployeeInfo.Controls.Add(this.labelCivilStatus);
            this.groupEmployeeInfo.Controls.Add(this.txtCivilStatus);
            this.groupEmployeeInfo.Controls.Add(this.labelDesignation);
            this.groupEmployeeInfo.Controls.Add(this.txtDesignation);
            this.groupEmployeeInfo.Controls.Add(this.labelDependents);
            this.groupEmployeeInfo.Controls.Add(this.txtDependents);
            this.groupEmployeeInfo.Controls.Add(this.labelPaydate);
            this.groupEmployeeInfo.Controls.Add(this.dtpPaydate);
            this.groupEmployeeInfo.Controls.Add(this.labelEmployeeStatus);
            this.groupEmployeeInfo.Controls.Add(this.txtEmployeeStatus);
            this.groupEmployeeInfo.Controls.Add(this.labelDepartment);
            this.groupEmployeeInfo.Controls.Add(this.txtDepartment);
            this.groupEmployeeInfo.Controls.Add(this.pictureEmployee);
            this.groupEmployeeInfo.Controls.Add(this.btnBrowsePhoto);
            this.groupEmployeeInfo.Location = new System.Drawing.Point(16, 44);
            this.groupEmployeeInfo.Name = "groupEmployeeInfo";
            this.groupEmployeeInfo.Size = new System.Drawing.Size(700, 190);
            this.groupEmployeeInfo.TabIndex = 1;
            this.groupEmployeeInfo.TabStop = false;
            this.groupEmployeeInfo.Text = "Employee Information";
            // 
            // labelEmployeeNumber
            // 
            this.labelEmployeeNumber.AutoSize = true;
            this.labelEmployeeNumber.Location = new System.Drawing.Point(16, 30);
            this.labelEmployeeNumber.Name = "labelEmployeeNumber";
            this.labelEmployeeNumber.Size = new System.Drawing.Size(96, 13);
            this.labelEmployeeNumber.TabIndex = 0;
            this.labelEmployeeNumber.Text = "Employee Number:";
            // 
            // txtEmployeeNumber
            // 
            this.txtEmployeeNumber.Location = new System.Drawing.Point(130, 26);
            this.txtEmployeeNumber.Name = "txtEmployeeNumber";
            this.txtEmployeeNumber.Size = new System.Drawing.Size(140, 20);
            this.txtEmployeeNumber.TabIndex = 1;
            // 
            // labelFirstName
            // 
            this.labelFirstName.AutoSize = true;
            this.labelFirstName.Location = new System.Drawing.Point(16, 60);
            this.labelFirstName.Name = "labelFirstName";
            this.labelFirstName.Size = new System.Drawing.Size(60, 13);
            this.labelFirstName.TabIndex = 2;
            this.labelFirstName.Text = "First Name:";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(130, 56);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(180, 20);
            this.txtFirstName.TabIndex = 3;
            // 
            // labelMiddleName
            // 
            this.labelMiddleName.AutoSize = true;
            this.labelMiddleName.Location = new System.Drawing.Point(16, 90);
            this.labelMiddleName.Name = "labelMiddleName";
            this.labelMiddleName.Size = new System.Drawing.Size(72, 13);
            this.labelMiddleName.TabIndex = 4;
            this.labelMiddleName.Text = "Middle Name:";
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Location = new System.Drawing.Point(130, 86);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(180, 20);
            this.txtMiddleName.TabIndex = 5;
            // 
            // labelSurname
            // 
            this.labelSurname.AutoSize = true;
            this.labelSurname.Location = new System.Drawing.Point(16, 120);
            this.labelSurname.Name = "labelSurname";
            this.labelSurname.Size = new System.Drawing.Size(52, 13);
            this.labelSurname.TabIndex = 6;
            this.labelSurname.Text = "Surname:";
            // 
            // txtSurname
            // 
            this.txtSurname.Location = new System.Drawing.Point(130, 116);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(180, 20);
            this.txtSurname.TabIndex = 7;
            // 
            // labelCivilStatus
            // 
            this.labelCivilStatus.AutoSize = true;
            this.labelCivilStatus.Location = new System.Drawing.Point(340, 30);
            this.labelCivilStatus.Name = "labelCivilStatus";
            this.labelCivilStatus.Size = new System.Drawing.Size(62, 13);
            this.labelCivilStatus.TabIndex = 10;
            this.labelCivilStatus.Text = "Civil Status:";
            // 
            // txtCivilStatus
            // 
            this.txtCivilStatus.Location = new System.Drawing.Point(430, 26);
            this.txtCivilStatus.Name = "txtCivilStatus";
            this.txtCivilStatus.Size = new System.Drawing.Size(150, 20);
            this.txtCivilStatus.TabIndex = 11;
            // 
            // labelDesignation
            // 
            this.labelDesignation.AutoSize = true;
            this.labelDesignation.Location = new System.Drawing.Point(340, 60);
            this.labelDesignation.Name = "labelDesignation";
            this.labelDesignation.Size = new System.Drawing.Size(66, 13);
            this.labelDesignation.TabIndex = 12;
            this.labelDesignation.Text = "Designation:";
            // 
            // txtDesignation
            // 
            this.txtDesignation.Location = new System.Drawing.Point(430, 56);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(150, 20);
            this.txtDesignation.TabIndex = 13;
            // 
            // labelDependents
            // 
            this.labelDependents.AutoSize = true;
            this.labelDependents.Location = new System.Drawing.Point(340, 90);
            this.labelDependents.Name = "labelDependents";
            this.labelDependents.Size = new System.Drawing.Size(68, 13);
            this.labelDependents.TabIndex = 14;
            this.labelDependents.Text = "Dependents:";
            // 
            // txtDependents
            // 
            this.txtDependents.Location = new System.Drawing.Point(430, 86);
            this.txtDependents.Name = "txtDependents";
            this.txtDependents.Size = new System.Drawing.Size(60, 20);
            this.txtDependents.TabIndex = 15;
            // 
            // labelPaydate
            // 
            this.labelPaydate.AutoSize = true;
            this.labelPaydate.Location = new System.Drawing.Point(340, 120);
            this.labelPaydate.Name = "labelPaydate";
            this.labelPaydate.Size = new System.Drawing.Size(49, 13);
            this.labelPaydate.TabIndex = 16;
            this.labelPaydate.Text = "Paydate:";
            // 
            // dtpPaydate
            // 
            this.dtpPaydate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPaydate.Location = new System.Drawing.Point(430, 116);
            this.dtpPaydate.Name = "dtpPaydate";
            this.dtpPaydate.Size = new System.Drawing.Size(150, 20);
            this.dtpPaydate.TabIndex = 17;
            // 
            // labelEmployeeStatus
            // 
            this.labelEmployeeStatus.AutoSize = true;
            this.labelEmployeeStatus.Location = new System.Drawing.Point(340, 150);
            this.labelEmployeeStatus.Name = "labelEmployeeStatus";
            this.labelEmployeeStatus.Size = new System.Drawing.Size(89, 13);
            this.labelEmployeeStatus.TabIndex = 18;
            this.labelEmployeeStatus.Text = "Employee Status:";
            // 
            // txtEmployeeStatus
            // 
            this.txtEmployeeStatus.Location = new System.Drawing.Point(440, 146);
            this.txtEmployeeStatus.Name = "txtEmployeeStatus";
            this.txtEmployeeStatus.Size = new System.Drawing.Size(140, 20);
            this.txtEmployeeStatus.TabIndex = 19;
            // 
            // labelDepartment
            // 
            this.labelDepartment.AutoSize = true;
            this.labelDepartment.Location = new System.Drawing.Point(18, 153);
            this.labelDepartment.Name = "labelDepartment";
            this.labelDepartment.Size = new System.Drawing.Size(65, 13);
            this.labelDepartment.TabIndex = 20;
            this.labelDepartment.Text = "Department:";
            // 
            // txtDepartment
            // 
            this.txtDepartment.Location = new System.Drawing.Point(130, 150);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(180, 20);
            this.txtDepartment.TabIndex = 21;
            // 
            // pictureEmployee
            // 
            this.pictureEmployee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureEmployee.Location = new System.Drawing.Point(600, 26);
            this.pictureEmployee.Name = "pictureEmployee";
            this.pictureEmployee.Size = new System.Drawing.Size(80, 80);
            this.pictureEmployee.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureEmployee.TabIndex = 22;
            this.pictureEmployee.TabStop = false;
            // 
            // btnBrowsePhoto
            // 
            this.btnBrowsePhoto.Location = new System.Drawing.Point(592, 116);
            this.btnBrowsePhoto.Name = "btnBrowsePhoto";
            this.btnBrowsePhoto.Size = new System.Drawing.Size(96, 27);
            this.btnBrowsePhoto.TabIndex = 23;
            this.btnBrowsePhoto.Text = "Browse";
            // 
            // groupBasicPay
            // 
            this.groupBasicPay.Controls.Add(this.labelRatePerHour);
            this.groupBasicPay.Controls.Add(this.txtRatePerHour);
            this.groupBasicPay.Controls.Add(this.labelNoOfHours);
            this.groupBasicPay.Controls.Add(this.txtNoOfHours);
            this.groupBasicPay.Controls.Add(this.labelIncomePerCutOff);
            this.groupBasicPay.Controls.Add(this.txtIncomePerCutOff);
            this.groupBasicPay.Location = new System.Drawing.Point(16, 244);
            this.groupBasicPay.Name = "groupBasicPay";
            this.groupBasicPay.Size = new System.Drawing.Size(340, 120);
            this.groupBasicPay.TabIndex = 2;
            this.groupBasicPay.TabStop = false;
            this.groupBasicPay.Text = "Basic Pay";
            // 
            // labelRatePerHour
            // 
            this.labelRatePerHour.AutoSize = true;
            this.labelRatePerHour.Location = new System.Drawing.Point(16, 30);
            this.labelRatePerHour.Name = "labelRatePerHour";
            this.labelRatePerHour.Size = new System.Drawing.Size(77, 13);
            this.labelRatePerHour.TabIndex = 0;
            this.labelRatePerHour.Text = "Rate per Hour:";
            // 
            // txtRatePerHour
            // 
            this.txtRatePerHour.Location = new System.Drawing.Point(130, 26);
            this.txtRatePerHour.Name = "txtRatePerHour";
            this.txtRatePerHour.Size = new System.Drawing.Size(120, 20);
            this.txtRatePerHour.TabIndex = 0;
            // 
            // labelNoOfHours
            // 
            this.labelNoOfHours.AutoSize = true;
            this.labelNoOfHours.Location = new System.Drawing.Point(16, 60);
            this.labelNoOfHours.Name = "labelNoOfHours";
            this.labelNoOfHours.Size = new System.Drawing.Size(70, 13);
            this.labelNoOfHours.TabIndex = 1;
            this.labelNoOfHours.Text = "No. of Hours:";
            // 
            // txtNoOfHours
            // 
            this.txtNoOfHours.Location = new System.Drawing.Point(130, 56);
            this.txtNoOfHours.Name = "txtNoOfHours";
            this.txtNoOfHours.Size = new System.Drawing.Size(120, 20);
            this.txtNoOfHours.TabIndex = 1;
            // 
            // labelIncomePerCutOff
            // 
            this.labelIncomePerCutOff.AutoSize = true;
            this.labelIncomePerCutOff.Location = new System.Drawing.Point(16, 90);
            this.labelIncomePerCutOff.Name = "labelIncomePerCutOff";
            this.labelIncomePerCutOff.Size = new System.Drawing.Size(94, 13);
            this.labelIncomePerCutOff.TabIndex = 2;
            this.labelIncomePerCutOff.Text = "Income per Cutoff:";
            // 
            // txtIncomePerCutOff
            // 
            this.txtIncomePerCutOff.Location = new System.Drawing.Point(130, 86);
            this.txtIncomePerCutOff.Name = "txtIncomePerCutOff";
            this.txtIncomePerCutOff.ReadOnly = true;
            this.txtIncomePerCutOff.Size = new System.Drawing.Size(120, 20);
            this.txtIncomePerCutOff.TabIndex = 3;
            // 
            // groupHonorarium
            // 
            this.groupHonorarium.Controls.Add(this.labelHonorariumRate);
            this.groupHonorarium.Controls.Add(this.txtHonorariumRate);
            this.groupHonorarium.Controls.Add(this.labelHonorariumHours);
            this.groupHonorarium.Controls.Add(this.txtHonorariumHours);
            this.groupHonorarium.Controls.Add(this.labelTotalHonorarium);
            this.groupHonorarium.Controls.Add(this.txtTotalHonorarium);
            this.groupHonorarium.Location = new System.Drawing.Point(16, 374);
            this.groupHonorarium.Name = "groupHonorarium";
            this.groupHonorarium.Size = new System.Drawing.Size(340, 120);
            this.groupHonorarium.TabIndex = 3;
            this.groupHonorarium.TabStop = false;
            this.groupHonorarium.Text = "Honorarium";
            // 
            // labelHonorariumRate
            // 
            this.labelHonorariumRate.AutoSize = true;
            this.labelHonorariumRate.Location = new System.Drawing.Point(16, 30);
            this.labelHonorariumRate.Name = "labelHonorariumRate";
            this.labelHonorariumRate.Size = new System.Drawing.Size(67, 13);
            this.labelHonorariumRate.TabIndex = 0;
            this.labelHonorariumRate.Text = "Rate / Hour:";
            // 
            // txtHonorariumRate
            // 
            this.txtHonorariumRate.Location = new System.Drawing.Point(130, 26);
            this.txtHonorariumRate.Name = "txtHonorariumRate";
            this.txtHonorariumRate.Size = new System.Drawing.Size(120, 20);
            this.txtHonorariumRate.TabIndex = 1;
            // 
            // labelHonorariumHours
            // 
            this.labelHonorariumHours.AutoSize = true;
            this.labelHonorariumHours.Location = new System.Drawing.Point(16, 60);
            this.labelHonorariumHours.Name = "labelHonorariumHours";
            this.labelHonorariumHours.Size = new System.Drawing.Size(70, 13);
            this.labelHonorariumHours.TabIndex = 2;
            this.labelHonorariumHours.Text = "No. of Hours:";
            // 
            // txtHonorariumHours
            // 
            this.txtHonorariumHours.Location = new System.Drawing.Point(130, 56);
            this.txtHonorariumHours.Name = "txtHonorariumHours";
            this.txtHonorariumHours.Size = new System.Drawing.Size(120, 20);
            this.txtHonorariumHours.TabIndex = 3;
            // 
            // labelTotalHonorarium
            // 
            this.labelTotalHonorarium.AutoSize = true;
            this.labelTotalHonorarium.Location = new System.Drawing.Point(16, 90);
            this.labelTotalHonorarium.Name = "labelTotalHonorarium";
            this.labelTotalHonorarium.Size = new System.Drawing.Size(91, 13);
            this.labelTotalHonorarium.TabIndex = 4;
            this.labelTotalHonorarium.Text = "Total Honorarium:";
            // 
            // txtTotalHonorarium
            // 
            this.txtTotalHonorarium.Location = new System.Drawing.Point(130, 86);
            this.txtTotalHonorarium.Name = "txtTotalHonorarium";
            this.txtTotalHonorarium.ReadOnly = true;
            this.txtTotalHonorarium.Size = new System.Drawing.Size(120, 20);
            this.txtTotalHonorarium.TabIndex = 5;
            // 
            // groupOtherIncome
            // 
            this.groupOtherIncome.Controls.Add(this.labelOtherRate);
            this.groupOtherIncome.Controls.Add(this.txtOtherRate);
            this.groupOtherIncome.Controls.Add(this.labelOtherHours);
            this.groupOtherIncome.Controls.Add(this.txtOtherHours);
            this.groupOtherIncome.Controls.Add(this.labelTotalOtherIncome);
            this.groupOtherIncome.Controls.Add(this.txtTotalOtherIncome);
            this.groupOtherIncome.Location = new System.Drawing.Point(16, 504);
            this.groupOtherIncome.Name = "groupOtherIncome";
            this.groupOtherIncome.Size = new System.Drawing.Size(340, 120);
            this.groupOtherIncome.TabIndex = 4;
            this.groupOtherIncome.TabStop = false;
            this.groupOtherIncome.Text = "Other Income";
            // 
            // labelOtherRate
            // 
            this.labelOtherRate.AutoSize = true;
            this.labelOtherRate.Location = new System.Drawing.Point(16, 30);
            this.labelOtherRate.Name = "labelOtherRate";
            this.labelOtherRate.Size = new System.Drawing.Size(67, 13);
            this.labelOtherRate.TabIndex = 0;
            this.labelOtherRate.Text = "Rate / Hour:";
            // 
            // txtOtherRate
            // 
            this.txtOtherRate.Location = new System.Drawing.Point(130, 26);
            this.txtOtherRate.Name = "txtOtherRate";
            this.txtOtherRate.Size = new System.Drawing.Size(120, 20);
            this.txtOtherRate.TabIndex = 1;
            // 
            // labelOtherHours
            // 
            this.labelOtherHours.AutoSize = true;
            this.labelOtherHours.Location = new System.Drawing.Point(16, 60);
            this.labelOtherHours.Name = "labelOtherHours";
            this.labelOtherHours.Size = new System.Drawing.Size(70, 13);
            this.labelOtherHours.TabIndex = 2;
            this.labelOtherHours.Text = "No. of Hours:";
            // 
            // txtOtherHours
            // 
            this.txtOtherHours.Location = new System.Drawing.Point(130, 56);
            this.txtOtherHours.Name = "txtOtherHours";
            this.txtOtherHours.Size = new System.Drawing.Size(120, 20);
            this.txtOtherHours.TabIndex = 3;
            // 
            // labelTotalOtherIncome
            // 
            this.labelTotalOtherIncome.AutoSize = true;
            this.labelTotalOtherIncome.Location = new System.Drawing.Point(16, 90);
            this.labelTotalOtherIncome.Name = "labelTotalOtherIncome";
            this.labelTotalOtherIncome.Size = new System.Drawing.Size(101, 13);
            this.labelTotalOtherIncome.TabIndex = 4;
            this.labelTotalOtherIncome.Text = "Total Other Income:";
            // 
            // txtTotalOtherIncome
            // 
            this.txtTotalOtherIncome.Location = new System.Drawing.Point(130, 86);
            this.txtTotalOtherIncome.Name = "txtTotalOtherIncome";
            this.txtTotalOtherIncome.ReadOnly = true;
            this.txtTotalOtherIncome.Size = new System.Drawing.Size(120, 20);
            this.txtTotalOtherIncome.TabIndex = 5;
            // 
            // groupIncomeSummary
            // 
            this.groupIncomeSummary.Controls.Add(this.labelGrossIncome);
            this.groupIncomeSummary.Controls.Add(this.txtGrossIncome);
            this.groupIncomeSummary.Controls.Add(this.labelNetIncome);
            this.groupIncomeSummary.Controls.Add(this.txtNetIncome);
            this.groupIncomeSummary.Location = new System.Drawing.Point(372, 244);
            this.groupIncomeSummary.Name = "groupIncomeSummary";
            this.groupIncomeSummary.Size = new System.Drawing.Size(344, 120);
            this.groupIncomeSummary.TabIndex = 5;
            this.groupIncomeSummary.TabStop = false;
            this.groupIncomeSummary.Text = "Income Summary";
            // 
            // labelGrossIncome
            // 
            this.labelGrossIncome.AutoSize = true;
            this.labelGrossIncome.Location = new System.Drawing.Point(18, 32);
            this.labelGrossIncome.Name = "labelGrossIncome";
            this.labelGrossIncome.Size = new System.Drawing.Size(75, 13);
            this.labelGrossIncome.TabIndex = 0;
            this.labelGrossIncome.Text = "Gross Income:";
            // 
            // txtGrossIncome
            // 
            this.txtGrossIncome.Location = new System.Drawing.Point(122, 28);
            this.txtGrossIncome.Name = "txtGrossIncome";
            this.txtGrossIncome.ReadOnly = true;
            this.txtGrossIncome.Size = new System.Drawing.Size(180, 20);
            this.txtGrossIncome.TabIndex = 1;
            // 
            // labelNetIncome
            // 
            this.labelNetIncome.AutoSize = true;
            this.labelNetIncome.Location = new System.Drawing.Point(18, 66);
            this.labelNetIncome.Name = "labelNetIncome";
            this.labelNetIncome.Size = new System.Drawing.Size(65, 13);
            this.labelNetIncome.TabIndex = 2;
            this.labelNetIncome.Text = "Net Income:";
            // 
            // txtNetIncome
            // 
            this.txtNetIncome.Location = new System.Drawing.Point(122, 62);
            this.txtNetIncome.Name = "txtNetIncome";
            this.txtNetIncome.ReadOnly = true;
            this.txtNetIncome.Size = new System.Drawing.Size(180, 20);
            this.txtNetIncome.TabIndex = 3;
            // 
            // groupRegularDeductions
            // 
            this.groupRegularDeductions.Controls.Add(this.labelSSSContribution);
            this.groupRegularDeductions.Controls.Add(this.txtSSSContribution);
            this.groupRegularDeductions.Controls.Add(this.labelPhilHealthContribution);
            this.groupRegularDeductions.Controls.Add(this.txtPhilHealthContribution);
            this.groupRegularDeductions.Controls.Add(this.labelPagibigContribution);
            this.groupRegularDeductions.Controls.Add(this.txtPagibigContribution);
            this.groupRegularDeductions.Location = new System.Drawing.Point(732, 44);
            this.groupRegularDeductions.Name = "groupRegularDeductions";
            this.groupRegularDeductions.Size = new System.Drawing.Size(360, 140);
            this.groupRegularDeductions.TabIndex = 6;
            this.groupRegularDeductions.TabStop = false;
            this.groupRegularDeductions.Text = "Regular Deductions";
            // 
            // labelSSSContribution
            // 
            this.labelSSSContribution.AutoSize = true;
            this.labelSSSContribution.Location = new System.Drawing.Point(16, 32);
            this.labelSSSContribution.Name = "labelSSSContribution";
            this.labelSSSContribution.Size = new System.Drawing.Size(90, 13);
            this.labelSSSContribution.TabIndex = 0;
            this.labelSSSContribution.Text = "SSS Contribution:";
            // 
            // txtSSSContribution
            // 
            this.txtSSSContribution.Location = new System.Drawing.Point(160, 28);
            this.txtSSSContribution.Name = "txtSSSContribution";
            this.txtSSSContribution.Size = new System.Drawing.Size(120, 20);
            this.txtSSSContribution.TabIndex = 1;
            // 
            // labelPhilHealthContribution
            // 
            this.labelPhilHealthContribution.AutoSize = true;
            this.labelPhilHealthContribution.Location = new System.Drawing.Point(16, 64);
            this.labelPhilHealthContribution.Name = "labelPhilHealthContribution";
            this.labelPhilHealthContribution.Size = new System.Drawing.Size(117, 13);
            this.labelPhilHealthContribution.TabIndex = 2;
            this.labelPhilHealthContribution.Text = "PhilHealth Contribution:";
            // 
            // txtPhilHealthContribution
            // 
            this.txtPhilHealthContribution.Location = new System.Drawing.Point(160, 60);
            this.txtPhilHealthContribution.Name = "txtPhilHealthContribution";
            this.txtPhilHealthContribution.Size = new System.Drawing.Size(120, 20);
            this.txtPhilHealthContribution.TabIndex = 3;
            // 
            // labelPagibigContribution
            // 
            this.labelPagibigContribution.AutoSize = true;
            this.labelPagibigContribution.Location = new System.Drawing.Point(16, 96);
            this.labelPagibigContribution.Name = "labelPagibigContribution";
            this.labelPagibigContribution.Size = new System.Drawing.Size(112, 13);
            this.labelPagibigContribution.TabIndex = 4;
            this.labelPagibigContribution.Text = "PAGIBIG Contribution:";
            // 
            // txtPagibigContribution
            // 
            this.txtPagibigContribution.Location = new System.Drawing.Point(160, 92);
            this.txtPagibigContribution.Name = "txtPagibigContribution";
            this.txtPagibigContribution.Size = new System.Drawing.Size(120, 20);
            this.txtPagibigContribution.TabIndex = 5;
            // 
            // groupOtherDeductions
            // 
            this.groupOtherDeductions.Controls.Add(this.labelSSSLoan);
            this.groupOtherDeductions.Controls.Add(this.txtSSSLoan);
            this.groupOtherDeductions.Controls.Add(this.labelPagibigLoan);
            this.groupOtherDeductions.Controls.Add(this.txtPagibigLoan);
            this.groupOtherDeductions.Controls.Add(this.labelFacultySavingsDeposit);
            this.groupOtherDeductions.Controls.Add(this.txtFacultySavingsDeposit);
            this.groupOtherDeductions.Controls.Add(this.labelFacultySavingsLoan);
            this.groupOtherDeductions.Controls.Add(this.txtFacultySavingsLoan);
            this.groupOtherDeductions.Controls.Add(this.labelSalaryLoan);
            this.groupOtherDeductions.Controls.Add(this.txtSalaryLoan);
            this.groupOtherDeductions.Controls.Add(this.labelOtherDeduction);
            this.groupOtherDeductions.Controls.Add(this.cboOtherDeduction);
            this.groupOtherDeductions.Controls.Add(this.txtOtherDeductionAmount);
            this.groupOtherDeductions.Location = new System.Drawing.Point(732, 194);
            this.groupOtherDeductions.Name = "groupOtherDeductions";
            this.groupOtherDeductions.Size = new System.Drawing.Size(360, 230);
            this.groupOtherDeductions.TabIndex = 7;
            this.groupOtherDeductions.TabStop = false;
            this.groupOtherDeductions.Text = "Other Deductions";
            // 
            // labelSSSLoan
            // 
            this.labelSSSLoan.AutoSize = true;
            this.labelSSSLoan.Location = new System.Drawing.Point(16, 32);
            this.labelSSSLoan.Name = "labelSSSLoan";
            this.labelSSSLoan.Size = new System.Drawing.Size(58, 13);
            this.labelSSSLoan.TabIndex = 0;
            this.labelSSSLoan.Text = "SSS Loan:";
            // 
            // txtSSSLoan
            // 
            this.txtSSSLoan.Location = new System.Drawing.Point(160, 28);
            this.txtSSSLoan.Name = "txtSSSLoan";
            this.txtSSSLoan.Size = new System.Drawing.Size(120, 20);
            this.txtSSSLoan.TabIndex = 1;
            // 
            // labelPagibigLoan
            // 
            this.labelPagibigLoan.AutoSize = true;
            this.labelPagibigLoan.Location = new System.Drawing.Point(16, 64);
            this.labelPagibigLoan.Name = "labelPagibigLoan";
            this.labelPagibigLoan.Size = new System.Drawing.Size(80, 13);
            this.labelPagibigLoan.TabIndex = 2;
            this.labelPagibigLoan.Text = "PAGIBIG Loan:";
            // 
            // txtPagibigLoan
            // 
            this.txtPagibigLoan.Location = new System.Drawing.Point(160, 60);
            this.txtPagibigLoan.Name = "txtPagibigLoan";
            this.txtPagibigLoan.Size = new System.Drawing.Size(120, 20);
            this.txtPagibigLoan.TabIndex = 3;
            // 
            // labelFacultySavingsDeposit
            // 
            this.labelFacultySavingsDeposit.AutoSize = true;
            this.labelFacultySavingsDeposit.Location = new System.Drawing.Point(16, 96);
            this.labelFacultySavingsDeposit.Name = "labelFacultySavingsDeposit";
            this.labelFacultySavingsDeposit.Size = new System.Drawing.Size(124, 13);
            this.labelFacultySavingsDeposit.TabIndex = 4;
            this.labelFacultySavingsDeposit.Text = "Faculty Savings Deposit:";
            // 
            // txtFacultySavingsDeposit
            // 
            this.txtFacultySavingsDeposit.Location = new System.Drawing.Point(160, 92);
            this.txtFacultySavingsDeposit.Name = "txtFacultySavingsDeposit";
            this.txtFacultySavingsDeposit.Size = new System.Drawing.Size(120, 20);
            this.txtFacultySavingsDeposit.TabIndex = 5;
            // 
            // labelFacultySavingsLoan
            // 
            this.labelFacultySavingsLoan.AutoSize = true;
            this.labelFacultySavingsLoan.Location = new System.Drawing.Point(16, 128);
            this.labelFacultySavingsLoan.Name = "labelFacultySavingsLoan";
            this.labelFacultySavingsLoan.Size = new System.Drawing.Size(112, 13);
            this.labelFacultySavingsLoan.TabIndex = 6;
            this.labelFacultySavingsLoan.Text = "Faculty Savings Loan:";
            // 
            // txtFacultySavingsLoan
            // 
            this.txtFacultySavingsLoan.Location = new System.Drawing.Point(160, 124);
            this.txtFacultySavingsLoan.Name = "txtFacultySavingsLoan";
            this.txtFacultySavingsLoan.Size = new System.Drawing.Size(120, 20);
            this.txtFacultySavingsLoan.TabIndex = 7;
            // 
            // labelSalaryLoan
            // 
            this.labelSalaryLoan.AutoSize = true;
            this.labelSalaryLoan.Location = new System.Drawing.Point(16, 160);
            this.labelSalaryLoan.Name = "labelSalaryLoan";
            this.labelSalaryLoan.Size = new System.Drawing.Size(66, 13);
            this.labelSalaryLoan.TabIndex = 8;
            this.labelSalaryLoan.Text = "Salary Loan:";
            // 
            // txtSalaryLoan
            // 
            this.txtSalaryLoan.Location = new System.Drawing.Point(160, 156);
            this.txtSalaryLoan.Name = "txtSalaryLoan";
            this.txtSalaryLoan.Size = new System.Drawing.Size(120, 20);
            this.txtSalaryLoan.TabIndex = 9;
            // 
            // labelOtherDeduction
            // 
            this.labelOtherDeduction.AutoSize = true;
            this.labelOtherDeduction.Location = new System.Drawing.Point(16, 192);
            this.labelOtherDeduction.Name = "labelOtherDeduction";
            this.labelOtherDeduction.Size = new System.Drawing.Size(78, 13);
            this.labelOtherDeduction.TabIndex = 10;
            this.labelOtherDeduction.Text = "Other (specify):";
            // 
            // cboOtherDeduction
            // 
            this.cboOtherDeduction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOtherDeduction.Items.AddRange(new object[] {
            "None",
            "SSS",
            "PAGIBIG",
            "Others"});
            this.cboOtherDeduction.Location = new System.Drawing.Point(160, 188);
            this.cboOtherDeduction.Name = "cboOtherDeduction";
            this.cboOtherDeduction.Size = new System.Drawing.Size(120, 21);
            this.cboOtherDeduction.TabIndex = 11;
            // 
            // txtOtherDeductionAmount
            // 
            this.txtOtherDeductionAmount.Location = new System.Drawing.Point(286, 188);
            this.txtOtherDeductionAmount.Name = "txtOtherDeductionAmount";
            this.txtOtherDeductionAmount.Size = new System.Drawing.Size(60, 20);
            this.txtOtherDeductionAmount.TabIndex = 12;
            // 
            // groupDeductionSummary
            // 
            this.groupDeductionSummary.Controls.Add(this.labelTotalDeductions);
            this.groupDeductionSummary.Controls.Add(this.txtTotalDeductions);
            this.groupDeductionSummary.Location = new System.Drawing.Point(732, 434);
            this.groupDeductionSummary.Name = "groupDeductionSummary";
            this.groupDeductionSummary.Size = new System.Drawing.Size(360, 90);
            this.groupDeductionSummary.TabIndex = 8;
            this.groupDeductionSummary.TabStop = false;
            this.groupDeductionSummary.Text = "Deduction Summary";
            // 
            // labelTotalDeductions
            // 
            this.labelTotalDeductions.AutoSize = true;
            this.labelTotalDeductions.Location = new System.Drawing.Point(16, 38);
            this.labelTotalDeductions.Name = "labelTotalDeductions";
            this.labelTotalDeductions.Size = new System.Drawing.Size(91, 13);
            this.labelTotalDeductions.TabIndex = 0;
            this.labelTotalDeductions.Text = "Total Deductions:";
            // 
            // txtTotalDeductions
            // 
            this.txtTotalDeductions.Location = new System.Drawing.Point(160, 34);
            this.txtTotalDeductions.Name = "txtTotalDeductions";
            this.txtTotalDeductions.ReadOnly = true;
            this.txtTotalDeductions.Size = new System.Drawing.Size(120, 20);
            this.txtTotalDeductions.TabIndex = 1;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(372, 530);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(100, 28);
            this.btnCalculate.TabIndex = 2;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(370, 570);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 28);
            this.btnNew.TabIndex = 3;
            this.btnNew.Text = "New";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(480, 570);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            // 
            // btnPrintPayslip
            // 
            this.btnPrintPayslip.Location = new System.Drawing.Point(590, 570);
            this.btnPrintPayslip.Name = "btnPrintPayslip";
            this.btnPrintPayslip.Size = new System.Drawing.Size(120, 28);
            this.btnPrintPayslip.TabIndex = 5;
            this.btnPrintPayslip.Text = "Print Payslip";
            // 
            // btnPreviewPayslip
            // 
            this.btnPreviewPayslip.Location = new System.Drawing.Point(720, 570);
            this.btnPreviewPayslip.Name = "btnPreviewPayslip";
            this.btnPreviewPayslip.Size = new System.Drawing.Size(140, 28);
            this.btnPreviewPayslip.TabIndex = 6;
            this.btnPreviewPayslip.Text = "Preview Payslip Details";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(870, 570);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 28);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Exit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1120, 640);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.groupEmployeeInfo);
            this.Controls.Add(this.groupBasicPay);
            this.Controls.Add(this.groupHonorarium);
            this.Controls.Add(this.groupOtherIncome);
            this.Controls.Add(this.groupIncomeSummary);
            this.Controls.Add(this.groupRegularDeductions);
            this.Controls.Add(this.groupOtherDeductions);
            this.Controls.Add(this.groupDeductionSummary);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnPrintPayslip);
            this.Controls.Add(this.btnPreviewPayslip);
            this.Controls.Add(this.btnExit);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lesson 4 Activity - Payslip";
            this.groupEmployeeInfo.ResumeLayout(false);
            this.groupEmployeeInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEmployee)).EndInit();
            this.groupBasicPay.ResumeLayout(false);
            this.groupBasicPay.PerformLayout();
            this.groupHonorarium.ResumeLayout(false);
            this.groupHonorarium.PerformLayout();
            this.groupOtherIncome.ResumeLayout(false);
            this.groupOtherIncome.PerformLayout();
            this.groupIncomeSummary.ResumeLayout(false);
            this.groupIncomeSummary.PerformLayout();
            this.groupRegularDeductions.ResumeLayout(false);
            this.groupRegularDeductions.PerformLayout();
            this.groupOtherDeductions.ResumeLayout(false);
            this.groupOtherDeductions.PerformLayout();
            this.groupDeductionSummary.ResumeLayout(false);
            this.groupDeductionSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}


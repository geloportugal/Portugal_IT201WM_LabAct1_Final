namespace SmartParkingSystem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbVehicleReg = new System.Windows.Forms.GroupBox();
            this.txtAssignedSlot = new System.Windows.Forms.TextBox();
            this.lblAssignedSlot = new System.Windows.Forms.Label();
            this.txtHoursParked = new System.Windows.Forms.TextBox();
            this.lblHoursParked = new System.Windows.Forms.Label();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.lblPlateNumber = new System.Windows.Forms.Label();
            this.gbActions = new System.Windows.Forms.GroupBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnRegisterVehicle = new System.Windows.Forms.Button();
            this.gbParkingStatus = new System.Windows.Forms.GroupBox();
            this.pnlParkingStatus = new System.Windows.Forms.Panel();
            this.gbCurrentTransaction = new System.Windows.Forms.GroupBox();
            this.lblTransOvertime = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTransSlot = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblTransDuration = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTransInfo = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTransPlate = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbFeeCalc = new System.Windows.Forms.GroupBox();
            this.lblTotalFee = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblServiceCharge = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblStandardFee = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.gbPayments = new System.Windows.Forms.GroupBox();
            this.btnClearForm = new System.Windows.Forms.Button();
            this.btnGenerateReceipt = new System.Windows.Forms.Button();
            this.btnProcessPayment = new System.Windows.Forms.Button();
            this.rtbReceipt = new System.Windows.Forms.RichTextBox();
            this.txtChange = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPayAmount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbDiscount = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.gbVehicleReg.SuspendLayout();
            this.gbActions.SuspendLayout();
            this.gbParkingStatus.SuspendLayout();
            this.gbCurrentTransaction.SuspendLayout();
            this.gbFeeCalc.SuspendLayout();
            this.gbPayments.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbVehicleReg
            // 
            this.gbVehicleReg.Controls.Add(this.txtAssignedSlot);
            this.gbVehicleReg.Controls.Add(this.lblAssignedSlot);
            this.gbVehicleReg.Controls.Add(this.txtHoursParked);
            this.gbVehicleReg.Controls.Add(this.lblHoursParked);
            this.gbVehicleReg.Controls.Add(this.cmbVehicleType);
            this.gbVehicleReg.Controls.Add(this.lblVehicleType);
            this.gbVehicleReg.Controls.Add(this.txtPlateNumber);
            this.gbVehicleReg.Controls.Add(this.lblPlateNumber);
            this.gbVehicleReg.Location = new System.Drawing.Point(12, 12);
            this.gbVehicleReg.Name = "gbVehicleReg";
            this.gbVehicleReg.Size = new System.Drawing.Size(180, 240);
            this.gbVehicleReg.TabIndex = 0;
            this.gbVehicleReg.TabStop = false;
            this.gbVehicleReg.Text = "Vehicle Registration";
            // 
            // txtAssignedSlot
            // 
            this.txtAssignedSlot.Location = new System.Drawing.Point(15, 196);
            this.txtAssignedSlot.Name = "txtAssignedSlot";
            this.txtAssignedSlot.Size = new System.Drawing.Size(148, 22);
            this.txtAssignedSlot.TabIndex = 7;
            // 
            // lblAssignedSlot
            // 
            this.lblAssignedSlot.AutoSize = true;
            this.lblAssignedSlot.Location = new System.Drawing.Point(12, 177);
            this.lblAssignedSlot.Name = "lblAssignedSlot";
            this.lblAssignedSlot.Size = new System.Drawing.Size(90, 16);
            this.lblAssignedSlot.TabIndex = 6;
            this.lblAssignedSlot.Text = "Assigned Slot";
            // 
            // txtHoursParked
            // 
            this.txtHoursParked.Location = new System.Drawing.Point(15, 146);
            this.txtHoursParked.Name = "txtHoursParked";
            this.txtHoursParked.Size = new System.Drawing.Size(148, 22);
            this.txtHoursParked.TabIndex = 5;
            // 
            // lblHoursParked
            // 
            this.lblHoursParked.AutoSize = true;
            this.lblHoursParked.Location = new System.Drawing.Point(12, 127);
            this.lblHoursParked.Name = "lblHoursParked";
            this.lblHoursParked.Size = new System.Drawing.Size(90, 16);
            this.lblHoursParked.TabIndex = 4;
            this.lblHoursParked.Text = "Hours Parked";
            // 
            // cmbVehicleType
            // 
            this.cmbVehicleType.FormattingEnabled = true;
            this.cmbVehicleType.Items.AddRange(new object[] {
            "Car",
            "Motorcycle",
            "Van"});
            this.cmbVehicleType.Location = new System.Drawing.Point(15, 96);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(148, 24);
            this.cmbVehicleType.TabIndex = 3;
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.AutoSize = true;
            this.lblVehicleType.Location = new System.Drawing.Point(12, 77);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(87, 16);
            this.lblVehicleType.TabIndex = 2;
            this.lblVehicleType.Text = "Vehicle Type";
            // 
            // txtPlateNumber
            // 
            this.txtPlateNumber.Location = new System.Drawing.Point(15, 46);
            this.txtPlateNumber.Name = "txtPlateNumber";
            this.txtPlateNumber.Size = new System.Drawing.Size(148, 22);
            this.txtPlateNumber.TabIndex = 1;
            // 
            // lblPlateNumber
            // 
            this.lblPlateNumber.AutoSize = true;
            this.lblPlateNumber.Location = new System.Drawing.Point(12, 27);
            this.lblPlateNumber.Name = "lblPlateNumber";
            this.lblPlateNumber.Size = new System.Drawing.Size(89, 16);
            this.lblPlateNumber.TabIndex = 0;
            this.lblPlateNumber.Text = "Plate Number";
            // 
            // gbActions
            // 
            this.gbActions.Controls.Add(this.btnUpdateStatus);
            this.gbActions.Controls.Add(this.btnRegisterVehicle);
            this.gbActions.Location = new System.Drawing.Point(12, 258);
            this.gbActions.Name = "gbActions";
            this.gbActions.Size = new System.Drawing.Size(180, 137);
            this.gbActions.TabIndex = 1;
            this.gbActions.TabStop = false;
            this.gbActions.Text = "Actions";
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Location = new System.Drawing.Point(15, 85);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(148, 30);
            this.btnUpdateStatus.TabIndex = 1;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            // 
            // btnRegisterVehicle
            // 
            this.btnRegisterVehicle.Location = new System.Drawing.Point(15, 36);
            this.btnRegisterVehicle.Name = "btnRegisterVehicle";
            this.btnRegisterVehicle.Size = new System.Drawing.Size(148, 30);
            this.btnRegisterVehicle.TabIndex = 0;
            this.btnRegisterVehicle.Text = "Register Vehicle";
            this.btnRegisterVehicle.UseVisualStyleBackColor = true;
            this.btnRegisterVehicle.Click += new System.EventHandler(this.btnRegisterVehicle_Click);
            // 
            // gbParkingStatus
            // 
            this.gbParkingStatus.Controls.Add(this.pnlParkingStatus);
            this.gbParkingStatus.Location = new System.Drawing.Point(211, 12);
            this.gbParkingStatus.Name = "gbParkingStatus";
            this.gbParkingStatus.Size = new System.Drawing.Size(415, 504);
            this.gbParkingStatus.TabIndex = 2;
            this.gbParkingStatus.TabStop = false;
            this.gbParkingStatus.Text = "Parking Status";
            // 
            // pnlParkingStatus
            // 
            this.pnlParkingStatus.Location = new System.Drawing.Point(15, 27);
            this.pnlParkingStatus.Name = "pnlParkingStatus";
            this.pnlParkingStatus.Size = new System.Drawing.Size(387, 471);
            this.pnlParkingStatus.TabIndex = 0;
            // 
            // gbCurrentTransaction
            // 
            this.gbCurrentTransaction.Controls.Add(this.lblTransOvertime);
            this.gbCurrentTransaction.Controls.Add(this.label9);
            this.gbCurrentTransaction.Controls.Add(this.lblTransSlot);
            this.gbCurrentTransaction.Controls.Add(this.label7);
            this.gbCurrentTransaction.Controls.Add(this.lblTransDuration);
            this.gbCurrentTransaction.Controls.Add(this.label5);
            this.gbCurrentTransaction.Controls.Add(this.lblTransInfo);
            this.gbCurrentTransaction.Controls.Add(this.label3);
            this.gbCurrentTransaction.Controls.Add(this.lblTransPlate);
            this.gbCurrentTransaction.Controls.Add(this.label1);
            this.gbCurrentTransaction.Location = new System.Drawing.Point(662, 12);
            this.gbCurrentTransaction.Name = "gbCurrentTransaction";
            this.gbCurrentTransaction.Size = new System.Drawing.Size(200, 182);
            this.gbCurrentTransaction.TabIndex = 3;
            this.gbCurrentTransaction.TabStop = false;
            this.gbCurrentTransaction.Text = "Current Transaction";
            // 
            // lblTransOvertime
            // 
            this.lblTransOvertime.AutoSize = true;
            this.lblTransOvertime.Location = new System.Drawing.Point(111, 146);
            this.lblTransOvertime.Name = "lblTransOvertime";
            this.lblTransOvertime.Size = new System.Drawing.Size(11, 16);
            this.lblTransOvertime.TabIndex = 9;
            this.lblTransOvertime.Text = "-";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(14, 146);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 16);
            this.label9.TabIndex = 8;
            this.label9.Text = "Overtime Fee";
            // 
            // lblTransSlot
            // 
            this.lblTransSlot.AutoSize = true;
            this.lblTransSlot.Location = new System.Drawing.Point(111, 117);
            this.lblTransSlot.Name = "lblTransSlot";
            this.lblTransSlot.Size = new System.Drawing.Size(11, 16);
            this.lblTransSlot.TabIndex = 7;
            this.lblTransSlot.Text = "-";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(14, 117);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(30, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "Slot";
            // 
            // lblTransDuration
            // 
            this.lblTransDuration.AutoSize = true;
            this.lblTransDuration.Location = new System.Drawing.Point(111, 86);
            this.lblTransDuration.Name = "lblTransDuration";
            this.lblTransDuration.Size = new System.Drawing.Size(11, 16);
            this.lblTransDuration.TabIndex = 5;
            this.lblTransDuration.Text = "-";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 86);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Duration";
            // 
            // lblTransInfo
            // 
            this.lblTransInfo.AutoSize = true;
            this.lblTransInfo.Location = new System.Drawing.Point(111, 58);
            this.lblTransInfo.Name = "lblTransInfo";
            this.lblTransInfo.Size = new System.Drawing.Size(11, 16);
            this.lblTransInfo.TabIndex = 3;
            this.lblTransInfo.Text = "-";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Vehicle Info";
            // 
            // lblTransPlate
            // 
            this.lblTransPlate.AutoSize = true;
            this.lblTransPlate.Location = new System.Drawing.Point(111, 29);
            this.lblTransPlate.Name = "lblTransPlate";
            this.lblTransPlate.Size = new System.Drawing.Size(11, 16);
            this.lblTransPlate.TabIndex = 1;
            this.lblTransPlate.Text = "-";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Plate Number";
            // 
            // gbFeeCalc
            // 
            this.gbFeeCalc.Controls.Add(this.lblTotalFee);
            this.gbFeeCalc.Controls.Add(this.label8);
            this.gbFeeCalc.Controls.Add(this.lblServiceCharge);
            this.gbFeeCalc.Controls.Add(this.label10);
            this.gbFeeCalc.Controls.Add(this.lblStandardFee);
            this.gbFeeCalc.Controls.Add(this.label12);
            this.gbFeeCalc.Location = new System.Drawing.Point(662, 213);
            this.gbFeeCalc.Name = "gbFeeCalc";
            this.gbFeeCalc.Size = new System.Drawing.Size(200, 127);
            this.gbFeeCalc.TabIndex = 4;
            this.gbFeeCalc.TabStop = false;
            this.gbFeeCalc.Text = "Fee Calculation";
            // 
            // lblTotalFee
            // 
            this.lblTotalFee.AutoSize = true;
            this.lblTotalFee.Location = new System.Drawing.Point(125, 89);
            this.lblTotalFee.Name = "lblTotalFee";
            this.lblTotalFee.Size = new System.Drawing.Size(11, 16);
            this.lblTotalFee.TabIndex = 5;
            this.lblTotalFee.Text = "-";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(14, 89);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(38, 16);
            this.label8.TabIndex = 4;
            this.label8.Text = "Total";
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.AutoSize = true;
            this.lblServiceCharge.Location = new System.Drawing.Point(125, 61);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(11, 16);
            this.lblServiceCharge.TabIndex = 3;
            this.lblServiceCharge.Text = "-";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(14, 61);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(100, 16);
            this.label10.TabIndex = 2;
            this.label10.Text = "Service Charge";
            // 
            // lblStandardFee
            // 
            this.lblStandardFee.AutoSize = true;
            this.lblStandardFee.Location = new System.Drawing.Point(125, 32);
            this.lblStandardFee.Name = "lblStandardFee";
            this.lblStandardFee.Size = new System.Drawing.Size(11, 16);
            this.lblStandardFee.TabIndex = 1;
            this.lblStandardFee.Text = "-";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(14, 32);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 16);
            this.label12.TabIndex = 0;
            this.label12.Text = "Standard Fee";
            // 
            // gbPayments
            // 
            this.gbPayments.Controls.Add(this.btnClearForm);
            this.gbPayments.Controls.Add(this.btnGenerateReceipt);
            this.gbPayments.Controls.Add(this.btnProcessPayment);
            this.gbPayments.Controls.Add(this.rtbReceipt);
            this.gbPayments.Controls.Add(this.txtChange);
            this.gbPayments.Controls.Add(this.label4);
            this.gbPayments.Controls.Add(this.txtPayAmount);
            this.gbPayments.Controls.Add(this.label2);
            this.gbPayments.Controls.Add(this.cmbDiscount);
            this.gbPayments.Controls.Add(this.label6);
            this.gbPayments.Location = new System.Drawing.Point(881, 12);
            this.gbPayments.Name = "gbPayments";
            this.gbPayments.Size = new System.Drawing.Size(205, 383);
            this.gbPayments.TabIndex = 5;
            this.gbPayments.TabStop = false;
            this.gbPayments.Text = "Payments and Receipts";
            // 
            // btnClearForm
            // 
            this.btnClearForm.Location = new System.Drawing.Point(16, 342);
            this.btnClearForm.Name = "btnClearForm";
            this.btnClearForm.Size = new System.Drawing.Size(174, 28);
            this.btnClearForm.TabIndex = 13;
            this.btnClearForm.Text = "Clear Form";
            this.btnClearForm.UseVisualStyleBackColor = true;
            this.btnClearForm.Click += new System.EventHandler(this.btnClearForm_Click);
            // 
            // btnGenerateReceipt
            // 
            this.btnGenerateReceipt.Location = new System.Drawing.Point(16, 308);
            this.btnGenerateReceipt.Name = "btnGenerateReceipt";
            this.btnGenerateReceipt.Size = new System.Drawing.Size(174, 28);
            this.btnGenerateReceipt.TabIndex = 12;
            this.btnGenerateReceipt.Text = "Generate Receipt";
            this.btnGenerateReceipt.UseVisualStyleBackColor = true;
            this.btnGenerateReceipt.Click += new System.EventHandler(this.btnGenerateReceipt_Click);
            // 
            // btnProcessPayment
            // 
            this.btnProcessPayment.Location = new System.Drawing.Point(16, 274);
            this.btnProcessPayment.Name = "btnProcessPayment";
            this.btnProcessPayment.Size = new System.Drawing.Size(174, 28);
            this.btnProcessPayment.TabIndex = 11;
            this.btnProcessPayment.Text = "Process Payment";
            this.btnProcessPayment.UseVisualStyleBackColor = true;
            this.btnProcessPayment.Click += new System.EventHandler(this.btnProcessPayment_Click);
            // 
            // rtbReceipt
            // 
            this.rtbReceipt.Location = new System.Drawing.Point(16, 122);
            this.rtbReceipt.Name = "rtbReceipt";
            this.rtbReceipt.Size = new System.Drawing.Size(174, 142);
            this.rtbReceipt.TabIndex = 10;
            this.rtbReceipt.Text = "";
            // 
            // txtChange
            // 
            this.txtChange.Location = new System.Drawing.Point(92, 83);
            this.txtChange.Name = "txtChange";
            this.txtChange.Size = new System.Drawing.Size(98, 22);
            this.txtChange.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Change";
            // 
            // txtPayAmount
            // 
            this.txtPayAmount.Location = new System.Drawing.Point(92, 55);
            this.txtPayAmount.Name = "txtPayAmount";
            this.txtPayAmount.Size = new System.Drawing.Size(98, 22);
            this.txtPayAmount.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Pay Amount";
            // 
            // cmbDiscount
            // 
            this.cmbDiscount.FormattingEnabled = true;
            this.cmbDiscount.Items.AddRange(new object[] {
            "None",
            "Employee",
            "Senior Citizen"});
            this.cmbDiscount.Location = new System.Drawing.Point(92, 26);
            this.cmbDiscount.Name = "cmbDiscount";
            this.cmbDiscount.Size = new System.Drawing.Size(98, 24);
            this.cmbDiscount.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 29);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 16);
            this.label6.TabIndex = 4;
            this.label6.Text = "Discount";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1106, 528);
            this.Controls.Add(this.gbPayments);
            this.Controls.Add(this.gbFeeCalc);
            this.Controls.Add(this.gbCurrentTransaction);
            this.Controls.Add(this.gbParkingStatus);
            this.Controls.Add(this.gbActions);
            this.Controls.Add(this.gbVehicleReg);
            this.Name = "Form1";
            this.Text = "Smart Parking Management System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbVehicleReg.ResumeLayout(false);
            this.gbVehicleReg.PerformLayout();
            this.gbActions.ResumeLayout(false);
            this.gbParkingStatus.ResumeLayout(false);
            this.gbCurrentTransaction.ResumeLayout(false);
            this.gbCurrentTransaction.PerformLayout();
            this.gbFeeCalc.ResumeLayout(false);
            this.gbFeeCalc.PerformLayout();
            this.gbPayments.ResumeLayout(false);
            this.gbPayments.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbVehicleReg;
        private System.Windows.Forms.TextBox txtAssignedSlot;
        private System.Windows.Forms.Label lblAssignedSlot;
        private System.Windows.Forms.TextBox txtHoursParked;
        private System.Windows.Forms.Label lblHoursParked;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.Label lblVehicleType;
        private System.Windows.Forms.TextBox txtPlateNumber;
        private System.Windows.Forms.Label lblPlateNumber;
        private System.Windows.Forms.GroupBox gbActions;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnRegisterVehicle;
        private System.Windows.Forms.GroupBox gbParkingStatus;
        private System.Windows.Forms.Panel pnlParkingStatus;
        private System.Windows.Forms.GroupBox gbCurrentTransaction;
        private System.Windows.Forms.Label lblTransPlate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTransOvertime;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblTransSlot;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblTransDuration;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTransInfo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbFeeCalc;
        private System.Windows.Forms.Label lblTotalFee;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblServiceCharge;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblStandardFee;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox gbPayments;
        private System.Windows.Forms.RichTextBox rtbReceipt;
        private System.Windows.Forms.TextBox txtChange;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPayAmount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbDiscount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnClearForm;
        private System.Windows.Forms.Button btnGenerateReceipt;
        private System.Windows.Forms.Button btnProcessPayment;
    }
}
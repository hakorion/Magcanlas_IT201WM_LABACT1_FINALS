using System.Drawing;
using System.Windows.Forms;

namespace SmartParkingSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpRegistration = new System.Windows.Forms.GroupBox();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.txtSlot = new System.Windows.Forms.TextBox();
            this.pnlParkingStatus = new System.Windows.Forms.GroupBox();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.grpTransaction = new System.Windows.Forms.GroupBox();
            this.lblValPlate = new System.Windows.Forms.Label();
            this.lblValType = new System.Windows.Forms.Label();
            this.lblValDuration = new System.Windows.Forms.Label();
            this.lblValSlot = new System.Windows.Forms.Label();
            this.lblValOvertime = new System.Windows.Forms.Label();
            this.grpFeeCalc = new System.Windows.Forms.GroupBox();
            this.lblValStandard = new System.Windows.Forms.Label();
            this.lblValService = new System.Windows.Forms.Label();
            this.lblValTotal = new System.Windows.Forms.Label();
            this.grpPayments = new System.Windows.Forms.GroupBox();
            this.cmbDiscount = new System.Windows.Forms.ComboBox();
            this.txtPayAmount = new System.Windows.Forms.TextBox();
            this.txtChange = new System.Windows.Forms.TextBox();
            this.txtReceipt = new System.Windows.Forms.TextBox();
            this.btnProcess = new System.Windows.Forms.Button();
            this.btnReceipt = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(1000, 560);
            this.Text = "Smart Parking Management System";

            // Registration 
            this.grpRegistration.Text = "Vehicle Registration";
            this.grpRegistration.SetBounds(12, 12, 180, 240);
            AddDesc(grpRegistration, "Plate Number", 25);
            txtPlate.SetBounds(15, 45, 150, 23);
            AddDesc(grpRegistration, "Vehicle Type", 75);
            cmbType.SetBounds(15, 95, 150, 23);
            cmbType.Items.AddRange(new object[] { "Motorcycle", "Car", "Van" });
            AddDesc(grpRegistration, "Hours Parked", 125);
            txtHours.SetBounds(15, 145, 150, 23);
            AddDesc(grpRegistration, "Assigned Slot", 175);
            txtSlot.SetBounds(15, 195, 150, 23);
            grpRegistration.Controls.AddRange(new Control[] { txtPlate, cmbType, txtHours, txtSlot });

            // Actions 
            this.grpActions.Text = "Actions";
            this.grpActions.SetBounds(12, 260, 180, 140);
            btnRegister.Text = "Register Vehicle";
            btnRegister.SetBounds(15, 30, 150, 40);
            btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            btnUpdate.Text = "Update Status";
            btnUpdate.SetBounds(15, 80, 150, 40);
            btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            grpActions.Controls.AddRange(new Control[] { btnRegister, btnUpdate });

            // Parking Status 
            this.pnlParkingStatus.Text = "Parking Status";
            this.pnlParkingStatus.SetBounds(205, 12, 280, 430);

            // Current Transaction 
            this.grpTransaction.Text = "Current Transaction";
            this.grpTransaction.SetBounds(500, 12, 200, 160);
            AddDesc(grpTransaction, "Plate Number", 25);
            AddDesc(grpTransaction, "Vehicle Info", 50);
            AddDesc(grpTransaction, "Duration", 75);
            AddDesc(grpTransaction, "Slot", 100);
            AddDesc(grpTransaction, "Overtime Fee", 125);
            lblValPlate.SetBounds(100, 25, 80, 20);
            lblValType.SetBounds(100, 50, 80, 20);
            lblValDuration.SetBounds(100, 75, 80, 20);
            lblValSlot.SetBounds(100, 100, 80, 20);
            lblValOvertime.SetBounds(100, 125, 80, 20);
            grpTransaction.Controls.AddRange(new Control[] { lblValPlate, lblValType, lblValDuration, lblValSlot, lblValOvertime });

            // Fee Calculation 
            this.grpFeeCalc.Text = "Fee Calculation";
            this.grpFeeCalc.SetBounds(500, 180, 200, 110);
            AddDesc(grpFeeCalc, "Standard Fee", 25);
            AddDesc(grpFeeCalc, "Service Charge", 50);
            AddDesc(grpFeeCalc, "Total", 75);
            lblValStandard.SetBounds(100, 25, 80, 20);
            lblValService.SetBounds(100, 50, 80, 20);
            lblValTotal.SetBounds(100, 75, 80, 20);
            grpFeeCalc.Controls.AddRange(new Control[] { lblValStandard, lblValService, lblValTotal });

            // Payments 
            this.grpPayments.Text = "Payments and Receipts";
            this.grpPayments.SetBounds(715, 12, 260, 500);
            AddDesc(grpPayments, "Discount", 25);
            cmbDiscount.SetBounds(120, 25, 120, 23);
            cmbDiscount.Items.AddRange(new object[] { "None", "Employee", "Senior" });
            AddDesc(grpPayments, "Pay Amount", 55);
            txtPayAmount.SetBounds(120, 55, 120, 23);
            AddDesc(grpPayments, "Change", 85);
            txtChange.SetBounds(120, 85, 120, 23);
            txtReceipt.Multiline = true;
            txtReceipt.SetBounds(15, 120, 230, 230);
            btnProcess.Text = "Process Payment";
            btnProcess.SetBounds(15, 360, 230, 35);
            btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            btnReceipt.Text = "Generate Receipt";
            btnReceipt.SetBounds(15, 400, 230, 35);
            btnReceipt.Click += new System.EventHandler(this.btnReceipt_Click);
            btnClear.Text = "Clear Form";
            btnClear.SetBounds(15, 440, 230, 35);
            btnClear.Click += new System.EventHandler(this.btnClear_Click);
            grpPayments.Controls.AddRange(new Control[] { cmbDiscount, txtPayAmount, txtChange, txtReceipt, btnProcess, btnReceipt, btnClear });

            this.Controls.AddRange(new Control[] { grpRegistration, pnlParkingStatus, grpActions, grpTransaction, grpFeeCalc, grpPayments });
            this.ResumeLayout(false);
        }

        private void AddDesc(GroupBox g, string t, int y)
        {
            g.Controls.Add(new Label { Text = t, Location = new Point(15, y), AutoSize = true });
        }

        private System.Windows.Forms.GroupBox grpRegistration, pnlParkingStatus, grpActions, grpTransaction, grpFeeCalc, grpPayments;
        private System.Windows.Forms.TextBox txtPlate, txtHours, txtSlot, txtPayAmount, txtChange, txtReceipt;
        private System.Windows.Forms.ComboBox cmbType, cmbDiscount;
        private System.Windows.Forms.Button btnRegister, btnUpdate, btnProcess, btnReceipt, btnClear;
        private System.Windows.Forms.Label lblValPlate, lblValType, lblValDuration, lblValSlot, lblValOvertime, lblValStandard, lblValService, lblValTotal;
    }
}
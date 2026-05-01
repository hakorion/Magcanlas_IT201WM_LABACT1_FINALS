using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartParkingSystem
{
    
    public class Vehicle
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int HoursParked { get; set; }
        public string SlotNumber { get; set; }
        public string DiscountType { get; set; }

        public Vehicle(string plate, string type, int hours, string slot, string discount)
        {
            PlateNumber = plate;
            VehicleType = type;
            HoursParked = hours;
            SlotNumber = slot;
            DiscountType = discount;
        }

    
        public double CalculateFee(out double baseFee, out double overtimeFee, out double serviceCharge)
        {
            double rate = 50; 
            if (VehicleType == "Motorcycle") rate = 30;
            else if (VehicleType == "Van") rate = 70;

            serviceCharge = 20;
            baseFee = rate * HoursParked;

            // Overtime fee 
            overtimeFee = (HoursParked > 8) ? 30 : 0;

            double total = baseFee + serviceCharge + overtimeFee;

            
            if (DiscountType == "Senior" || DiscountType == "Employee")
            {
                total *= 0.8;
            }

            return total;
        }
    }

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeParkingGrid();
        }

      
        private void InitializeParkingGrid()
        {
            char[] rows = { 'A', 'B', 'C', 'D', 'E', 'F', 'G' };
            for (int r = 0; r < rows.Length; r++)
            {
                for (int c = 1; c <= 5; c++)
                {
                    Button btn = new Button
                    {
                        Text = $"{rows[r]}{c}",
                        Name = $"btn{rows[r]}{c}",
                        Size = new Size(40, 35),
                        Location = new Point(15 + (c - 1) * 50, 25 + r * 45),
                        BackColor = Color.Lime,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold)
                    };
                    pnlParkingStatus.Controls.Add(btn);
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                Vehicle v = new Vehicle(txtPlate.Text, cmbType.Text, int.Parse(txtHours.Text), txtSlot.Text.ToUpper(), cmbDiscount.Text);

                double bFee, oFee, sCharge;
                double total = v.CalculateFee(out bFee, out oFee, out sCharge);

                // Update Transaction 
                lblValPlate.Text = v.PlateNumber;
                lblValType.Text = v.VehicleType;
                lblValDuration.Text = v.HoursParked + " hrs";
                lblValSlot.Text = v.SlotNumber;
                lblValOvertime.Text = "P" + oFee.ToString();
                lblValStandard.Text = "P" + bFee.ToString();
                lblValService.Text = "P" + sCharge.ToString();
                lblValTotal.Text = "P" + total.ToString("N2");

            
                Control[] found = pnlParkingStatus.Controls.Find("btn" + v.SlotNumber, true);
                if (found.Length > 0)
                {
                    found[0].BackColor = Color.Red;
                    found[0].Text = v.PlateNumber;
                    found[0].ForeColor = Color.White;
                }
            }
            catch { MessageBox.Show("Please ensure all fields are filled correctly."); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string slotToReset = txtSlot.Text.ToUpper().Trim();
            Control[] found = pnlParkingStatus.Controls.Find("btn" + slotToReset, true);

            if (found.Length > 0)
            {
                Button btn = (Button)found[0];
                btn.BackColor = Color.Lime;
                btn.ForeColor = Color.Black;
                btn.Text = slotToReset;
                MessageBox.Show($"Slot {slotToReset} is now Available.");
            }
            else { MessageBox.Show("Invalid Slot."); }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            string totalStr = lblValTotal.Text.Replace("P", "").Trim();
            if (double.TryParse(totalStr, out double total) && double.TryParse(txtPayAmount.Text, out double pay))
            {
                if (pay >= total)
                {
                    txtChange.Text = "P" + (pay - total).ToString("N2");
                }
                else { MessageBox.Show("Insufficient Funds."); }
            }
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtChange.Text)) { MessageBox.Show("Process payment first."); return; }

            txtReceipt.Text = "******** PARKING RECEIPT ********\r\n" +
                              $"Plate: {lblValPlate.Text}\r\n" +
                              $"Slot: {lblValSlot.Text}\r\n" +
                              $"Duration: {lblValDuration.Text}\r\n" +
                              $"Total: {lblValTotal.Text}\r\n" +
                              $"Change: {txtChange.Text}\r\n" +
                              "*********************************";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlate.Clear(); txtHours.Clear(); txtSlot.Clear(); txtPayAmount.Clear(); txtChange.Clear(); txtReceipt.Clear();
            lblValPlate.Text = ""; lblValType.Text = ""; lblValDuration.Text = ""; lblValSlot.Text = "";
            lblValOvertime.Text = ""; lblValStandard.Text = ""; lblValService.Text = ""; lblValTotal.Text = "";
        }
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SmartParkingSystem
{
    public partial class Form1 : Form
    {
        private Dictionary<string, ParkingTransaction> parkedVehicles = new Dictionary<string, ParkingTransaction>();
        private Dictionary<string, Button> slotButtons = new Dictionary<string, Button>();

        public Form1()
        {
            InitializeComponent();
            InitializeParkingGrid();
        }

        private void InitializeParkingGrid()
        {
            char[] rows = { 'A', 'B', 'C', 'D', 'E', 'F', 'G' };
            int buttonSize = 40;
            int startX = 20;
            int startY = 30;

            for (int r = 0; r < rows.Length; r++)
            {
                for (int c = 1; c <= 5; c++)
                {
                    string slotName = $"{rows[r]}{c}";
                    Button btnSlot = new Button
                    {
                        Name = $"btn{slotName}",
                        Text = slotName,
                        Size = new Size(buttonSize, buttonSize),
                        Location = new Point(startX + ((c - 1) * (buttonSize + 10)), startY + (r * (buttonSize + 10))),
                        BackColor = Color.Lime, 
                        FlatStyle = FlatStyle.Flat
                    };

                    slotButtons.Add(slotName, btnSlot);
                    pnlParkingStatus.Controls.Add(btnSlot);
                }
            }
        }

        private void btnRegisterVehicle_Click(object sender, EventArgs e)
        {
            string plate = txtPlateNumber.Text;
            string type = cmbVehicleType.Text;
            string slot = txtAssignedSlot.Text.ToUpper();

            if (!int.TryParse(txtHoursParked.Text, out int hours))
            {
                MessageBox.Show("Please enter a valid number for hours parked.");
                return;
            }

            if (slotButtons.ContainsKey(slot) && !parkedVehicles.ContainsKey(slot))
            {
                ParkingTransaction newTransaction = new ParkingTransaction(plate, type, hours, slot);
                parkedVehicles.Add(slot, newTransaction);

                slotButtons[slot].BackColor = Color.Red;
                slotButtons[slot].Text = plate;
                slotButtons[slot].ForeColor = Color.White;

                UpdateCurrentTransactionView(newTransaction);
                MessageBox.Show("Vehicle registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Slot is either invalid or already occupied.");
            }
        }

        private void UpdateCurrentTransactionView(ParkingTransaction transaction)
        {
            lblTransPlate.Text = transaction.PlateNumber;
            lblTransInfo.Text = transaction.VehicleType;
            lblTransDuration.Text = $"{transaction.HoursParked} hrs";
            lblTransSlot.Text = transaction.AssignedSlot;
            lblTransOvertime.Text = $"P{transaction.ComputeOvertimeFee()}";

            lblStandardFee.Text = $"P{transaction.ComputeStandardFee()}";
            lblServiceCharge.Text = $"P{transaction.GetServiceCharge()}";
            lblTotalFee.Text = $"P{transaction.ComputeSubtotal()}";
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            string slot = txtAssignedSlot.Text.ToUpper();
            if (parkedVehicles.ContainsKey(slot))
            {
                var transaction = parkedVehicles[slot];
                string discount = cmbDiscount.Text;

                decimal finalAmount = transaction.ComputeTotalAfterDiscount(discount);
                txtPayAmount.Text = finalAmount.ToString("0.00");
                txtChange.Text = "0.00"; // Simplified for this scope
                MessageBox.Show("Payment processed.", "Payment");
            }
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            string slot = txtAssignedSlot.Text.ToUpper();
            if (parkedVehicles.ContainsKey(slot))
            {
                var transaction = parkedVehicles[slot];
                decimal subtotal = transaction.ComputeSubtotal();
                decimal finalAmount = transaction.ComputeTotalAfterDiscount(cmbDiscount.Text);

                rtbReceipt.Text = "--- SMART PARKING RECEIPT ---\n";
                rtbReceipt.Text += $"Plate Number: {transaction.PlateNumber}\n";
                rtbReceipt.Text += $"Vehicle Type: {transaction.VehicleType}\n";
                rtbReceipt.Text += $"Slot: {transaction.AssignedSlot}\n";
                rtbReceipt.Text += $"Duration: {transaction.HoursParked} hours\n";
                rtbReceipt.Text += "-----------------------------\n";
                rtbReceipt.Text += $"Standard Fee: P{transaction.ComputeStandardFee()}\n";
                rtbReceipt.Text += $"Overtime Fee: P{transaction.ComputeOvertimeFee()}\n";
                rtbReceipt.Text += $"Service Charge: P{transaction.GetServiceCharge()}\n";
                rtbReceipt.Text += $"Discount Applied: {cmbDiscount.Text}\n";
                rtbReceipt.Text += "-----------------------------\n";
                rtbReceipt.Text += $"TOTAL PAID: P{finalAmount}\n";
                rtbReceipt.Text += "Thank you for parking with us!";
            }
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtPlateNumber.Clear();
            txtHoursParked.Clear();
            txtAssignedSlot.Clear();
            cmbVehicleType.SelectedIndex = -1;
            cmbDiscount.SelectedIndex = -1;
            txtPayAmount.Clear();
            txtChange.Clear();
            rtbReceipt.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
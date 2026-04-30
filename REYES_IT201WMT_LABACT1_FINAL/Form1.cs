using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace REYES_IT201WMT_LABACT1_FINAL
{
   
    public partial class Form1 : Form
    {
        Parking currentParking;
        Dictionary<string, bool> slots = new Dictionary<string, bool>();
        Dictionary<string, Button> slotButtons = new Dictionary<string, Button>();
           public Form1()
        {
            InitializeComponent();

            // Create slots A1–G5
            for (char row = 'A'; row <= 'G'; row++)
            {
                for (int col = 1; col <= 5; col++)
                {
                    string slot = row.ToString() + col.ToString();
                    slots.Add(slot, false);
                }
            }

            // Map slot → button (VERY IMPORTANT)
            slotButtons["A1"] = button3;
            slotButtons["A2"] = button4;
            slotButtons["A3"] = button5;
            slotButtons["A4"] = button6;
            slotButtons["A5"] = button7;

            slotButtons["B1"] = button12;
            slotButtons["B2"] = button11;
            slotButtons["B3"] = button10;
            slotButtons["B4"] = button9;
            slotButtons["B5"] = button8;

            slotButtons["C1"] = button17;
            slotButtons["C2"] = button16;
            slotButtons["C3"] = button15;
            slotButtons["C4"] = button14;
            slotButtons["C5"] = button13;

            slotButtons["D1"] = button22;
            slotButtons["D2"] = button21;
            slotButtons["D3"] = button20;
            slotButtons["D4"] = button19;
            slotButtons["D5"] = button18;

            slotButtons["E1"] = button27;
            slotButtons["E2"] = button26;
            slotButtons["E3"] = button25;
            slotButtons["E4"] = button24;
            slotButtons["E5"] = button23;

            slotButtons["F1"] = button32;
            slotButtons["F2"] = button31;
            slotButtons["F3"] = button30;
            slotButtons["F4"] = button29;
            slotButtons["F5"] = button28;

            slotButtons["G1"] = button37;
            slotButtons["G2"] = button36;
            slotButtons["G3"] = button35;
            slotButtons["G4"] = button34;
            slotButtons["G5"] = button33;

            // Initialize button UI
            foreach (var pair in slotButtons)
            {
                pair.Value.Text = pair.Key;
                pair.Value.BackColor = Color.LightGreen;
            }
        }
        public class Parking
        {
            public string PlateNumber { get; set; }
            public string VehicleType { get; set; }
            public int Hours { get; set; }
            public string Slot { get; set; }

            public Parking(string plate, string type, int hours, string slot)
            {
                PlateNumber = plate;
                VehicleType = type;
                Hours = hours;
                Slot = slot;
            }

            public int GetRate()
            {
                switch (VehicleType)
                {
                    case "Car": return 50;
                    case "Motorcycle": return 30;
                    case "Van": return 70;
                    default: return 0;
                }
            }

            public double ComputeStandardFee()
            {
                return GetRate() * Hours;
            }

            public double ComputeOvertime()
            {
                if (Hours > 8)
                {
                    int extraHours = Hours - 8;
                    return extraHours * (GetRate() * 0.5);
                }
                return 0;
            }

            public double ServiceCharge()
            {
                return 20;
            }

            public double Discount(bool isSenior, bool isEmployee)
            {
                double total = ComputeStandardFee() + ComputeOvertime() + ServiceCharge();

                if (isSenior) return total * 0.20;
                if (isEmployee) return total * 0.10;

                return 0;
            }

            public double TotalAmount(bool isSenior, bool isEmployee)
            {
                double total = ComputeStandardFee() + ComputeOvertime() + ServiceCharge();
                return total - Discount(isSenior, isEmployee);
            }
        }

        private void SelectSlot(Button btn, string slotName)
        {

            // Plate number required first
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Enter plate number first!");
                return;
            }

            // If already occupied by another vehicle
            if (slots[slotName])
            {
                MessageBox.Show("Slot already occupied!");
                return;
            }

            // Just assign slot
            textBox3.Text = slotName;


            btn.BackColor = Color.Red;
            btn.Text = textBox1.Text;

     
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button30_Click(object sender, EventArgs e)
        {
            //f3
        }

        private void button29_Click(object sender, EventArgs e)
        {
            //f4
        }

        private void label11_Click(object sender, EventArgs e)
        {
            //pay amount
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            //Receipt
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //platenumber
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Vehicle Type
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //Hours Parked
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string plate = textBox1.Text.Trim();
                string type = comboBox1.Text.Trim();
                string slot = textBox3.Text.Trim();

                if (plate == "" || type == "" || textBox2.Text == "" || slot == "")
                {
                    MessageBox.Show("Fill all fields!");
                    return;
                }

                int hours;
                if (!int.TryParse(textBox2.Text, out hours) || hours <= 0)
                {
                    MessageBox.Show("Invalid hours!");
                    return;
                }

                if (slots[slot])
                {
                    MessageBox.Show("Slot already occupied!");
                    return;
                }

                currentParking = new Parking(plate, type, hours, slot);

                // OCCUPY SLOT
                slots[slot] = true;
                Button btn = slotButtons[slot];
                btn.BackColor = Color.Red;
                btn.Text = plate;

                // DISPLAY INFO
                label5.Text = "Plate Number: " + plate;
                label6.Text = "Vehicle Info: " + type;
                label7.Text = "Duration: " + hours + " hrs";
                label8.Text = "Slot: " + slot;

                // COMPUTE FEES
                bool isSenior = comboBox2.Text == "Senior Citizen";
                bool isEmployee = comboBox2.Text == "Employee";

                double standard = currentParking.ComputeStandardFee();
                double overtime = currentParking.ComputeOvertime();
                double service = currentParking.ServiceCharge();
                double discount = currentParking.Discount(isSenior, isEmployee);
                double total = currentParking.TotalAmount(isSenior, isEmployee);

                // PRINT CALCULATION (THIS IS WHAT YOU WANTED)
                label14.Text = "Standard: " + standard.ToString("F2");
                label9.Text = "Overtime: " + overtime.ToString("F2");
                label13.Text = "Service: " + service.ToString("F2");
                label10.Text = "Discount: " + discount.ToString("F2");
                label12.Text = "Total: " + total.ToString("F2");

                MessageBox.Show("Vehicle Registered!");
            }
            catch
            {
                MessageBox.Show("Error!");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (currentParking == null)
            {
                MessageBox.Show("No vehicle registered!");
                return;
            }

            string oldSlot = currentParking.Slot;
            string newSlot = textBox3.Text.Trim(); // MASTER

            if (string.IsNullOrEmpty(newSlot))
            {
                MessageBox.Show("Enter slot in TextBox3!");
                return;
            }

            if (!slots.ContainsKey(newSlot))
            {
                MessageBox.Show("Invalid slot!");
                return;
            }

            if (newSlot == oldSlot)
            {
                MessageBox.Show("Same slot!");
                return;
            }

            if (slots[newSlot])
            {
                MessageBox.Show("Slot already occupied!");
                return;
            }

            // OLD SLOT → GREEN
            slots[oldSlot] = false;
            Button oldBtn = slotButtons[oldSlot];
            oldBtn.BackColor = Color.LightGreen;
            oldBtn.Text = oldSlot;

            // NEW SLOT → RED
            slots[newSlot] = true;
            Button newBtn = slotButtons[newSlot];
            newBtn.BackColor = Color.Red;
            newBtn.Text = currentParking.PlateNumber;

            // Update record
            currentParking.Slot = newSlot;
            label8.Text = "Slot: " + newSlot;

            MessageBox.Show("Slot updated successfully!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //a1
  
            SelectSlot((Button)sender, "A1");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //a2
 
            SelectSlot((Button)sender, "A2");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //a3

            SelectSlot((Button)sender, "A3");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //a4
 
            SelectSlot((Button)sender, "A4");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //a5

            SelectSlot((Button)sender, "A5");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            //b1

            SelectSlot((Button)sender, "B1");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            //b2
    
            SelectSlot((Button)sender, "B2");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //b3

            SelectSlot((Button)sender, "B3");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //b4

            SelectSlot((Button)sender, "B4");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //b5

            SelectSlot((Button)sender, "B5");
        }

        private void button17_Click(object sender, EventArgs e)
        {
            //c1
     
            SelectSlot((Button)sender, "C1");
        }

        private void button16_Click(object sender, EventArgs e)
        {
            //c2

            SelectSlot((Button)sender, "C2");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            //c3

            SelectSlot((Button)sender, "C3");
        }

        private void button14_Click(object sender, EventArgs e)
        {
            //c4
 
            SelectSlot((Button)sender, "C4");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            //c5
 
            SelectSlot((Button)sender, "C5");
        }

        private void button22_Click(object sender, EventArgs e)
        {
            //d1

                SelectSlot((Button)sender, "D1");
        }

        private void button21_Click(object sender, EventArgs e)
        {
            //d2

            SelectSlot((Button)sender, "D2");
        }

        private void button20_Click(object sender, EventArgs e)
        {
            //d3

            SelectSlot((Button)sender, "D3");
        }

        private void button19_Click(object sender, EventArgs e)
        {
            //d4

            SelectSlot((Button)sender, "D4");
        }

        private void button18_Click(object sender, EventArgs e)
        {
            //d5

            SelectSlot((Button)sender, "D5");
        }

        private void button27_Click(object sender, EventArgs e)
        {
            //e1
;
                SelectSlot((Button)sender, "E1");
        }

        private void button26_Click(object sender, EventArgs e)
        {
            //e2
     
            SelectSlot((Button)sender, "E2");
        }

        private void button25_Click(object sender, EventArgs e)
        {
            //e3
 
            SelectSlot((Button)sender, "E3");
        }

        private void button24_Click(object sender, EventArgs e)
        {
            //e4

            SelectSlot((Button)sender, "E4");
        }

        private void button23_Click(object sender, EventArgs e)
        {
            //e5
 
            SelectSlot((Button)sender, "E5");
        }

        private void button32_Click(object sender, EventArgs e)
        {
            //f1

            SelectSlot((Button)sender, "F1");
        }

        private void button31_Click(object sender, EventArgs e)
        {
            //f2
  
            SelectSlot((Button)sender, "F2");
        }

        private void button28_Click(object sender, EventArgs e)
        {
            //f5

            SelectSlot((Button)sender, "F5");
        }

        private void button37_Click(object sender, EventArgs e)
        {
            //g1

                SelectSlot((Button)sender, "G1");
        }

        private void button36_Click(object sender, EventArgs e)
        {
            //g2

            SelectSlot((Button)sender, "G2");
        }

        private void button35_Click(object sender, EventArgs e)
        {
            //g3

            SelectSlot((Button)sender, "G3");
        }

        private void button34_Click(object sender, EventArgs e)
        {
            //g4

            SelectSlot((Button)sender, "G4");
        }

        private void button33_Click(object sender, EventArgs e)
        {
            //g5
;
            SelectSlot((Button)sender, "G5");
        }

        private void label5_Click(object sender, EventArgs e)
        {
            //Plate Number
        }

        private void label6_Click(object sender, EventArgs e)
        {
            //Vehicle info
        }

        private void label7_Click(object sender, EventArgs e)
        {
            //duration
        }

        private void label8_Click(object sender, EventArgs e)
        {
            //slot
        }

        private void label9_Click(object sender, EventArgs e)
        {
            //overtime fee
        }

        private void label14_Click(object sender, EventArgs e)
        {
            //standard fee
        }

        private void label13_Click(object sender, EventArgs e)
        {
            //Service charge
        }

        private void label12_Click(object sender, EventArgs e)
        {
            //total
        }

        private void label10_Click(object sender, EventArgs e)
        {
            //Discount
        }

        private void button38_Click(object sender, EventArgs e)
        {
            if (currentParking == null)
            {
                MessageBox.Show("No vehicle registered.");
                return;
            }

            string discountType = comboBox2.Text;

            bool isSenior = discountType == "Senior Citizen";
            bool isEmployee = discountType == "Employee";

            double standard = currentParking.ComputeStandardFee();
            double overtime = currentParking.ComputeOvertime();
            double service = currentParking.ServiceCharge();
            double discount = currentParking.Discount(isSenior, isEmployee);
            double total = currentParking.TotalAmount(isSenior, isEmployee);

        
            label14.Text = "Standard: " + standard;
            label9.Text = "Overtime: " + overtime;
            label13.Text = "Service: " + service;
            label10.Text = "Discount: " + discount;
            label12.Text = "Total: " + total;

          
            label5.Text = "Plate Number: " + currentParking.PlateNumber;
            label6.Text = "Vehicle Info: " + currentParking.VehicleType;
            label7.Text = "Duration: " + currentParking.Hours + " hours";
            label8.Text = "Slot: " + currentParking.Slot;

            double payAmount;

            if (!double.TryParse(textBox4.Text, out payAmount))
            {
                MessageBox.Show("Enter valid payment amount!");
                return;
            }

            if (payAmount < total)
            {
                MessageBox.Show("Insufficient payment!");
                return;
            }

            double change = payAmount - total;

            label15.Text = "Change: " + change;

            MessageBox.Show("Payment Processed Successfully!");
        }

        private void label15_Click(object sender, EventArgs e)
        {
            //change
            if (currentParking == null)
            {
                MessageBox.Show("No vehicle registered!");
                return;
            }

            double total;
            double payAmount;

         
            string totalText = label12.Text.Replace("Total:", "").Trim();

            if (!double.TryParse(totalText, out total))
            {
                MessageBox.Show("Process payment first!");
                return;
            }

          
            if (!double.TryParse(textBox4.Text, out payAmount))
            {
                MessageBox.Show("Enter valid payment amount!");
                return;
            }

            if (payAmount < total)
            {
                MessageBox.Show("Insufficient payment!");
                return;
            }

            double change = payAmount - total;

      
            label15.Text = "Change: " + change;
        }

        private void button39_Click(object sender, EventArgs e)
        {
      
            if (currentParking == null)
            {
                MessageBox.Show("No vehicle registered!");
                return;
            }

            textBox5.Text =
                "---- PARKING RECEIPT ----\r\n" +
                "Plate: " + currentParking.PlateNumber + "\r\n" +
                "Vehicle: " + currentParking.VehicleType + "\r\n" +
                "Hours: " + currentParking.Hours + "\r\n" +
                "Slot: " + currentParking.Slot + "\r\n" +
                "-------------------------\r\n" +
                label14.Text + "\r\n" +
                label9.Text + "\r\n" +
                label13.Text + "\r\n" +
                label10.Text + "\r\n" +
                label12.Text + "\r\n" +
                label15.Text;
        }

        private void button40_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); // Plate
            textBox2.Clear(); // Hours
            textBox3.Clear(); // Slot
            textBox4.Clear(); // Pay Amount
            textBox5.Clear(); // Receipt

            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

     
            label5.Text = "Plate Number:";
            label6.Text = "Vehicle Info:";
            label7.Text = "Duration:";
            label8.Text = "Slot:";

            label14.Text = "Standard:";
            label9.Text = "Overtime:";
            label13.Text = "Service:";
            label10.Text = "Discount:";
            label12.Text = "Total:";
            label15.Text = "Change:";

            currentParking = null;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //assign slot

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

using System.Runtime.CompilerServices;

namespace LunchOrder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Hamburger.Checked = true;
        }

        const decimal tax = 0.0775m;            

            decimal addonPrice;
            decimal itemPrice;
        private void ClearTotals()
        {
            txtOrderTotal.Text = "";
            txtSalesTax.Text = "";
            txtSubTotal.Text = "";
        }

        private void ClearAddons()
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
        }
        private void Hamburger_CheckedChanged(object sender, EventArgs e)
        {
            ClearAddons();
            ClearTotals();
            if (Hamburger.Checked == true)
            {
                AddOnsGroup.Text = "Add-on items ($1.25/each)";
                checkBox1.Text = "Lettuce, tomato, and onions";
                checkBox2.Text = "Ketchup, mustard, and mayo";
                checkBox3.Text = "French fries";
            }
        }

        private void Pizza_CheckedChanged(object sender, EventArgs e)
        {
            ClearAddons();
            ClearTotals();
            if (Pizza.Checked == true)
            {
                AddOnsGroup.Text = "Add-on items ($0.75/each)";
                checkBox1.Text = "Pepperoni";
                checkBox2.Text = "Sausage";
                checkBox3.Text = "Olives";
            }
        }
        private void Salad_CheckedChanged(object sender, EventArgs e)
        {
            ClearAddons();
            ClearTotals();
            if (Salad.Checked == true)
            {
                AddOnsGroup.Text = "Add-on items ($0.50/each)";
                checkBox1.Text = "Crutons";
                checkBox2.Text = "Bacon bits";
                checkBox3.Text = "Bread sticks";
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            int addOnNum = 0;
            if (checkBox1.Checked == true)
            {
                addOnNum++;
            }
            if (checkBox2.Checked == true)
            {
                addOnNum++;
            }
            if (checkBox3.Checked == true)
            {
                addOnNum++;
            }
            if (Hamburger.Checked == true)
            {
                itemPrice = 7.95m;
                addonPrice = 1.25m;
            }
            else if (Pizza.Checked == true)
            {
                itemPrice = 6.95m;
                addonPrice = 0.75m;
            }
            else if (Salad.Checked == true)
            {
                itemPrice = 6.75m;
                addonPrice = 0.50m;
            }
            decimal subtotal = itemPrice + (addOnNum * addonPrice);
            decimal salesTax = subtotal * tax;
            decimal orderTotal = subtotal + salesTax;
            txtSubTotal.Text = subtotal.ToString("c");
            txtSalesTax.Text = salesTax.ToString("c");
            txtOrderTotal.Text =  orderTotal.ToString("c");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true | checkBox1.Checked == false)
            {
                ClearTotals();
            }
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true | checkBox2.Checked == false)
            {
                ClearTotals();
            }
        }
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true | checkBox3.Checked == false)
            {
                ClearTotals();
            }
        }
    }
}
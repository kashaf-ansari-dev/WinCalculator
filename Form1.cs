using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinCalculator
{
    public partial class Form1 : Form
    {
        double val1;
        string opt;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnOne_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "1";
        }

        private void btnTwo_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "2";
        }

        private void btnThree_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "3";
        }

        private void btnFour_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "4";
        }

        private void btnFive_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "5";
        }
        private void btnSix_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "6";
        }

        private void btnSeven_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "7";
        }

        private void btnEight_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "8";
        }

        private void btnNine_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "9";
        }
        private void btnZero_Click(object sender, EventArgs e)
        {
            txtResultBox.Text += "0";
        }
        private void btnPoint_Click(object sender, EventArgs e)
        {
            txtResultBox.Text = "0.";
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtResultBox.Text = "";
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Convert.ToDouble(txtResultBox.Text);
                opt = "add";
                txtResultBox.Text = "";
            }

        }
        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Convert.ToDouble(txtResultBox.Text);
                opt = "minus";
                txtResultBox.Text = "";
            }

        }
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Convert.ToDouble(txtResultBox.Text);
                opt = "multiply";
                txtResultBox.Text = "";
            }
        }
        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Convert.ToDouble(txtResultBox.Text);
                opt = "divide";
                txtResultBox.Text = "";
            }
        }
        private void btnPower_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Convert.ToDouble(txtResultBox.Text);
                opt = "power";
                txtResultBox.Text = "";
            }
        }
        private void btnEquals_Click(object sender, EventArgs e)
        {
             if (opt == "add")
             {
                 double b = val1 + Convert.ToDouble(txtResultBox.Text);
                 txtResultBox.Text = b.ToString();
             }
             else if (opt == "minus")
             {
                 double b = val1 - Convert.ToDouble(txtResultBox.Text);
                 txtResultBox.Text = b.ToString();
             }
             else if (opt == "multiply")
             {
                 double b = val1 * Convert.ToDouble(txtResultBox.Text);
                 txtResultBox.Text = b.ToString();
             }
             else if (opt == "divide")
             {
                 double b = val1 / Convert.ToDouble(txtResultBox.Text);
                 txtResultBox.Text = b.ToString();
             }
             else if (opt == "power")
             {
             double b = Math.Pow(val1, Convert.ToDouble(txtResultBox.Text));
             txtResultBox.Text = b.ToString();
             }
        }
        private void btnPercentage_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Convert.ToDouble(txtResultBox.Text) / 100;
                txtResultBox.Text = val1.ToString();
            }

        }
        private void btnSqrt_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Math.Sqrt(Convert.ToDouble(txtResultBox.Text));
                txtResultBox.Text = val1.ToString();
            }
        }
        private void btnSquare_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Convert.ToDouble(txtResultBox.Text);
                val1 = val1 * val1;
                txtResultBox.Text = val1.ToString();
            }
        }
        private void btnInverse_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = 1 / Convert.ToDouble(txtResultBox.Text);
                txtResultBox.Text = val1.ToString();
            }
        }
        private void btnToggle_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text != "")
            {
                val1 = Convert.ToDouble(txtResultBox.Text);
                val1 *= -1;
                txtResultBox.Text = val1.ToString();
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (txtResultBox.Text.Length > 0)
            {
                txtResultBox.Text = txtResultBox.Text.Substring(0, txtResultBox.Text.Length - 1);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        
     }
}

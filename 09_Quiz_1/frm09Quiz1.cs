using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Accounts;

namespace _09_Quiz_1
{
    public partial class frm09Quiz1 : Form
    {
        public frm09Quiz1()
        {
            InitializeComponent();
            RadiusTB.Text = "Enter Circle's Radius";
            RadiusTB.ForeColor = System.Drawing.Color.Gainsboro;
            RadiusTB.Enter += RadiusTB_Enter;
            RadiusTB.Leave += RadiusTB_Leave;

            FullNameTB.Text = "Enter Person's Full Name";
            FullNameTB.ForeColor = System.Drawing.Color.Gainsboro;
            FullNameTB.Enter += FullNameTB_Enter;
            FullNameTB.Leave += FullNameTB_Leave;

            CodeTB.Text = "Enter Product's Code";
            CodeTB.ForeColor = System.Drawing.Color.Gainsboro;
            CodeTB.Enter += CodeTB_Enter;
            CodeTB.Leave += CodeTB_Leave;

            DescriptionTB.Text = "Enter Product's Description";
            DescriptionTB.ForeColor = System.Drawing.Color.Gainsboro;
            DescriptionTB.Enter += DescriptionTB_Enter;
            DescriptionTB.Leave += DescriptionTB_Leave;

            PriceTB.Text = "Enter Product's Price";
            PriceTB.ForeColor = System.Drawing.Color.Gainsboro;
            PriceTB.Enter += PriceTB_Enter;
            PriceTB.Leave += PriceTB_Leave;

            AccountNumberTB.Text = "Enter Account Number";
            AccountNumberTB.ForeColor = System.Drawing.Color.Gainsboro;
            AccountNumberTB.Enter += AccountNumberTB_Enter;
            AccountNumberTB.Leave += AccountNumberTB_Leave;
        }

        private void frm09Quiz1_Load(object sender, EventArgs e)
        {
            DiameterText.Text = "---";
            FullNameText.Text = "---";
            CodeText.Text = "---";
            DescriptionText.Text = "---";
            PriceText.Text = "---";
            AccountNumberText.Text = "---";
        }
        public double getCircleDiameter(double radius)
        {
            return radius * 2;
        }
        struct Product
        {
            public string Code;
            public string Description;
            public double Price;
        }
        public class Person
        {
            public string fullName;
            public Person()
            {
                this.fullName = "No name";
            }
        }

        private void RadiusSubmitBT_Click(object sender, EventArgs e)
        {
            if (double.TryParse(RadiusTB.Text, out double radius))
            {
                double diameter = getCircleDiameter(radius);
                DiameterText.Text = diameter.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric radius.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RadiusTB.Focus();
            }
        }

        private void PersonSubmitBT_Click(object sender, EventArgs e)
        {
            Person person = new Person();
            if(FullNameTB.Text == "Enter Person's Full Name" || string.IsNullOrWhiteSpace(FullNameTB.Text))
            {
                FullNameText.Text = person.fullName;
            }
            else
            {
                FullNameText.Text = FullNameTB.Text;
                person.fullName = FullNameTB.Text;
            }
        }

        private void ProductSubmitBT_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            if(CodeTB.Text == "Enter Product's Code" || string.IsNullOrWhiteSpace(CodeTB.Text))
            {
                product.Code = "No Product Code";
                CodeText.Text = product.Code;
            }
            else
            {   
                product.Code = CodeTB.Text;
                CodeText.Text = CodeTB.Text;
            }
            if (DescriptionTB.Text == "Enter Product's Description" || string.IsNullOrWhiteSpace(DescriptionTB.Text))
            {
                product.Description = "No Product Description";
                DescriptionText.Text = product.Description;
            }
            else
            {
                product.Description = DescriptionTB.Text;
                DescriptionText.Text = DescriptionTB.Text;
            }
            if(PriceTB.Text == "Enter Product's Price" || string.IsNullOrWhiteSpace(PriceTB.Text))
            {
                product.Price = 0.00;
                PriceText.Text = product.Price.ToString("F2");
            }
            else
            {
                if(double.TryParse(PriceTB.Text, out double price))
                {
                    product.Price = price;
                    PriceText.Text = price.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric price.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    PriceTB.Focus();
                }
            }

        }

        private void AccountSubmitBT_Click(object sender, EventArgs e)
        {
            Account account = new Account();
            if(AccountNumberTB.Text == "Enter Account Number" || string.IsNullOrWhiteSpace(AccountNumberTB.Text))
            {
                MessageBox.Show("Please enter a valid number.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AccountNumberTB.Focus();
            }
            else
            {
                if(long.TryParse(AccountNumberTB.Text, out long accountNumber))
                {
                    account.account_Number = (long)accountNumber;
                    AccountNumberText.Text = account.account_Number.ToString();
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric account number.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    AccountNumberTB.Focus();
                }
            }
        }

        private void RadiusTB_Click(object sender, EventArgs e)
        {
            if (RadiusTB.Text == "Enter Circle's Radius")
            {
                RadiusTB.Text = "";
            }
        }

        private void RadiusTB_Enter(object sender, EventArgs e)
        {
            if (RadiusTB.Text == "Enter Circle's Radius")
            {
                RadiusTB.Text = "";
                RadiusTB.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void RadiusTB_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RadiusTB.Text))
            {
                RadiusTB.Text = "Enter Circle's Radius";
                RadiusTB.ForeColor = System.Drawing.Color.Gainsboro;
            }
        }

        private void FullNameTB_Enter(object sender, EventArgs e)
        {
            if (FullNameTB.Text == "Enter Person's Full Name")
            {
                FullNameTB.Text = "";
                FullNameTB.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void FullNameTB_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTB.Text))
            {
                FullNameTB.Text = "Enter Person's Full Name";
                FullNameTB.ForeColor = System.Drawing.Color.Gainsboro;
            }
        }

        private void CodeTB_Enter(object sender, EventArgs e)
        {
            if(CodeTB.Text == "Enter Product's Code")
            {
                CodeTB.Text = "";
                CodeTB.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void CodeTB_Leave(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(CodeTB.Text))
            {
                CodeTB.Text = "Enter Product's Code";
                CodeTB.ForeColor = System.Drawing.Color.Gainsboro;
            }
        }

        private void DescriptionTB_Enter(object sender, EventArgs e)
        {
            if(DescriptionTB.Text == "Enter Product's Description")
            {
                DescriptionTB.Text = "";
                DescriptionTB.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void DescriptionTB_Leave(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(DescriptionTB.Text))
            {
                DescriptionTB.Text = "Enter Product's Description";
                DescriptionTB.ForeColor = System.Drawing.Color.Gainsboro;
            }
        }

        private void PriceTB_Enter(object sender, EventArgs e)
        {
            if(PriceTB.Text == "Enter Product's Price")
            {
                PriceTB.Text = "";
                PriceTB.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void PriceTB_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PriceTB.Text))
            {
                PriceTB.Text = "Enter Product's Price";
                PriceTB.ForeColor = System.Drawing.Color.Gainsboro;
            }
        }

        private void AccountNumberTB_Enter(object sender, EventArgs e)
        {
            if(AccountNumberTB.Text == "Enter Account Number")
            {
                AccountNumberTB.Text = "";
                AccountNumberTB.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void AccountNumberTB_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(AccountNumberTB.Text))
            {
                AccountNumberTB.Text = "Enter Account Number";
                AccountNumberTB.ForeColor = System.Drawing.Color.Gainsboro;
            }
        }
    }
}

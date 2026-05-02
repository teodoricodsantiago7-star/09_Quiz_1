namespace _09_Quiz_1
{
    partial class frm09Quiz1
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
            this.RadiusTB = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.FullNameTB = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.CodeTB = new System.Windows.Forms.TextBox();
            this.DescriptionTB = new System.Windows.Forms.TextBox();
            this.PriceTB = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.AccountNumberTB = new System.Windows.Forms.TextBox();
            this.AccountSubmitBT = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.DiameterText = new System.Windows.Forms.Label();
            this.FullNameText = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.CodeText = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.DescriptionText = new System.Windows.Forms.Label();
            this.PriceText = new System.Windows.Forms.Label();
            this.AccountNumberText = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.ProductSubmitBT = new System.Windows.Forms.Button();
            this.PersonSubmitBT = new System.Windows.Forms.Button();
            this.RadiusSubmitBT = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // RadiusTB
            // 
            this.RadiusTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RadiusTB.ForeColor = System.Drawing.Color.Gainsboro;
            this.RadiusTB.Location = new System.Drawing.Point(52, 78);
            this.RadiusTB.Name = "RadiusTB";
            this.RadiusTB.Size = new System.Drawing.Size(319, 30);
            this.RadiusTB.TabIndex = 0;
            this.RadiusTB.Text = "Enter Circle\'s Radius";
            this.RadiusTB.Click += new System.EventHandler(this.RadiusTB_Click);
            this.RadiusTB.Enter += new System.EventHandler(this.RadiusTB_Enter);
            this.RadiusTB.Leave += new System.EventHandler(this.RadiusTB_Leave);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gold;
            this.panel1.Controls.Add(this.RadiusSubmitBT);
            this.panel1.Controls.Add(this.PersonSubmitBT);
            this.panel1.Controls.Add(this.ProductSubmitBT);
            this.panel1.Controls.Add(this.AccountSubmitBT);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.AccountNumberTB);
            this.panel1.Controls.Add(this.PriceTB);
            this.panel1.Controls.Add(this.DescriptionTB);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.CodeTB);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.FullNameTB);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.RadiusTB);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(701, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(417, 635);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Circle\'s Diameter";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 173);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Person";
            // 
            // FullNameTB
            // 
            this.FullNameTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FullNameTB.ForeColor = System.Drawing.Color.Gainsboro;
            this.FullNameTB.Location = new System.Drawing.Point(52, 201);
            this.FullNameTB.Name = "FullNameTB";
            this.FullNameTB.Size = new System.Drawing.Size(319, 30);
            this.FullNameTB.TabIndex = 3;
            this.FullNameTB.Text = "Enter Person\'s Full Name";
            this.FullNameTB.Enter += new System.EventHandler(this.FullNameTB_Enter);
            this.FullNameTB.Leave += new System.EventHandler(this.FullNameTB_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(47, 298);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "Product";
            // 
            // CodeTB
            // 
            this.CodeTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CodeTB.ForeColor = System.Drawing.Color.Gainsboro;
            this.CodeTB.Location = new System.Drawing.Point(52, 326);
            this.CodeTB.Name = "CodeTB";
            this.CodeTB.Size = new System.Drawing.Size(319, 30);
            this.CodeTB.TabIndex = 5;
            this.CodeTB.Text = "Enter Product\'s Code";
            this.CodeTB.Enter += new System.EventHandler(this.CodeTB_Enter);
            this.CodeTB.Leave += new System.EventHandler(this.CodeTB_Leave);
            // 
            // DescriptionTB
            // 
            this.DescriptionTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DescriptionTB.ForeColor = System.Drawing.Color.Gainsboro;
            this.DescriptionTB.Location = new System.Drawing.Point(52, 362);
            this.DescriptionTB.Name = "DescriptionTB";
            this.DescriptionTB.Size = new System.Drawing.Size(319, 30);
            this.DescriptionTB.TabIndex = 7;
            this.DescriptionTB.Text = "Enter Product\'s Description";
            this.DescriptionTB.Enter += new System.EventHandler(this.DescriptionTB_Enter);
            this.DescriptionTB.Leave += new System.EventHandler(this.DescriptionTB_Leave);
            // 
            // PriceTB
            // 
            this.PriceTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PriceTB.ForeColor = System.Drawing.Color.Gainsboro;
            this.PriceTB.Location = new System.Drawing.Point(52, 398);
            this.PriceTB.Name = "PriceTB";
            this.PriceTB.Size = new System.Drawing.Size(319, 30);
            this.PriceTB.TabIndex = 8;
            this.PriceTB.Text = "Enter Product\'s Price";
            this.PriceTB.Enter += new System.EventHandler(this.PriceTB_Enter);
            this.PriceTB.Leave += new System.EventHandler(this.PriceTB_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(47, 489);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 25);
            this.label4.TabIndex = 10;
            this.label4.Text = "Account";
            // 
            // AccountNumberTB
            // 
            this.AccountNumberTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AccountNumberTB.ForeColor = System.Drawing.Color.Gainsboro;
            this.AccountNumberTB.Location = new System.Drawing.Point(52, 517);
            this.AccountNumberTB.Name = "AccountNumberTB";
            this.AccountNumberTB.Size = new System.Drawing.Size(319, 30);
            this.AccountNumberTB.TabIndex = 9;
            this.AccountNumberTB.Text = "Enter Account Number";
            this.AccountNumberTB.Enter += new System.EventHandler(this.AccountNumberTB_Enter);
            this.AccountNumberTB.Leave += new System.EventHandler(this.AccountNumberTB_Leave);
            // 
            // AccountSubmitBT
            // 
            this.AccountSubmitBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AccountSubmitBT.Location = new System.Drawing.Point(145, 553);
            this.AccountSubmitBT.Name = "AccountSubmitBT";
            this.AccountSubmitBT.Size = new System.Drawing.Size(126, 35);
            this.AccountSubmitBT.TabIndex = 11;
            this.AccountSubmitBT.Text = "Submit";
            this.AccountSubmitBT.UseVisualStyleBackColor = true;
            this.AccountSubmitBT.Click += new System.EventHandler(this.AccountSubmitBT_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.AccountNumberText);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.PriceText);
            this.panel2.Controls.Add(this.DescriptionText);
            this.panel2.Controls.Add(this.CodeText);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.FullNameText);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.DiameterText);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(37, 38);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(611, 565);
            this.panel2.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(200, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(176, 25);
            this.label5.TabIndex = 0;
            this.label5.Text = "Circle\'s Diameter";
            // 
            // DiameterText
            // 
            this.DiameterText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DiameterText.Location = new System.Drawing.Point(228, 161);
            this.DiameterText.Name = "DiameterText";
            this.DiameterText.Size = new System.Drawing.Size(129, 25);
            this.DiameterText.TabIndex = 1;
            this.DiameterText.Text = "DiameterText";
            this.DiameterText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FullNameText
            // 
            this.FullNameText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FullNameText.Location = new System.Drawing.Point(113, 238);
            this.FullNameText.Name = "FullNameText";
            this.FullNameText.Size = new System.Drawing.Size(359, 25);
            this.FullNameText.TabIndex = 3;
            this.FullNameText.Text = "FullNameText";
            this.FullNameText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(247, 213);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 25);
            this.label8.TabIndex = 2;
            this.label8.Text = "Person";
            // 
            // CodeText
            // 
            this.CodeText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CodeText.Location = new System.Drawing.Point(185, 323);
            this.CodeText.Name = "CodeText";
            this.CodeText.Size = new System.Drawing.Size(218, 25);
            this.CodeText.TabIndex = 5;
            this.CodeText.Text = "CodeText";
            this.CodeText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(246, 298);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(86, 25);
            this.label10.TabIndex = 4;
            this.label10.Text = "Product";
            // 
            // DescriptionText
            // 
            this.DescriptionText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DescriptionText.Location = new System.Drawing.Point(-7, 348);
            this.DescriptionText.Name = "DescriptionText";
            this.DescriptionText.Size = new System.Drawing.Size(601, 25);
            this.DescriptionText.TabIndex = 6;
            this.DescriptionText.Text = "DescriptionText";
            this.DescriptionText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PriceText
            // 
            this.PriceText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PriceText.Location = new System.Drawing.Point(218, 379);
            this.PriceText.Name = "PriceText";
            this.PriceText.Size = new System.Drawing.Size(148, 25);
            this.PriceText.TabIndex = 7;
            this.PriceText.Text = "PriceText";
            this.PriceText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AccountNumberText
            // 
            this.AccountNumberText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AccountNumberText.Location = new System.Drawing.Point(111, 457);
            this.AccountNumberText.Name = "AccountNumberText";
            this.AccountNumberText.Size = new System.Drawing.Size(366, 25);
            this.AccountNumberText.TabIndex = 9;
            this.AccountNumberText.Text = "AccountNumberText";
            this.AccountNumberText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(243, 432);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(91, 25);
            this.label14.TabIndex = 8;
            this.label14.Text = "Account";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(217, 68);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(138, 39);
            this.label15.TabIndex = 10;
            this.label15.Text = "Results";
            // 
            // ProductSubmitBT
            // 
            this.ProductSubmitBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductSubmitBT.Location = new System.Drawing.Point(145, 434);
            this.ProductSubmitBT.Name = "ProductSubmitBT";
            this.ProductSubmitBT.Size = new System.Drawing.Size(126, 35);
            this.ProductSubmitBT.TabIndex = 12;
            this.ProductSubmitBT.Text = "Submit";
            this.ProductSubmitBT.UseVisualStyleBackColor = true;
            this.ProductSubmitBT.Click += new System.EventHandler(this.ProductSubmitBT_Click);
            // 
            // PersonSubmitBT
            // 
            this.PersonSubmitBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PersonSubmitBT.Location = new System.Drawing.Point(145, 237);
            this.PersonSubmitBT.Name = "PersonSubmitBT";
            this.PersonSubmitBT.Size = new System.Drawing.Size(126, 35);
            this.PersonSubmitBT.TabIndex = 13;
            this.PersonSubmitBT.Text = "Submit";
            this.PersonSubmitBT.UseVisualStyleBackColor = true;
            this.PersonSubmitBT.Click += new System.EventHandler(this.PersonSubmitBT_Click);
            // 
            // RadiusSubmitBT
            // 
            this.RadiusSubmitBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RadiusSubmitBT.Location = new System.Drawing.Point(145, 114);
            this.RadiusSubmitBT.Name = "RadiusSubmitBT";
            this.RadiusSubmitBT.Size = new System.Drawing.Size(126, 35);
            this.RadiusSubmitBT.TabIndex = 14;
            this.RadiusSubmitBT.Text = "Submit";
            this.RadiusSubmitBT.UseVisualStyleBackColor = true;
            this.RadiusSubmitBT.Click += new System.EventHandler(this.RadiusSubmitBT_Click);
            // 
            // frm09Quiz1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(1118, 635);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.Name = "frm09Quiz1";
            this.Text = "09 QUIZ 1";
            this.Load += new System.EventHandler(this.frm09Quiz1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox RadiusTB;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AccountSubmitBT;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox AccountNumberTB;
        private System.Windows.Forms.TextBox PriceTB;
        private System.Windows.Forms.TextBox DescriptionTB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox CodeTB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox FullNameTB;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label AccountNumberText;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label PriceText;
        private System.Windows.Forms.Label DescriptionText;
        private System.Windows.Forms.Label CodeText;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label FullNameText;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label DiameterText;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button ProductSubmitBT;
        private System.Windows.Forms.Button RadiusSubmitBT;
        private System.Windows.Forms.Button PersonSubmitBT;
    }
}


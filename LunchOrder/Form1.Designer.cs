namespace LunchOrder
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbxMainCourse = new GroupBox();
            Salad = new RadioButton();
            Pizza = new RadioButton();
            Hamburger = new RadioButton();
            TotalGroup = new GroupBox();
            txtOrderTotal = new TextBox();
            label3 = new Label();
            txtSalesTax = new TextBox();
            label2 = new Label();
            txtSubTotal = new TextBox();
            label1 = new Label();
            btnPlaceOrder = new Button();
            btnExit = new Button();
            AddOnsGroup = new GroupBox();
            checkBox3 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            gbxMainCourse.SuspendLayout();
            TotalGroup.SuspendLayout();
            AddOnsGroup.SuspendLayout();
            SuspendLayout();
            // 
            // gbxMainCourse
            // 
            gbxMainCourse.Controls.Add(Salad);
            gbxMainCourse.Controls.Add(Pizza);
            gbxMainCourse.Controls.Add(Hamburger);
            gbxMainCourse.Location = new Point(32, 21);
            gbxMainCourse.Margin = new Padding(2);
            gbxMainCourse.Name = "gbxMainCourse";
            gbxMainCourse.Padding = new Padding(2);
            gbxMainCourse.Size = new Size(166, 90);
            gbxMainCourse.TabIndex = 0;
            gbxMainCourse.TabStop = false;
            gbxMainCourse.Text = "Main Course";
            // 
            // Salad
            // 
            Salad.AutoSize = true;
            Salad.Location = new Point(5, 66);
            Salad.Name = "Salad";
            Salad.Size = new Size(91, 19);
            Salad.TabIndex = 6;
            Salad.Text = "Salad - $6.75";
            Salad.UseVisualStyleBackColor = true;
            Salad.CheckedChanged += Salad_CheckedChanged;
            // 
            // Pizza
            // 
            Pizza.AutoSize = true;
            Pizza.Location = new Point(5, 41);
            Pizza.Name = "Pizza";
            Pizza.Size = new Size(89, 19);
            Pizza.TabIndex = 5;
            Pizza.Text = "Pizza - $6.95";
            Pizza.UseVisualStyleBackColor = true;
            Pizza.CheckedChanged += Pizza_CheckedChanged;
            // 
            // Hamburger
            // 
            Hamburger.AutoSize = true;
            Hamburger.Location = new Point(5, 21);
            Hamburger.Name = "Hamburger";
            Hamburger.Size = new Size(124, 19);
            Hamburger.TabIndex = 4;
            Hamburger.Text = "Hamburger - $7.95";
            Hamburger.UseVisualStyleBackColor = true;
            Hamburger.CheckedChanged += Hamburger_CheckedChanged;
            // 
            // TotalGroup
            // 
            TotalGroup.Controls.Add(txtOrderTotal);
            TotalGroup.Controls.Add(label3);
            TotalGroup.Controls.Add(txtSalesTax);
            TotalGroup.Controls.Add(label2);
            TotalGroup.Controls.Add(txtSubTotal);
            TotalGroup.Controls.Add(label1);
            TotalGroup.Location = new Point(32, 139);
            TotalGroup.Margin = new Padding(2);
            TotalGroup.Name = "TotalGroup";
            TotalGroup.Padding = new Padding(2);
            TotalGroup.Size = new Size(250, 107);
            TotalGroup.TabIndex = 1;
            TotalGroup.TabStop = false;
            TotalGroup.Text = "Order Total";
            // 
            // txtOrderTotal
            // 
            txtOrderTotal.Location = new Point(105, 72);
            txtOrderTotal.Margin = new Padding(2);
            txtOrderTotal.Name = "txtOrderTotal";
            txtOrderTotal.ReadOnly = true;
            txtOrderTotal.Size = new Size(106, 23);
            txtOrderTotal.TabIndex = 5;
            txtOrderTotal.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 74);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 4;
            label3.Text = "Order Total:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSalesTax
            // 
            txtSalesTax.Location = new Point(105, 46);
            txtSalesTax.Margin = new Padding(2);
            txtSalesTax.Name = "txtSalesTax";
            txtSalesTax.ReadOnly = true;
            txtSalesTax.Size = new Size(106, 23);
            txtSalesTax.TabIndex = 3;
            txtSalesTax.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 48);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 2;
            label2.Text = "Tax (7.75%):";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSubTotal
            // 
            txtSubTotal.Location = new Point(105, 20);
            txtSubTotal.Margin = new Padding(2);
            txtSubTotal.Name = "txtSubTotal";
            txtSubTotal.ReadOnly = true;
            txtSubTotal.Size = new Size(106, 23);
            txtSubTotal.TabIndex = 1;
            txtSubTotal.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 22);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 0;
            label1.Text = "Subtotal:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.Location = new Point(318, 146);
            btnPlaceOrder.Margin = new Padding(2);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(78, 23);
            btnPlaceOrder.TabIndex = 2;
            btnPlaceOrder.Text = "Place &Order";
            btnPlaceOrder.UseVisualStyleBackColor = true;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(318, 223);
            btnExit.Margin = new Padding(2);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(78, 23);
            btnExit.TabIndex = 3;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // AddOnsGroup
            // 
            AddOnsGroup.Controls.Add(checkBox3);
            AddOnsGroup.Controls.Add(checkBox2);
            AddOnsGroup.Controls.Add(checkBox1);
            AddOnsGroup.Location = new Point(220, 21);
            AddOnsGroup.Name = "AddOnsGroup";
            AddOnsGroup.Size = new Size(220, 90);
            AddOnsGroup.TabIndex = 4;
            AddOnsGroup.TabStop = false;
            AddOnsGroup.Text = "Add-on items";
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(6, 65);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(68, 19);
            checkBox3.TabIndex = 2;
            checkBox3.Text = "Addon3";
            checkBox3.UseVisualStyleBackColor = true;
            checkBox3.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(6, 42);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(68, 19);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "Addon2";
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(6, 22);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(68, 19);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Addon1";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Form1
            // 
            AcceptButton = btnPlaceOrder;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(452, 270);
            Controls.Add(AddOnsGroup);
            Controls.Add(btnExit);
            Controls.Add(btnPlaceOrder);
            Controls.Add(TotalGroup);
            Controls.Add(gbxMainCourse);
            Margin = new Padding(2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lunch Order";
            gbxMainCourse.ResumeLayout(false);
            gbxMainCourse.PerformLayout();
            TotalGroup.ResumeLayout(false);
            TotalGroup.PerformLayout();
            AddOnsGroup.ResumeLayout(false);
            AddOnsGroup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbxMainCourse;
        private GroupBox TotalGroup;
        private TextBox txtOrderTotal;
        private Label label3;
        private TextBox txtSalesTax;
        private Label label2;
        private TextBox txtSubTotal;
        private Label label1;
        private Button btnPlaceOrder;
        private Button btnExit;
        private RadioButton Salad;
        private RadioButton Pizza;
        private RadioButton Hamburger;
        private GroupBox AddOnsGroup;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
    }
}
namespace basic_calculator_Milos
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
            AC = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            txtDisplay = new TextBox();
            button16 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button20 = new Button();
            button21 = new Button();
            button22 = new Button();
            button23 = new Button();
            SuspendLayout();
            // 
            // AC
            // 
            AC.BackColor = Color.FromArgb(78, 205, 196);
            AC.FlatStyle = FlatStyle.Flat;
            AC.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            AC.ForeColor = Color.Black;
            AC.Location = new Point(11, 209);
            AC.Name = "AC";
            AC.Size = new Size(86, 73);
            AC.TabIndex = 1;
            AC.Text = "CLEAR";
            AC.UseVisualStyleBackColor = false;
            AC.Click += AC_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(78, 205, 196);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(104, 209);
            button1.Name = "button1";
            button1.Size = new Size(86, 73);
            button1.TabIndex = 2;
            button1.Text = "+/-";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(78, 205, 196);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(197, 209);
            button2.Name = "button2";
            button2.Size = new Size(86, 73);
            button2.TabIndex = 3;
            button2.Text = "←";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(252, 185, 170);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button3.ForeColor = Color.Black;
            button3.Location = new Point(288, 209);
            button3.Name = "button3";
            button3.Size = new Size(86, 73);
            button3.TabIndex = 4;
            button3.Text = "÷";
            button3.UseVisualStyleBackColor = false;
            button3.Click += OperatorButton_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(243, 139, 168);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            button4.ForeColor = Color.FromArgb(205, 214, 244);
            button4.Location = new Point(288, 367);
            button4.Name = "button4";
            button4.Size = new Size(86, 73);
            button4.TabIndex = 8;
            button4.Text = "-";
            button4.UseVisualStyleBackColor = false;
            button4.Click += OperatorButton_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(42, 42, 62);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button5.ForeColor = Color.FromArgb(205, 214, 244);
            button5.Location = new Point(197, 288);
            button5.Name = "button5";
            button5.Size = new Size(86, 73);
            button5.TabIndex = 7;
            button5.Text = "9";
            button5.UseVisualStyleBackColor = false;
            button5.Click += NumberButton_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(42, 42, 62);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button6.ForeColor = Color.FromArgb(205, 214, 244);
            button6.Location = new Point(104, 288);
            button6.Name = "button6";
            button6.Size = new Size(86, 73);
            button6.TabIndex = 6;
            button6.Text = "8";
            button6.UseVisualStyleBackColor = false;
            button6.Click += NumberButton_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(42, 42, 62);
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button7.ForeColor = Color.FromArgb(205, 214, 244);
            button7.Location = new Point(11, 288);
            button7.Name = "button7";
            button7.Size = new Size(86, 73);
            button7.TabIndex = 5;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = false;
            button7.Click += NumberButton_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(243, 139, 168);
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            button8.ForeColor = Color.FromArgb(205, 214, 244);
            button8.Location = new Point(288, 445);
            button8.Name = "button8";
            button8.Size = new Size(86, 73);
            button8.TabIndex = 12;
            button8.Text = "+";
            button8.UseVisualStyleBackColor = false;
            button8.Click += OperatorButton_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(42, 42, 62);
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button9.ForeColor = Color.FromArgb(205, 214, 244);
            button9.Location = new Point(197, 367);
            button9.Name = "button9";
            button9.Size = new Size(86, 73);
            button9.TabIndex = 11;
            button9.Text = "6";
            button9.UseVisualStyleBackColor = false;
            button9.Click += NumberButton_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(42, 42, 62);
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button10.ForeColor = Color.FromArgb(205, 214, 244);
            button10.Location = new Point(104, 367);
            button10.Name = "button10";
            button10.Size = new Size(86, 73);
            button10.TabIndex = 10;
            button10.Text = "5";
            button10.UseVisualStyleBackColor = false;
            button10.Click += NumberButton_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.FromArgb(42, 42, 62);
            button11.FlatAppearance.BorderSize = 0;
            button11.FlatStyle = FlatStyle.Flat;
            button11.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button11.ForeColor = Color.FromArgb(205, 214, 244);
            button11.Location = new Point(11, 367);
            button11.Name = "button11";
            button11.Size = new Size(86, 73);
            button11.TabIndex = 9;
            button11.Text = "4";
            button11.UseVisualStyleBackColor = false;
            button11.Click += NumberButton_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.FromArgb(166, 227, 161);
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            button12.ForeColor = Color.White;
            button12.Location = new Point(288, 525);
            button12.Name = "button12";
            button12.Size = new Size(86, 73);
            button12.TabIndex = 16;
            button12.Text = "=";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.BackColor = Color.FromArgb(42, 42, 62);
            button13.FlatAppearance.BorderSize = 0;
            button13.FlatStyle = FlatStyle.Flat;
            button13.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button13.ForeColor = Color.FromArgb(205, 214, 244);
            button13.Location = new Point(197, 445);
            button13.Name = "button13";
            button13.Size = new Size(86, 73);
            button13.TabIndex = 15;
            button13.Text = "3";
            button13.UseVisualStyleBackColor = false;
            button13.Click += NumberButton_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.FromArgb(42, 42, 62);
            button14.FlatAppearance.BorderSize = 0;
            button14.FlatStyle = FlatStyle.Flat;
            button14.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button14.ForeColor = Color.FromArgb(205, 214, 244);
            button14.Location = new Point(104, 445);
            button14.Name = "button14";
            button14.Size = new Size(86, 73);
            button14.TabIndex = 14;
            button14.Text = "2";
            button14.UseVisualStyleBackColor = false;
            button14.Click += NumberButton_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.FromArgb(42, 42, 62);
            button15.FlatAppearance.BorderSize = 0;
            button15.FlatStyle = FlatStyle.Flat;
            button15.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button15.ForeColor = Color.FromArgb(205, 214, 244);
            button15.Location = new Point(11, 445);
            button15.Name = "button15";
            button15.Size = new Size(86, 73);
            button15.TabIndex = 13;
            button15.Text = "1";
            button15.UseVisualStyleBackColor = false;
            button15.Click += NumberButton_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.FromArgb(42, 42, 62);
            button17.FlatAppearance.BorderSize = 0;
            button17.FlatStyle = FlatStyle.Flat;
            button17.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button17.ForeColor = Color.FromArgb(205, 214, 244);
            button17.Location = new Point(197, 525);
            button17.Name = "button17";
            button17.Size = new Size(86, 73);
            button17.TabIndex = 19;
            button17.Text = "%";
            button17.UseVisualStyleBackColor = false;
            button17.Click += OperatorButton_Click;
            // 
            // button18
            // 
            button18.BackColor = Color.FromArgb(42, 42, 62);
            button18.FlatAppearance.BorderSize = 0;
            button18.FlatStyle = FlatStyle.Flat;
            button18.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button18.ForeColor = Color.FromArgb(205, 214, 244);
            button18.Location = new Point(104, 525);
            button18.Name = "button18";
            button18.Size = new Size(86, 73);
            button18.TabIndex = 18;
            button18.Text = ".";
            button18.UseVisualStyleBackColor = false;
            button18.Click += button18_Click;
            // 
            // button19
            // 
            button19.BackColor = Color.FromArgb(42, 42, 62);
            button19.FlatAppearance.BorderSize = 0;
            button19.FlatStyle = FlatStyle.Flat;
            button19.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button19.ForeColor = Color.FromArgb(205, 214, 244);
            button19.Location = new Point(11, 525);
            button19.Name = "button19";
            button19.Size = new Size(86, 73);
            button19.TabIndex = 17;
            button19.Text = "0";
            button19.UseVisualStyleBackColor = false;
            button19.Click += NumberButton_Click;
            // 
            // txtDisplay
            // 
            txtDisplay.BackColor = Color.FromArgb(49, 50, 68);
            txtDisplay.BorderStyle = BorderStyle.None;
            txtDisplay.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDisplay.ForeColor = Color.FromArgb(205, 214, 244);
            txtDisplay.Location = new Point(11, 107);
            txtDisplay.Multiline = true;
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(363, 96);
            txtDisplay.TabIndex = 20;
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            txtDisplay.TextChanged += txtDisplay_TextChanged;
            // 
            // button16
            // 
            button16.BackColor = Color.FromArgb(243, 139, 168);
            button16.FlatAppearance.BorderSize = 0;
            button16.FlatStyle = FlatStyle.Flat;
            button16.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            button16.ForeColor = Color.FromArgb(205, 214, 244);
            button16.Location = new Point(288, 288);
            button16.Name = "button16";
            button16.Size = new Size(86, 73);
            button16.TabIndex = 21;
            button16.Text = "x";
            button16.UseVisualStyleBackColor = false;
            button16.Click += OperatorButton_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(49, 50, 68);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI Light", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.FromArgb(205, 214, 244);
            textBox1.Location = new Point(11, 62);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(363, 45);
            textBox1.TabIndex = 22;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(30, 30, 46);
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Bernard MT Condensed", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.FromArgb(205, 214, 244);
            textBox2.Location = new Point(29, 9);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(328, 44);
            textBox2.TabIndex = 23;
            textBox2.Text = "CALCULATOR";
            textBox2.TextAlign = HorizontalAlignment.Center;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // button20
            // 
            button20.BackColor = Color.FromArgb(49, 50, 68);
            button20.FlatAppearance.BorderSize = 0;
            button20.FlatStyle = FlatStyle.Flat;
            button20.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            button20.ForeColor = Color.FromArgb(205, 214, 244);
            button20.Location = new Point(12, 209);
            button20.Name = "button20";
            button20.Size = new Size(86, 73);
            button20.TabIndex = 1;
            button20.Text = "CLEAR";
            button20.UseVisualStyleBackColor = false;
            button20.Click += AC_Click;
            // 
            // button21
            // 
            button21.BackColor = Color.FromArgb(49, 50, 68);
            button21.FlatAppearance.BorderSize = 0;
            button21.FlatStyle = FlatStyle.Flat;
            button21.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            button21.ForeColor = Color.FromArgb(205, 214, 244);
            button21.Location = new Point(105, 209);
            button21.Name = "button21";
            button21.Size = new Size(86, 73);
            button21.TabIndex = 2;
            button21.Text = "+/-";
            button21.UseVisualStyleBackColor = false;
            button21.Click += button1_Click;
            // 
            // button22
            // 
            button22.BackColor = Color.FromArgb(49, 50, 68);
            button22.FlatAppearance.BorderSize = 0;
            button22.FlatStyle = FlatStyle.Flat;
            button22.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            button22.ForeColor = Color.FromArgb(205, 214, 244);
            button22.Location = new Point(198, 209);
            button22.Name = "button22";
            button22.Size = new Size(86, 73);
            button22.TabIndex = 3;
            button22.Text = "←";
            button22.UseVisualStyleBackColor = false;
            button22.Click += button2_Click;
            // 
            // button23
            // 
            button23.BackColor = Color.FromArgb(243, 139, 168);
            button23.FlatAppearance.BorderSize = 0;
            button23.FlatStyle = FlatStyle.Flat;
            button23.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            button23.ForeColor = Color.FromArgb(205, 214, 244);
            button23.Location = new Point(289, 209);
            button23.Name = "button23";
            button23.Size = new Size(86, 73);
            button23.TabIndex = 4;
            button23.Text = "÷";
            button23.UseVisualStyleBackColor = false;
            button23.Click += OperatorButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 46);
            ClientSize = new Size(386, 621);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(button16);
            Controls.Add(txtDisplay);
            Controls.Add(button17);
            Controls.Add(button18);
            Controls.Add(button19);
            Controls.Add(button12);
            Controls.Add(button13);
            Controls.Add(button14);
            Controls.Add(button15);
            Controls.Add(button8);
            Controls.Add(button9);
            Controls.Add(button10);
            Controls.Add(button11);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button23);
            Controls.Add(button3);
            Controls.Add(button22);
            Controls.Add(button2);
            Controls.Add(button21);
            Controls.Add(button1);
            Controls.Add(button20);
            Controls.Add(AC);
            Name = "Form1";
            Text = "a";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button AC;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button17;
        private Button button18;
        private Button button19;
        private TextBox txtDisplay;
        private Button button16;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button20;
        private Button button21;
        private Button button22;
        private Button button23;
    }
}

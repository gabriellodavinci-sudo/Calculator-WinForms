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
            SuspendLayout();
            // 
            // AC
            // 
            AC.BackColor = Color.DarkGray;
            AC.FlatStyle = FlatStyle.Flat;
            AC.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            AC.ForeColor = Color.Black;
            AC.Location = new Point(10, 157);
            AC.Margin = new Padding(3, 2, 3, 2);
            AC.Name = "AC";
            AC.Size = new Size(75, 55);
            AC.TabIndex = 1;
            AC.Text = "CLEAR";
            AC.UseVisualStyleBackColor = false;
            AC.Click += AC_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkGray;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(91, 157);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(75, 55);
            button1.TabIndex = 2;
            button1.Text = "+/-";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkGray;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(172, 157);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(75, 55);
            button2.TabIndex = 3;
            button2.Text = "←";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkSlateBlue;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button3.ForeColor = Color.WhiteSmoke;
            button3.Location = new Point(252, 157);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(75, 55);
            button3.TabIndex = 4;
            button3.Text = "÷";
            button3.UseVisualStyleBackColor = false;
            button3.Click += OperatorButton_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkSlateBlue;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button4.ForeColor = Color.WhiteSmoke;
            button4.Location = new Point(252, 275);
            button4.Margin = new Padding(3, 2, 3, 2);
            button4.Name = "button4";
            button4.Size = new Size(75, 55);
            button4.TabIndex = 8;
            button4.Text = "-";
            button4.UseVisualStyleBackColor = false;
            button4.Click += OperatorButton_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.LightGray;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button5.ForeColor = Color.Black;
            button5.Location = new Point(172, 216);
            button5.Margin = new Padding(3, 2, 3, 2);
            button5.Name = "button5";
            button5.Size = new Size(75, 55);
            button5.TabIndex = 7;
            button5.Text = "9";
            button5.UseVisualStyleBackColor = false;
            button5.Click += NumberButton_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.LightGray;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button6.ForeColor = Color.Black;
            button6.Location = new Point(91, 216);
            button6.Margin = new Padding(3, 2, 3, 2);
            button6.Name = "button6";
            button6.Size = new Size(75, 55);
            button6.TabIndex = 6;
            button6.Text = "8";
            button6.UseVisualStyleBackColor = false;
            button6.Click += NumberButton_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.LightGray;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button7.ForeColor = Color.Black;
            button7.Location = new Point(10, 216);
            button7.Margin = new Padding(3, 2, 3, 2);
            button7.Name = "button7";
            button7.Size = new Size(75, 55);
            button7.TabIndex = 5;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = false;
            button7.Click += NumberButton_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.DarkSlateBlue;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button8.ForeColor = Color.WhiteSmoke;
            button8.Location = new Point(252, 334);
            button8.Margin = new Padding(3, 2, 3, 2);
            button8.Name = "button8";
            button8.Size = new Size(75, 55);
            button8.TabIndex = 12;
            button8.Text = "+";
            button8.UseVisualStyleBackColor = false;
            button8.Click += OperatorButton_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.LightGray;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button9.ForeColor = Color.Black;
            button9.Location = new Point(172, 275);
            button9.Margin = new Padding(3, 2, 3, 2);
            button9.Name = "button9";
            button9.Size = new Size(75, 55);
            button9.TabIndex = 11;
            button9.Text = "6";
            button9.UseVisualStyleBackColor = false;
            button9.Click += NumberButton_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.LightGray;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button10.ForeColor = Color.Black;
            button10.Location = new Point(91, 275);
            button10.Margin = new Padding(3, 2, 3, 2);
            button10.Name = "button10";
            button10.Size = new Size(75, 55);
            button10.TabIndex = 10;
            button10.Text = "5";
            button10.UseVisualStyleBackColor = false;
            button10.Click += NumberButton_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.LightGray;
            button11.FlatStyle = FlatStyle.Flat;
            button11.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button11.ForeColor = Color.Black;
            button11.Location = new Point(10, 275);
            button11.Margin = new Padding(3, 2, 3, 2);
            button11.Name = "button11";
            button11.Size = new Size(75, 55);
            button11.TabIndex = 9;
            button11.Text = "4";
            button11.UseVisualStyleBackColor = false;
            button11.Click += NumberButton_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.DarkSlateBlue;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button12.ForeColor = Color.WhiteSmoke;
            button12.Location = new Point(252, 394);
            button12.Margin = new Padding(3, 2, 3, 2);
            button12.Name = "button12";
            button12.Size = new Size(75, 55);
            button12.TabIndex = 16;
            button12.Text = "=";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.BackColor = Color.LightGray;
            button13.FlatStyle = FlatStyle.Flat;
            button13.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button13.ForeColor = Color.Black;
            button13.Location = new Point(172, 334);
            button13.Margin = new Padding(3, 2, 3, 2);
            button13.Name = "button13";
            button13.Size = new Size(75, 55);
            button13.TabIndex = 15;
            button13.Text = "3";
            button13.UseVisualStyleBackColor = false;
            button13.Click += NumberButton_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.LightGray;
            button14.FlatStyle = FlatStyle.Flat;
            button14.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button14.ForeColor = Color.Black;
            button14.Location = new Point(91, 334);
            button14.Margin = new Padding(3, 2, 3, 2);
            button14.Name = "button14";
            button14.Size = new Size(75, 55);
            button14.TabIndex = 14;
            button14.Text = "2";
            button14.UseVisualStyleBackColor = false;
            button14.Click += NumberButton_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.LightGray;
            button15.FlatStyle = FlatStyle.Flat;
            button15.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button15.ForeColor = Color.Black;
            button15.Location = new Point(10, 334);
            button15.Margin = new Padding(3, 2, 3, 2);
            button15.Name = "button15";
            button15.Size = new Size(75, 55);
            button15.TabIndex = 13;
            button15.Text = "1";
            button15.UseVisualStyleBackColor = false;
            button15.Click += NumberButton_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.LightGray;
            button17.FlatStyle = FlatStyle.Flat;
            button17.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button17.ForeColor = Color.Black;
            button17.Location = new Point(172, 394);
            button17.Margin = new Padding(3, 2, 3, 2);
            button17.Name = "button17";
            button17.Size = new Size(75, 55);
            button17.TabIndex = 19;
            button17.Text = "%";
            button17.UseVisualStyleBackColor = false;
            button17.Click += OperatorButton_Click;
            // 
            // button18
            // 
            button18.BackColor = Color.LightGray;
            button18.FlatStyle = FlatStyle.Flat;
            button18.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button18.ForeColor = Color.Black;
            button18.Location = new Point(91, 394);
            button18.Margin = new Padding(3, 2, 3, 2);
            button18.Name = "button18";
            button18.Size = new Size(75, 55);
            button18.TabIndex = 18;
            button18.Text = ".";
            button18.UseVisualStyleBackColor = false;
            button18.Click += button18_Click;
            // 
            // button19
            // 
            button19.BackColor = Color.LightGray;
            button19.FlatStyle = FlatStyle.Flat;
            button19.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button19.ForeColor = Color.Black;
            button19.Location = new Point(10, 394);
            button19.Margin = new Padding(3, 2, 3, 2);
            button19.Name = "button19";
            button19.Size = new Size(75, 55);
            button19.TabIndex = 17;
            button19.Text = "0";
            button19.UseVisualStyleBackColor = false;
            button19.Click += NumberButton_Click;
            // 
            // txtDisplay
            // 
            txtDisplay.BackColor = Color.CornflowerBlue;
            txtDisplay.BorderStyle = BorderStyle.None;
            txtDisplay.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDisplay.ForeColor = Color.Gainsboro;
            txtDisplay.Location = new Point(-1, 80);
            txtDisplay.Margin = new Padding(3, 2, 3, 2);
            txtDisplay.Multiline = true;
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(328, 72);
            txtDisplay.TabIndex = 20;
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            txtDisplay.TextChanged += txtDisplay_TextChanged;
            // 
            // button16
            // 
            button16.BackColor = Color.DarkSlateBlue;
            button16.FlatStyle = FlatStyle.Flat;
            button16.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            button16.ForeColor = Color.WhiteSmoke;
            button16.Location = new Point(252, 216);
            button16.Margin = new Padding(3, 2, 3, 2);
            button16.Name = "button16";
            button16.Size = new Size(75, 55);
            button16.TabIndex = 21;
            button16.Text = "x";
            button16.UseVisualStyleBackColor = false;
            button16.Click += OperatorButton_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.CornflowerBlue;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.Gainsboro;
            textBox1.Location = new Point(27, 42);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(300, 34);
            textBox1.TabIndex = 22;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.CornflowerBlue;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Bernard MT Condensed", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.Indigo;
            textBox2.Location = new Point(27, 9);
            textBox2.Margin = new Padding(3, 2, 3, 2);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(287, 41);
            textBox2.TabIndex = 23;
            textBox2.Text = "CALCULATOR";
            textBox2.TextAlign = HorizontalAlignment.Center;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(338, 466);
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
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(AC);
            Margin = new Padding(3, 2, 3, 2);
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
    }
}

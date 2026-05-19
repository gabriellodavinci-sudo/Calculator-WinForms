using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace basic_calculator_Milos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private string GetLastNumber()
        {
            if (string.IsNullOrEmpty(txtDisplay.Text))
                return "";

            int lastOp = txtDisplay.Text.LastIndexOfAny(new char[] { '+', '-', 'x', '÷' });
            return lastOp == -1 ? txtDisplay.Text : txtDisplay.Text.Substring(lastOp + 1);
        }

       
        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string number = btn.Text;
            string lastNumber = GetLastNumber();

            if (lastNumber == "0" && number == "0")
                return;

            if (lastNumber == "0" && number != "0")
                txtDisplay.Text = txtDisplay.Text[..^1] + number;
            else
                txtDisplay.Text += number;
        }

     
        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string op = btn.Text;

            if (string.IsNullOrEmpty(txtDisplay.Text))
                return;

            char lastChar = txtDisplay.Text.Last();

            if ("+-x÷".Contains(lastChar))
                txtDisplay.Text = txtDisplay.Text[..^1] + op;
            else
                txtDisplay.Text += op;
        }

 
        private void button18_Click(object sender, EventArgs e)
        {
            string lastNumber = GetLastNumber();
            if (!lastNumber.Contains("."))
                txtDisplay.Text += ".";
        }

    
        private void button1_Click(object sender, EventArgs e)
        {
            string text = txtDisplay.Text;
            if (string.IsNullOrEmpty(text))
                return;

        
            char lastChar = text[text.Length - 1];
            if ("+-*/".Contains(lastChar))
                return;

            
            int j = text.Length - 1;
            while (j >= 0 && (char.IsDigit(text[j]) || text[j] == '.'))
                j--;
            int numberStart = j + 1;

          
            if (numberStart >= text.Length)
                return;

           
            int signIndex = -1;
            if (numberStart > 0 && text[numberStart - 1] == '-')
            {
        
                if (numberStart - 1 == 0 || "+-*/".Contains(text[numberStart - 2]))
                    signIndex = numberStart - 1;
            }

            if (signIndex >= 0)
            {
                
                txtDisplay.Text = text.Remove(signIndex, 1);
            }
            else
            {
              
                txtDisplay.Text = text.Insert(numberStart, "-");
            }
        }




    
        private void AC_Click(object sender, EventArgs e)
        {
            txtDisplay.Clear();
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
                txtDisplay.Text = txtDisplay.Text[..^1];
        }

       
        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text = txtDisplay.Text; 
            try
            {
                string expr = txtDisplay.Text
                    .Replace("x", "*")
                    .Replace("÷", "/")
                    .Replace("%", "*0.01");

                var result = new DataTable().Compute(expr, null);
                txtDisplay.Text = result.ToString();
            }
            catch
            {
                txtDisplay.Text = "Error";
            }
        }

       
        private void txtDisplay_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}

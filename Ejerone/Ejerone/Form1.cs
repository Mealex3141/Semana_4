using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejerone
{
    public partial class Form1 : Form
    {
        private double? storedValue = null;
        private string currentOp = null;
        private bool startNewEntry = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnDigit_Click(object sender, EventArgs e)
        {
            var b = sender as Button;
            if (b == null) return;
            if (startNewEntry || textBoxDisplay.Text == "0")
            {
                textBoxDisplay.Text = b.Text;
                startNewEntry = false;
            }
            else
            {
                textBoxDisplay.Text += b.Text;
            }
        }

        private void btnOperator_Click(object sender, EventArgs e)
        {
            var b = sender as Button;
            if (b == null) return;
            double value;
            if (!double.TryParse(textBoxDisplay.Text, out value)) return;

            if (storedValue == null)
            {
                storedValue = value;
            }
            else if (!startNewEntry)
            {
                // calcular con la operasiom
                storedValue = Calculate(storedValue.Value, value, currentOp);
                textBoxDisplay.Text = storedValue.ToString();
            }

            currentOp = b.Text;
            startNewEntry = true;
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            double value;
            if (!double.TryParse(textBoxDisplay.Text, out value)) return;
            if (storedValue == null || string.IsNullOrEmpty(currentOp)) return;

            double result = Calculate(storedValue.Value, value, currentOp);
            textBoxDisplay.Text = result.ToString();
            storedValue = null;
            currentOp = null;
            startNewEntry = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text = "0";
            storedValue = null;
            currentOp = null;
            startNewEntry = true;
        }

        private void btnUnary_Click(object sender, EventArgs e)
        {
            var b = sender as Button;
            if (b == null) return;
            double value;
            if (!double.TryParse(textBoxDisplay.Text, out value)) return;

            double result;
            switch (b.Text)
            {
                case "Sin":
                    result = Math.Sin(value); 
                    break;
                case "Cos":
                    result = Math.Cos(value); 
                    break;
                case "Tan":
                    result = Math.Tan(value); 
                    break;
                case "Log":
                    // log10
                    result = value > 0 ? Math.Log10(value) : double.NaN;
                    break;
                case "Ln":
                    // log natural
                    result = value > 0 ? Math.Log(value) : double.NaN;
                    break;
                default:
                    return;
            }

            textBoxDisplay.Text = result.ToString();
            
            storedValue = null;
            currentOp = null;
            startNewEntry = true;
        }

        private double Calculate(double a, double b, string op)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/": return b == 0 ? double.NaN : a / b;
                case "^": return Math.Pow(a, b);
                default: return b;
            }
        }
    }
}

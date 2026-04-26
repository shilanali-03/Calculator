using System;
using System.Windows.Forms;

namespace ShilanMiniräknare
{
    public partial class Form1 : Form
    {
        long storedValue = 0;
        string operation = null;
        bool newInput = true;
        bool lastWasEqual = false;
        long lastOperand = 0;

        public Form1()
        {
            InitializeComponent();
            //ResultBox.ReadOnly = true;
        }
            
        private void Nummer_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (newInput)
            {
                ResultBox.Text = btn.Text;
                newInput = false;
            }
            else
            {
                ResultBox.Text += btn.Text;
            }
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            long current = Convert.ToInt64(ResultBox.Text);

            
            if (lastWasEqual)
            {
                lastWasEqual = false;
                storedValue = Convert.ToInt64(ResultBox.Text);
            }
            //om gammal operation och kollar operator som finns sen innan
            if (operation != null && !newInput)
            {
                storedValue = Calculate(storedValue, current, operation);
                ResultBox.Text = storedValue.ToString();
            }
            else if (operation == null)
            {
                storedValue = current;
            }

            operation = btn.Text;
            lastOperand = current;
            newInput = true;
        }

        private void EqualButton_Click(object sender, EventArgs e)
        {
            long current = Convert.ToInt64(ResultBox.Text);
            if (operation == null) return;

            //trycks lika med flera gånger så räknas allt korrekt pga else sats
            if (!lastWasEqual)
            {
                lastOperand = current;
                storedValue = Calculate(storedValue, current, operation);
            }
            else
            {
                storedValue = Calculate(storedValue, lastOperand, operation);
            }

            ResultBox.Text = storedValue.ToString();
            newInput = true;
            lastWasEqual = true;
        }

        //funktion för att räkna ut kalkylationer med de olika operationerna
        private long Calculate(long a, long b, string op)
        {
            switch (op)
            {
                case "+":
                    return a + b;
                case "-":
                    return a - b;
                case "x":
                    return a * b;
                case "/":
                    if (b == 0)
                    {
                        MessageBox.Show("Kan inte dela med noll!", "Fel");
                            
                        return a;
                    }
                    return a / b;
                default:
                    return b;
            }
        }

        //reset knappen
        private void button16_Click(object sender, EventArgs e)
        {
            storedValue = 0;
            operation = null;
            newInput = true;
            lastWasEqual = false;
            lastOperand = 0;
            ResultBox.Text = "0";
        }

        private void ResultBox_TextChanged(object sender, EventArgs e)
        {
            ResultBox.ReadOnly = true;
        }
    }
}
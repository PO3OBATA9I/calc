using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        double firstNum, secondNum;
        string currentOper;
        bool isSecondNum = false;
        public Form1()
        {
            InitializeComponent();
        }

        //ввод нажатых цифр на экран в label
        private void buttonZero_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            Result.Text += b.Text;
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            currentOper = b.Text; //записываем выбранный знак в переменную
            Convert.ToDouble(Result.Text);
            Result.Text = "0";
            isSecondNum = true;

        }
    }
}

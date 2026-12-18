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
            Result.TextAlign = HorizontalAlignment.Right; //текст справа
        }

        //ввод нажатых цифр на экран в label
        private void buttonZero_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            // если на экране 0, заменяем его на цифру, а не дописываем (чтобы не было 02746)
            if (Result.Text == "0")
            {
                Result.Text = b.Text;
            }
            else
            {
                Result.Text += b.Text;
            }
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            currentOper = b.Text; //записываем выбранный знак в переменную

            //сохраняем первое число в переменную firstNum (только если второе ещё не вводили)
            if (!isSecondNum)
            {
                firstNum = Convert.ToDouble(Result.Text);
            }

            Result.Text = "0";
            isSecondNum = true;
        }

        //для -, *, / вызываем ту же логику, что и для плюса
        private void buttonMinus_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            buttonPlus_Click(sender, e);
        }

        private void buttonMult_Click(object sender, EventArgs e)
        {
            buttonPlus_Click(sender, e);
        }

        private void buttonRazdelet_Click(object sender, EventArgs e)
        {
            buttonPlus_Click(sender, e);
        }

        //кнопка "="
        private void buttonEquals_Click(object sender, EventArgs e)
        {
            // Если оператор ещё не нажимали — ничего не делаем
            if (!isSecondNum) return;

            secondNum = Convert.ToDouble(Result.Text); //берем второе число с экрана
            double res = 0; //переменная для результата

            switch (currentOper)
            {
                case "+":
                    res = firstNum + secondNum;
                    break;
                case "-":
                    res = firstNum - secondNum;
                    break;
                case "*":
                    res = firstNum * secondNum;
                    break;
                case "/":
                    // Проверка деления на ноль
                    if (secondNum == 0)
                    {
                        MessageBox.Show("На ноль делить нельзя!","Предупреждение",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        buttonDel_Click(sender, e); //сбрасываем всё
                        return;
                    }
                    res = firstNum / secondNum;
                    break;
            }

            Result.Text = res.ToString(); //выводим результат в label
            isSecondNum = false; //сбрасываем флаг
        }

        private void buttonDot_Click(object sender, EventArgs e)
        {

            Button b = (Button)sender;

            // Добавляем разделитель, только если его ещё нет в числе
            if (!Result.Text.Contains(",") && !Result.Text.Contains("."))
            {
                Result.Text += b.Text; // берет точку или запятую с самой кнопки

            }
        }

        //кнопка C (очистка)
        private void buttonDel_Click(object sender, EventArgs e)
        {
            firstNum = 0;
            secondNum = 0;
            currentOper = "";
            isSecondNum = false;
            Result.Text = "0"; 
        }
    }
}
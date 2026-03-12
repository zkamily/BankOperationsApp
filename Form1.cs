using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private Currency[] currencies;
        private Check account;
        private double summa;

        public Form1()
        {
            InitializeComponent();
            Data();

            
        }

        public class Currency
        {
            private string val; // название валюты
            private double k; // курс
            public Currency(string valu, double rate) // обьекты класса
            {
                val = valu; 
                k = rate; 
            }
            public string GetVal() // возвращает название валюты
            {
                return val;
            }

            public double ToRubles(double not_rubles) // конвертирует в рубли
            {
                return not_rubles * k;
            }
            public double FromRubles(double rubles) // конвертирует с рубля
            {
                return rubles / k;
            }
        }

        public class Check
        {
            private double balance; // баланс счета
            private Currency current_currency; // текущая валюта
            public Check(double bal, Currency currency) // обьекты класса
            {
                balance = bal;
                current_currency = currency;
            }
            public double GetBalanceInChosenCurrency(Currency random_currency)
            {
                return random_currency.FromRubles(balance);
            }
           
            public double GetBalance()
            {
                return balance;
            }

            public int GetIndexCurrency()
            {
                if (current_currency.GetVal() == "RUB") return 0;
                else if (current_currency.GetVal() == "ZAR") return 1;
                else return 2;
            }

            public void SetBalance(double new_balance)
            {
                balance = new_balance;
            }
        }

        private void Data()
        {
            currencies = new Currency[]
            {
                new Currency("RUB", 1.0),   
                new Currency("ZAR", 4.8),   
                new Currency("CAD", 58.3)   
            };
            account = new Check(10000.0, currencies[0]);
        }

        private void UpdateBalance()
        {
            Currency curr = currencies[comboBox1.SelectedIndex];
            textBox1.Text = account.GetBalanceInChosenCurrency(curr).ToString("F2");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Currency curr = currencies[comboBox1.SelectedIndex]; // выбранная валюта

            textBox1.Text = account.GetBalance().ToString(); // выводим баланс 
        }
        
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateBalance();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        { 

        }

        private void button1_Click(object sender, EventArgs e) // зачислить
        {
            // сумма транзакции в рублях
            summa = currencies[comboBox2.SelectedIndex].ToRubles(double.Parse(textBox2.Text));

            account.SetBalance(account.GetBalanceInChosenCurrency(currencies[0]) + summa);

            Currency curr = currencies[comboBox1.SelectedIndex];
            textBox1.Text = account.GetBalanceInChosenCurrency(curr).ToString("F2");
        }

        private void button2_Click(object sender, EventArgs e) // снять
        {
            // сумма транзакции в рублях
            summa = currencies[comboBox2.SelectedIndex].ToRubles(double.Parse(textBox2.Text));

            account.SetBalance(account.GetBalanceInChosenCurrency(currencies[0]) - summa);

            Currency curr = currencies[comboBox1.SelectedIndex];
            textBox1.Text = account.GetBalanceInChosenCurrency(curr).ToString("F2");
        }
    }
}

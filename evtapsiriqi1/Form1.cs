using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace evtapsiriqi1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string password = textBox1.Text;

            if (IsValidPassword(password))
            {
                MessageBox.Show("Şifrə düzgündür!");
            }
            else
            {
                MessageBox.Show("Şifrə düzgün deyil!");
            }
        }

        private bool IsValidPassword(string password)
        {
            if (password.Length < 8)
            {
                return false;
            }
            if (!password.Any(char.IsUpper)) 
            {
                return false;
            }
            if (!password.Any(char.IsLower)) 
            {
                return false;
            }
            if (!password.Any(char.IsDigit)) 
            {
                return false;
            }
            if (!Regex.IsMatch(password, @"[@#$%!*]")) 
            {
                return false;
            }

            string[] check = { "123", "abc", "qwerty" }; 
            foreach (string s in check)
            {
                if (password.ToLower().Contains(s))
                {
                    return false;
                }
            }

            return true;
        }
    }
}

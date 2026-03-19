using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task6
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void buttonBook_Click(object sender, EventArgs e)
        {
            BankAccount bankAccount = new BankAccount("acc2");
            labelDeposit.Text = bankAccount.Deposit(500);
            labelWithdraw1.Text = bankAccount.Withdraw(200);
            labelWithdraw2.Text = bankAccount.Withdraw(400);
        }
    }
}

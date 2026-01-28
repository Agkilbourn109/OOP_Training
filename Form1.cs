using System.Drawing.Text;

namespace OOP_Training
{
    public partial class Form1 : Form
    {

        List<BankAccount> BankAccounts = new List<BankAccount>();
        //exists in the global class instead of a single object
        //can be called upon from anywhere, also should always start with caps for global
        public Form1()
        {
            InitializeComponent();

            //BankAccount bankAccount = new BankAccount("Alex Kilbourn");
            //bankAccount.Owner = "Alex Kilbourn";
            //bankAccount.AccountNumber = Guid.NewGuid();
            //bankAccount.Balance = 300;

            //BankAccount bankAccount2 = new BankAccount("Elon Musk");
            //bankAccount2.Owner = "Elon Musk";
            //bankAccount2.AccountNumber = Guid.NewGuid();
            //bankAccount2.Balance = 30000;

            //BankAccount bankAccount3 = new BankAccount("Saldina Nurak");//Guid.NewGuid() creates
            //bankAccount3.Owner = "Saldina Nurak";                     random genration of letters
            //bankAccount3.AccountNumber = Guid.NewGuid();
            //bankAccount3.Balance = 0;

            //BankAccount bankAccount4 = new BankAccount("Bill Gates");
            //constructor in bankaccount file does all the work for each new BankAccount set up
            //dont need to place that info into this object


            //bankAccounts.Add(bankAccount);
            //bankAccounts.Add(bankAccount2);
            //bankAccounts.Add(bankAccount3);
            //bankAccounts.Add(bankAccount4);
        }

        private void CreataAccountBtn_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrEmpty(OwnerTxt.Text))
                return;

            if (InterestRateNum.Value > 0)

                BankAccounts.Add(new SavingsAccount(OwnerTxt.Text, InterestRateNum.Value));

            else
                BankAccounts.Add(new BankAccount(OwnerTxt.Text));



            RefreshGrid();
            OwnerTxt.Text = "";
            InterestRateNum.Value = 0;


        }

        private void RefreshGrid()
        {
            BankAccountGrid.DataSource = null;
            BankAccountGrid.DataSource = BankAccounts;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountGrid.SelectedRows.Count == 1 && AmountNum.Value > 0)
            {
                BankAccount selectedBankAccount = BankAccountGrid.SelectedRows[0].
                                                        DataBoundItem as BankAccount;

                string message = selectedBankAccount.Deposit(AmountNum.Value);
                RefreshGrid();
                AmountNum.Value = 0;
                MessageBox.Show(message);
            }

        }

        private void WithdrawBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountGrid.SelectedRows.Count == 1 && AmountNum.Value > 0)
            {
                BankAccount selectedBankAccount = BankAccountGrid.SelectedRows[0].
                                                         DataBoundItem as BankAccount;

                string message = selectedBankAccount.Withdraw(AmountNum.Value);
                RefreshGrid();
                AmountNum.Value = 0;
                MessageBox.Show(message);


            }

        }

    }
}
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankSystem
{
    public class BankAccount : IDisposable
    {
        private static byte _nextAccountNumber = 1;

        private string _accountNumber;
        private decimal _balance;
        private AccountType _accountType;

        private Queue<BankTransaction> _transactions = new Queue<BankTransaction>();

        private void GenerateAccountNumber()
        {
            this._accountNumber = $"ACC-{_nextAccountNumber}";
            _nextAccountNumber++;
        }

        internal BankAccount()
        {
            GenerateAccountNumber();
            this._balance = 0;
            this._accountType = AccountType.Current;
        }

        internal BankAccount(decimal balance)
        {
            GenerateAccountNumber();
            this._balance = balance;
        }

        internal BankAccount(AccountType accountType)
        {
            GenerateAccountNumber();
            this._accountType = accountType;
        }

        internal BankAccount(decimal balance, AccountType accountType)
        {
            GenerateAccountNumber();
            this._balance = balance;
            this._accountType = accountType;
        }

        public string GetAccountNumber() => _accountNumber;
        public decimal GetBalance() => _balance;
        public AccountType GetAccountType() => _accountType;

        public void PrintInfo()
        {
            string type = string.Empty;
            switch (_accountType)
            {
                case AccountType.Current:
                    type = "Текущий";
                    break;
                case AccountType.Savings:
                    type = "Сберегательный";
                    break;
            }
            Console.WriteLine($"\nНомер счёта: {_accountNumber}\nБаланс: {_balance}\nТип: {type}");
        }

        public void Deposit(decimal summ)
        {
            if (summ <= 0)
                return;
            _balance += summ;

            BankTransaction trans = new BankTransaction(summ);
            _transactions.Enqueue(trans);

            Console.WriteLine($"Счёт пополнен на {summ}. \nТекущий баланс: {_balance}");
        }

        public void Withdraw(decimal summ)
        {
            if (summ > _balance)
            {
                Console.WriteLine($"Недостаточно средств! на счету только {_balance}.");
            }
            else
            {
                _balance -= summ;

                BankTransaction trans = new BankTransaction(-summ);
                _transactions.Enqueue(trans);

                Console.WriteLine($"Снято {summ}. \nТекущий баланс: {_balance}");
            }
        }

        public void FromAccountToAccount(BankAccount fromAccount, decimal summa)
        {
            if (fromAccount._balance >= summa)
            {
                fromAccount._balance -= summa;
                _balance += summa;

                Console.WriteLine($"{summa} рублей переведено.");
            }
            else
            {
                Console.WriteLine("Недостаточно средств на счёте отправителя.");
            }
        }

        public void Dispose()
        {
            string fileName = $"transactions_{_accountNumber}.txt";
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (var transaction in _transactions)
                {
                    writer.WriteLine(transaction.ToString());
                }
            }
            GC.SuppressFinalize(this);
            Console.WriteLine($"Данные транзакций сохранены в файл {fileName}.");
        }

        public static bool operator ==(BankAccount account1, BankAccount account2)
        {
            if (account1 is null && account2 is null)
            {
                return true;
            }
            if (account1 is null || account2 is null)
            {
                return false;
            }
            return account1.Equals(account2);
        }

        public static bool operator !=(BankAccount account1, BankAccount account2)
        {
            if (account1 is null || account2 is null)
            {
                return true;
            }
            if (account1 is null && account2 is null)
            {
                return false;
            }
            return account1.Equals(account2);
        }

        public override bool Equals(object obj)
        {
            BankAccount account2 = obj as BankAccount;
            if (account2 != null)
            {
                return account2 == this;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_accountNumber, _accountType, _balance);
        }

        public override string ToString()
        {
            return $"Номер счета: {_accountNumber}\nТип счета: {_accountType}\nБаланс: {_balance}";
        }
    }
}
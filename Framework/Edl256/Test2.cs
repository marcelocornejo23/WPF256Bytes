using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    public static class PropertyChangedPropagator
    {
        public static PropertyChangedEventHandler Create(string sourcePropertyName, string dependantPropertyName, Action<string> raisePropertyChanged)
        {
            var infiniteRecursionDetected = false;
            return (sender, args) =>
            {
                try
                {
                    if (args.PropertyName != sourcePropertyName) return;
                    if (infiniteRecursionDetected)
                    {
                        throw new InvalidOperationException("Infinite recursion detected");
                    }
                    infiniteRecursionDetected = true;
                    raisePropertyChanged(dependantPropertyName);
                }
                finally
                {
                    infiniteRecursionDetected = false;
                }
            };
        }
    }

    public class Bank : INotifyPropertyChanged
    {
        public Bank(Account account1, Account account2)
        {
            Account1 = account1;
            Account2 = account2;
            Account1.PropertyChanged += PropertyChangedPropagator.Create(nameof(Account.Balance), nameof(Total), RaisePropertyChanged);
            Account2.PropertyChanged += PropertyChangedPropagator.Create(nameof(Account.Balance), nameof(Total), RaisePropertyChanged);
        }

        public Account Account1 { get; }
        public Account Account2 { get; }

        public int Total => Account1.Balance + Account2.Balance;


        public event PropertyChangedEventHandler PropertyChanged = delegate { };

        public void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Account : INotifyPropertyChanged
    {
        private int _balance;

        public int Balance
        {
            get { return _balance; }
            set
            {
                _balance = value;
                RaisePropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged = delegate { };

        public void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    //public void Total_PropertyChanged_Is_Raised_When_Account1_Balance_Is_Changed()
    //{
    //    var bank = new Bank(new Account(), new Account());

    //    bank.Account1.Balance += 10;

    //    Assert.PropertyChanged(bank, nameof(Bank.Total));
    //}
}

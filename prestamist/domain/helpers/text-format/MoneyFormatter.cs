using prestamist.data.models.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.domain.helpers.text_format
{
    public class MoneyFormatter : INotifyPropertyChanged
    {
        private decimal _amount;
        private Currency _currency;

        public decimal Amount
        {
            get => _amount;
            set
            {
                if (_amount == value) return;

                _amount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Formatted));
            }
        }
        public Currency Currency
        {
            get => _currency;
            set
            {
                if (_currency == value) return;
                _currency = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Formatted));
            }
        }
        public string Formatted
        {
            get
            {
                return Currency switch
                {
                    Currency.PYG => $"{Amount:N0}",
                    Currency.USD => $"{Amount:N2}",
                    Currency.BRL => $"{Amount:N2}",
                    _ => Amount.ToString("N2"),
                };
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null) => 
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}

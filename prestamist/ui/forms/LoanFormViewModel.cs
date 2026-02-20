using prestamist.data.models;
using prestamist.data.models.enums;
using prestamist.data.repository;
using prestamist.domain.helpers.date;
using prestamist.ui.commands;
using prestamist.ui.finders;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace prestamist.ui.forms
{
    public class LoanFormViewModel : INotifyPropertyChanged
    {

        // ============================================================================
        // Declaración de eventos y métodos para notificar cambios en las propiedades
        //  ============================================================================
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(name);
            return true;
        }

        // =======================
        // Llamado de repositorio 
        // =======================
        private readonly ILoanRepository _loanRepository = new LoanRepository();

        // =======================
        // Creación de Delegados 
        // =======================
        public RelayCommand SaveCommand { get; }

        // ======================
        // Campos de UI reactiva 
        // ======================
        public string CurrencyIcon =>
            Currency switch
            {
                Currency.PYG => "/assets/pyg.png",
                Currency.USD => "/assets/usd.png",
                Currency.BRL => "/assets/brl.png",
                _ => ""
            };

        // ==================================
        // Información del cliente
        // ==================================
        private int _clientId;
        public int ClientId
        {
            get => _clientId;
            set
            {
                if (Set(ref _clientId, value))
                    OnPropertyChanged(nameof(IsValid));
            }
        }

        public string ClientName { get; set; } = null!;
        public string ClientDocument { get; set; } = null!;
        public string ClientPhone { get; set; } = null!;
        public string ClientEmail { get; set; } = null!;
        public string ClientAddress { get; set; } = null!;

        // =======================================================
        // Lista de cuotas generadas para el préstamo (reactiva)
        // =======================================================
        public ObservableCollection<Installment> Installments { get; } = new ObservableCollection<Installment>();

        // ==================================
        // Enums para dropdowns (reactivos)
        // ==================================
        public Array Currencies => Enum.GetValues(typeof(Currency));
        public Array LoanTerms => Enum.GetValues(typeof(LoanTerm));

        // ==================================
        // Información del préstamo (base reactiva)
        // ==================================
        private decimal _principalAmount;
        private decimal _totalAmount;
        private decimal _interestRate;
        private Currency _currency;
        private LoanTerm _loanTerm;
        private int _installmentCount;
        private DateTime _startDate;

        // ===================================================
        // Constructor, inicialización de valores por defecto
        // ===================================================
        public LoanFormViewModel()
        {
            _interestRate = 20m;
            _currency = Currency.PYG;
            _loanTerm = LoanTerm.MONTHLY;
            _startDate = DateTime.Now;
            SaveCommand = new RelayCommand(
                SaveLoan,
                () => IsValid);
        }



        // ===================================================
        // Propiedades con lógica de notificación de cambios
        // ===================================================
        public decimal PrincipalAmount
        {
            get => _principalAmount;
            set { if (Set(ref _principalAmount, value)) Recalculate(); }
        }

        public decimal TotalAmount
        {
            get => _totalAmount;
            set => Set(ref _totalAmount, value);
        }
        public decimal InterestRate
        {
            get => _interestRate;
            set { if (Set(ref _interestRate, value)) Recalculate(); }
        }

        public Currency Currency
        {
            get => _currency;
            set
            {
                if (Set(ref _currency, value))
                {
                    Recalculate();
                    OnPropertyChanged(nameof(CurrencyIcon));
                }
            }
        }


        public LoanTerm LoanTerm
        {
            get => _loanTerm;
            set { if (Set(ref _loanTerm, value)) Recalculate(); }
        }

        public int InstallmentCount
        {
            get => _installmentCount;
            set { if (Set(ref _installmentCount, value)) Recalculate(); }
        }

        public DateTime StartDate
        {
            get => _startDate;
            set { if (Set(ref _startDate, value)) Recalculate(); }
        }

        public bool IsValid => ClientId > 0 && PrincipalAmount > 0 && InterestRate >= 0 && InstallmentCount > 0;




        private void Recalculate()
        {
            if (!IsValid)
            {
                TotalAmount = 0;
                Installments.Clear();
                OnPropertyChanged(nameof(IsValid));
                SaveCommand.RaiseCanExecuteChanged();
                return;
            }
            TotalAmount = PrincipalAmount * (1 + (InterestRate / 100));
            GenerateInstallments();
            OnPropertyChanged(nameof(IsValid));
            SaveCommand.RaiseCanExecuteChanged();
        }

        private void GenerateInstallments()
        {
            Installments.Clear();

            List<DateTime> installments = DateGenerator.GenerateInstallmentDates(_startDate, _loanTerm, _installmentCount);

            for (int i = 0; i < installments.Count; i++)
            {
                Installments.Add(new Installment
                {
                    Number = i + 1,
                    DueDate = installments[i],
                    Amount = Math.Round(TotalAmount / InstallmentCount, 2, MidpointRounding.ToEven)

                });
            }
        }

        public void ApplyClient(ClientSummary client)
        {
            ClientId = client.Id;
            ClientName = client.Name;
            ClientDocument = client.Document;
            ClientPhone = client.Phone;
            ClientEmail = client.Email ?? "Sin correo electrónico";
            ClientAddress = client.Address ?? "Sin dirección asignada.";

            OnPropertyChanged(nameof(IsValid));
        }

        private async void SaveLoan()
        {
            try
            {
                var installments = Installments.Select(i => new Installment
                {
                    Number = i.Number,
                    Amount = i.Amount,
                    Pending = i.Pending,
                    InterestAmount = i.InterestAmount,
                    DueDate = i.DueDate,
                    Status = i.Status
                }).ToList();

                var loan = new Loan()
                {
                    ClientId = this.ClientId,
                    PrincipalAmount = this.PrincipalAmount,
                    InterestRate = this.InterestRate,
                    TotalAmount = this.TotalAmount,
                    Currency = this.Currency,
                    Term = LoanTerm,
                    StartDate = this.StartDate,
                    Installments = installments,
                };

                await _loanRepository.SaveAsync(loan);

                MessageBox.Show("Prestamo Guardado con exito!!", "Éxito!", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el préstamo:\n" + ex.InnerException, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}

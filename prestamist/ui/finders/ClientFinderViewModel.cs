using prestamist.data.repository;
using prestamist.ui.commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace prestamist.ui.finders
{
    public class ClientFinderViewModel : INotifyPropertyChanged
    {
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

        private readonly ClientRepository _clientRepository = new();

        public ObservableCollection<ClientSummary> Clients { get; } = new();


        private ClientSummary? _selectedClient;
        public ClientSummary? SelectedClient
        {
            get => _selectedClient;
            set { if (Set(ref _selectedClient, value)) (ConfirmCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        private CancellationTokenSource? _searchCts;
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { if (Set(ref _searchText, value)) DebounceSearch(); }
        }

        private async void DebounceSearch()
        {
            _searchCts?.Cancel();
            _searchCts = new CancellationTokenSource();
            var token = _searchCts.Token;

            try
            {
                await Task.Delay(150, token);
                if (string.IsNullOrWhiteSpace(SearchText))
                {
                    Clients.Clear();
                    return;
                }
                await SearchClientAsync(SearchText, token);
            }
            catch (TaskCanceledException) { }
        }

        private Func<decimal, decimal, decimal> CalculeteTotal = (a, i) => (a * (1+ (i / 100)));

        private async Task SearchClientAsync(string text, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                Clients.Clear();
                return;
            }

            var results = await Task.Run(() =>
            {
                return _clientRepository.searchClientsByDocumentOrNameAsync(text);
            }, token);

            if (token.IsCancellationRequested) return;

            Clients.Clear();
            foreach (var client in results) Clients.Add(new ClientSummary
            {
                Id = client.Id,
                Name = client.Name,
                Document = client.Document,
                Phone = client.Phone,
                Email = client.Email,
                Address = client.Address
            });
        }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }

        public ClientFinderViewModel()
        {
            ConfirmCommand = new RelayCommand(
                () => OnClientSelected?.Invoke(SelectedClient),
                () => SelectedClient != null
            );
        }

        public Action<ClientSummary?>? OnClientSelected { get; set; }

    }
}

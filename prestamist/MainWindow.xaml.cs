using MaterialDesignThemes.Wpf;
using Microsoft.EntityFrameworkCore;
using prestamist.data;
using prestamist.data.models;
using prestamist.ui.dashboards;
using prestamist.ui.dashboards.loan;
using prestamist.ui.finders;
using prestamist.ui.forms;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace prestamist
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
            using var context = new AppDbContext();

            var clients = context.Clients.AsNoTracking().ToList();
            var loans = context.Loans.AsNoTracking().Include(l => l.Installments).ToList();

            foreach ( var client in clients ) Debug.WriteLine("CI: " + client.Document + "   Name: " +  client.Name);
            foreach (var loan in loans)
            {
                Debug.WriteLine("#" + loan.Ticket);
                foreach(var inst in loan.Installments)
                {
                    Debug.WriteLine("   |> Cuota #" + inst.Number + "   Monto: " + inst.Amount + "   Estado: " + inst.Status.ToString());
                }
            }
           
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {

            ActiveOverlay();
            var finder = new ClientFinder();

            if (finder.ShowDialog() != true)
            {
                DeactiveOverlay();
                return; // no seleccionó cliente
            }
            var loanVm = new LoanFormViewModel();
            loanVm.ApplyClient(finder.Result!);

            var loanForm = new LoanForm
            {
                DataContext = loanVm
            };

            loanForm.ShowDialog();
            DeactiveOverlay();
        }

        private void ActiveOverlay() => Overlay.Visibility = Visibility.Visible;
        private void DeactiveOverlay() => Overlay.Visibility = Visibility.Collapsed;

        public void InvokeLoanForm()
        {
            
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ActiveOverlay();
            new LoanDashboard().ShowDialog();
            DeactiveOverlay();
        }
    }
}
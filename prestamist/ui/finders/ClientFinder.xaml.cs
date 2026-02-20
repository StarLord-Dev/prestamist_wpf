using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace prestamist.ui.finders
{
    /// <summary>
    /// Lógica de interacción para ClientFinder.xaml
    /// </summary>
    public partial class ClientFinder : Window
    {
        public ClientSummary? Result { get; private set; }
        public ClientFinder()
        {
            InitializeComponent();

            var vm = new ClientFinderViewModel();

            

            vm.OnClientSelected = client =>
            {
                Result = client;
                DialogResult = client != null;
                Close();
            };

            DataContext = vm;
        }
        private void ListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is ClientFinderViewModel vm)
            {
                if (vm.ConfirmCommand.CanExecute(null))
                    vm.ConfirmCommand.Execute(null);
            }
        }
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) this.Close();
        }
    }
}

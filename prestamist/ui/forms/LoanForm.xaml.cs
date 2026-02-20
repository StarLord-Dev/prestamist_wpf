using prestamist.data.models;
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

namespace prestamist.ui.forms
{
    /// <summary>
    /// Lógica de interacción para LoanForm.xaml
    /// </summary>
    public partial class LoanForm : Window
    {
        public LoanForm()
        {
            InitializeComponent();
            DataContext = new LoanFormViewModel();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Lógica de interacción para ClientForm.xaml
    /// </summary>
    public partial class ClientForm : Window
    {

        private static readonly Regex _onlyNumbers = new Regex("^[0-9]+$");

        public ClientForm()
        {
            InitializeComponent();

            DataObject.AddPastingHandler(DocumentTextBox, OnPaste);
            DataObject.AddPastingHandler(PhoneTextBox, OnPaste);

        }

        private void Close_Click(object sender, RoutedEventArgs e) => this.Close();

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ClientFormViewModel vm)
            {
                vm.Save();
                this.Close();
            }
        }

        private void OnPaste(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(DataFormats.Text))
            {
                var text = e.DataObject.GetData(DataFormats.Text) as string;

                if (string.IsNullOrEmpty(text) || !text.All(char.IsDigit))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }


        private void OnlyNumbers_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_onlyNumbers.IsMatch(e.Text);
        }

        private void ValidateInput()
        {

        }
    }
}

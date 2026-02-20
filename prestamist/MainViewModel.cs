using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist
{
    public class MainViewModel
    {

        public SnackbarMessageQueue SnackbarQueue { get; set; } =  new SnackbarMessageQueue();

        public void ShowSuccess(string message)
        {
            SnackbarQueue.Enqueue(message);
        }

        public void ShowError(string message)
        {
            SnackbarQueue.Enqueue(message);
        }

    }
}

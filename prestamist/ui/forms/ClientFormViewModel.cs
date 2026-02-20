using prestamist.data.repository;
using prestamist.ui.forms.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.ui.forms
{
    class ClientFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public String TitleText { get; set; }
        public String ButtonText { get; set; }

        public string Name { get; set; }
        public string Document { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }

        public bool SavedSuccesfully { get; set; }

        public ClientFormViewModel(FormType type)
        {
            TitleText = type == FormType.INSERTION ? "Agregar cliente" : "Editar cliente";
            ButtonText = type == FormType.INSERTION ? "Agregar" : "Guardar cambios";
        }

        public void Save()
        {
            ClientRepository repository = new ClientRepository();
            SavedSuccesfully = repository.Add(Name, Document, Phone, Email, Address);

        }
    }
}

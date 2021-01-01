using MVVMTutorial.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using Xamarin.Forms;

namespace MVVMTutorial.ViewModels
{
    public class ContactInformationViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Contact> Contacts { get; set; }
        public Command ChangeAppearanceCommand { get; set; }
        public Color BTNColor { get; set; } = Color.FromHex("#D3487E");
        public Color BGColor { get; set; } = Color.FromHex("#90E4F9");
        public ContactInformationViewModel()
        {
            ChangeAppearanceCommand = new Command(ChangeAppearance);

            Contacts = new ObservableCollection<Contact>
            {
                new Contact
                {
                    Name        = "Leomaris" ,
                    LastName    = "Reyes Rosario",
                    PhoneNumber = "8092223333",
                    Gender      = "Female"
                },
                new Contact
                {
                    Name        = "Jose" ,
                    LastName    = "Perez Lopez",
                    PhoneNumber = "8092215555",
                    Gender      = "Male"
                },
                new Contact
                {
                    Name        = "Maria" ,
                    LastName    = "Rodriguez Mendez",
                    PhoneNumber = "8293334445",
                    Gender      = "Female"
                }
            };

        }

        public void ChangeAppearance()
        {
            BTNColor = BTNColor == Color.FromHex("#D3487E") ? Color.FromHex("#AEA9FC") : Color.FromHex("#D3487E");
            BGColor = BGColor == Color.FromHex("#90E4F9") ? Color.FromHex("#FCCBFD") : Color.FromHex("#90E4F9");
        }

        public event PropertyChangedEventHandler PropertyChanged;

    }
}

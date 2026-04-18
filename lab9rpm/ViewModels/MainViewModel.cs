using lab9rpm.Models;
using lab9rpm.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Xml.Linq;

namespace lab9rpm.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;
        private Contact? _selectedContact;

        public ObservableCollection<Contact> Contacts { get; }

        public string Name
        {
            get => _name;
            set
            {
                if (Set(ref _name, value))
                {
                    
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string Phone
        {
            get => _phone;
            set
            {
                if (Set(ref _phone, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public Contact? SelectedContact
        {
            get => _selectedContact;
            set
            {
                if (Set(ref _selectedContact, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public ICommand AddCommand { get; }

        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);

            DeleteCommand = new RelayCommand<Contact>(
                DeleteContact,
                CanDeleteContact);

            Contacts.Add(new Contact("Иван Кузнецов", "+79991234567"));
            Contacts.Add(new Contact("Артем Пиунов", "9123456789"));
        }

        private void AddContact()
        {
            try
            {
                Contact newContact = new Contact(Name, Phone);
                Contacts.Add(newContact);

                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (ArgumentException ex)
            {
                System.Windows.MessageBox.Show(
                    ex.Message,
                    "Ошибка ввода",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
            }
        }

        private bool CanAddContact()
        {
            return Contact.IsValidName(Name) && Contact.IsValidPhone(Phone);
        }

        private void DeleteContact(Contact? contact)
        {
            if (contact != null && Contacts.Contains(contact))
            {
                Contacts.Remove(contact);

                if (SelectedContact == contact)
                    SelectedContact = null;
            }
        }

        private bool CanDeleteContact(Contact? contact)
        {
            return contact != null;
        }
    }
}
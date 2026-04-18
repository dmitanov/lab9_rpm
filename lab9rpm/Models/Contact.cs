using System;
using System.Text.RegularExpressions;
using lab9rpm.ViewModels;

namespace lab9rpm.Models
{
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public Contact(string name, string phone)
        {
            _name = name?.Trim() ?? string.Empty;
            _phone = phone?.Trim() ?? string.Empty;

            if (!Validate())
            {
                throw new ArgumentException("Некорректные данные контакта.");
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                string newValue = value?.Trim() ?? string.Empty;

                if (Set(ref _name, newValue))
                {
                    if (!Validate())
                    {
                        throw new ArgumentException("Имя не должно быть пустым.");
                    }
                }
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                string newValue = value?.Trim() ?? string.Empty;

                if (Set(ref _phone, newValue))
                {
                    if (!Validate())
                    {
                        throw new ArgumentException("Некорректный формат номера телефона.");
                    }
                }
            }
        }

        public bool Validate()
        {
            return IsValidName(Name) && IsValidPhone(Phone);
        }

        public static bool IsValidName(string? name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }

        public static bool IsValidPhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            string pattern = @"^(\+7\d{10}|\d{10})$";
            return Regex.IsMatch(phone.Trim(), pattern);
        }
    }
}

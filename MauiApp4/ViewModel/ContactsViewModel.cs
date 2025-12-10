using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp4.DTO;
using MauiApp4.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace MauiApp4.ViewModel
{
    public partial class ContactsViewModel : ObservableObject
    {
        private readonly IApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<ContactDto> contacts = new();

        [ObservableProperty]
        private bool isModalVisible;

        [ObservableProperty]
        private ContactDto? editingContact;

        public Dictionary<string, string> Errors { get; } = new();

        public ContactsViewModel(IApiService apiService)
        {
            _apiService = apiService;
            LoadContactsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadContacts()
        {
            try
            {
                contacts.Clear();
                var list = await _apiService.GetContactsAsync();
                foreach (var c in list.OrderBy(x => x.LastName))
                    contacts.Add(c);
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private void OpenEditModal(ContactDto contact)
        {
            editingContact = new ContactDto
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Phone = contact.Phone,
                Email = contact.Email,
                Address = contact.Address
            };
            Errors.Clear();
            isModalVisible = true;
        }

        [RelayCommand]
        private async Task SaveContact()
        {
            Errors.Clear();

            if (string.IsNullOrWhiteSpace(editingContact?.FirstName))
                Errors["FirstName"] = "Введите имя";
            if (string.IsNullOrWhiteSpace(editingContact?.LastName))
                Errors["LastName"] = "Введите фамилию";
            if (string.IsNullOrWhiteSpace(editingContact?.Phone))
                Errors["Phone"] = "Введите телефон";
            if (!string.IsNullOrWhiteSpace(editingContact?.Email) && !editingContact.Email.Contains("@"))
                Errors["Email"] = "Неверный email";

            if (Errors.Any()) return;

            try
            {
                var dto = new UpdateContactDto
                {
                    FirstName = editingContact!.FirstName,
                    LastName = editingContact.LastName,
                    Phone = editingContact.Phone,
                    Email = editingContact.Email,
                    Address = editingContact.Address
                };

                await _apiService.UpdateContactAsync(editingContact.Id, dto);

                var existing = contacts.FirstOrDefault(x => x.Id == editingContact.Id);
                if (existing != null)
                {
                    existing.FirstName = editingContact.FirstName;
                    existing.LastName = editingContact.LastName;
                    existing.Phone = editingContact.Phone;
                    existing.Email = editingContact.Email;
                    existing.Address = editingContact.Address;
                }

                isModalVisible = false;
                editingContact = null;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private void CloseModal()
        {
            isModalVisible = false;
            editingContact = null;
            Errors.Clear();
        }

        [RelayCommand]
        private async Task DeleteContact(ContactDto contact)
        {
            var confirm = await Application.Current.MainPage.DisplayAlert("Удалить?", contact.FullName, "Да", "Нет");
            if (confirm)
            {
                await _apiService.DeleteContactAsync(contact.Id);
                contacts.Remove(contact);
            }
        }
    }
}
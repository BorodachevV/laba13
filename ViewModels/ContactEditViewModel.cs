using laba9.Core;
using laba9.Data;
using laba9.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Input;

namespace laba9.ViewModels;

public class ContactEditViewModel : ObservableObject, INavigationAware
{
    private readonly INavigationService _navigation;
    private readonly ApplicationContext _context;
    private readonly IDialogService _dialogService;
    private Contact _contact = null!;

    public string EditName
    {
        get => _contact.Name;
        set
        {
            _contact.Name = value;
            OnPropertyChanged();
        }
    }

    public string EditPhone
    {
        get => _contact.Phone;
        set
        {
            _contact.Phone = value;
            OnPropertyChanged();
        }
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public ContactEditViewModel(
        INavigationService navigation,
        ApplicationContext context,
        IDialogService dialogService)
    {
        _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

        SaveCommand = new RelayCommand(SaveChanges);
        CancelCommand = new RelayCommand(() => _navigation.NavigateTo<ContactsListViewModel>());
    }

    public void OnNavigatedTo(object? parameter)
    {
        if (parameter is not Contact selected)
            return;

        // Новый DbContext: загружаем запись для отслеживания Change Tracker.
        var tracked = _context.Contacts.Find(selected.Id);
        if (tracked == null)
        {
            _dialogService.ShowError("Контакт не найден в базе данных.", "Редактирование");
            _navigation.NavigateTo<ContactsListViewModel>();
            return;
        }

        _contact = tracked;
        OnPropertyChanged(nameof(EditName));
        OnPropertyChanged(nameof(EditPhone));
    }

    private void SaveChanges()
    {
        if (!ContactValidator.IsValid(_contact.Name, _contact.Phone, out var validationError))
        {
            _dialogService.ShowError(validationError, "Ошибка валидации");
            return;
        }

        try
        {
            // Update: объект отслеживается контекстом, SaveChanges генерирует UPDATE.
            _context.SaveChanges();
            _dialogService.ShowInfo("Изменения сохранены.", "Успех");
            _navigation.NavigateTo<ContactsListViewModel>();
        }
        catch (DbUpdateException ex)
        {
            _dialogService.ShowError(ex.InnerException?.Message ?? ex.Message, "Ошибка сохранения");
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(ex.Message, "Ошибка сохранения");
        }
    }
}

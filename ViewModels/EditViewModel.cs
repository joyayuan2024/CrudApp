namespace CrudApp.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CrudApp.Models;
using CrudApp.Services;


public partial class EditViewModel<T> : ObservableObject, IQueryAttributable where T : IEntity, new()
{
    private readonly IApiService<T> _apiService;

    [ObservableProperty]
    private T item = new();

    [ObservableProperty]
    private bool isNew;

    [ObservableProperty]
    private string title = string.Empty;

    public EditViewModel(IApiService<T> apiService)
    {
        _apiService = apiService;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            if (IsNew)
            {
                await _apiService.CreateAsync(Item);
                await Shell.Current.DisplayAlert("Success", "Item created successfully", "OK");
            }
            else
            {
                await _apiService.UpdateAsync(Item);
                await Shell.Current.DisplayAlert("Success", "Item updated successfully", "OK");
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("Item"))
            Item = (T)query["Item"];

        if (query.ContainsKey("IsNew"))
            IsNew = (bool)query["IsNew"];

        Title = IsNew ? "Add New Item" : "Edit Item";
    }
}
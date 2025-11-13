using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CrudApp.Models;
using CrudApp.Services;
using System.Collections.ObjectModel;

namespace CrudApp.ViewModels;
public partial class CrudViewModel<T> : ObservableObject where T : IEntity, new()
{
    private readonly IApiService<T> _apiService;

    [ObservableProperty]
    private ObservableCollection<T> items = new();

    [ObservableProperty]
    private T? selectedItem;

    [ObservableProperty]
    private bool isRefreshing;

    [ObservableProperty]
    private bool isBusy;

    public CrudViewModel(IApiService<T> apiService)
    {
        _apiService = apiService;
    }

    [RelayCommand]
    private async Task LoadItemsAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var items = await _apiService.GetAllAsync();
            Items.Clear();
            foreach (var item in items)
            {
                Items.Add(item);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task AddItemAsync()
    {
        await Shell.Current.GoToAsync("edit", new Dictionary<string, object>
        {
            ["Item"] = new T(),
            ["IsNew"] = true
        });
    }

    [RelayCommand]
    private async Task EditItemAsync(T item)
    {
        if (item == null) return;

        await Shell.Current.GoToAsync("edit", new Dictionary<string, object>
        {
            ["Item"] = item,
            ["IsNew"] = false
        });
    }

    [RelayCommand]
    private async Task DeleteItemAsync(T item)
    {
        if (item == null) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Confirm Delete",
            $"Are you sure you want to delete this item?",
            "Yes", "No");

        if (!confirm) return;

        try
        {
            IsBusy = true;
            bool success = await _apiService.DeleteAsync(item.Id);

            if (success)
            {
                Items.Remove(item);
                await Shell.Current.DisplayAlert("Success", "Item deleted successfully", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
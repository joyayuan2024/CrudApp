namespace CrudApp.Views;

using CrudApp.ViewModels;
using CrudApp.Models;

public partial class MainPage : ContentPage
{
    public MainPage(CrudViewModel<Product> viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is CrudViewModel<Product> vm)
        {
            await vm.LoadItemsCommand.ExecuteAsync(null);
        }
    }
}
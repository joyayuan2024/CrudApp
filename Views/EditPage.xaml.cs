namespace CrudApp.Views;

using CrudApp.ViewModels;
using CrudApp.Models;

public partial class EditPage : ContentPage
{
    public EditPage(EditViewModel<Product> viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
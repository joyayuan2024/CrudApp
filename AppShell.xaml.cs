namespace CrudApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes
        Routing.RegisterRoute("edit", typeof(Views.EditPage));
    }
}
namespace HS;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        Routing.RegisterRoute("ProfileEdit", typeof(Pages.ProfileEditPage));
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}

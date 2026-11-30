namespace ProyectoROOTYMovil;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;   // Rooty usa fondo claro
    }

    protected override Window CreateWindow(IActivationState? activationState) => new Window(new AppShell());
}
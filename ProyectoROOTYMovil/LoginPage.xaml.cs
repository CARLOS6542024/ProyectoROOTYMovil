using ProyectoROOTYMovil.Services;

namespace ProyectoROOTYMovil;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private void MostrarError(string texto)
    {
        ErrorLabel.Text = texto;
        ErrorLabel.IsVisible = true;
    }

    private async void OnIngresar(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        string correo = (CorreoEntry.Text ?? "").Trim();
        string password = PasswordEntry.Text ?? "";
        if (correo == "" || password == "")
        {
            MostrarError("Ingresa tu correo y contraseña.");
            return;
        }

        IngresarBtn.IsEnabled = false;
        var r = await Datos.Login(correo, password);
        IngresarBtn.IsEnabled = true;

        if (r == null) { MostrarError("No se pudo conectar con el servidor. Revisa tu conexión."); return; }
        if (!r.Ok) { MostrarError(r.Mensaje); return; }

        PasswordEntry.Text = "";
        await Shell.Current.GoToAsync("//App/Menu");
    }

    private async void OnIrRegistro(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//Registro");
}
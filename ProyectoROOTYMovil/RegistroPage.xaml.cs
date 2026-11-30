using ProyectoROOTYMovil.Services;

namespace ProyectoROOTYMovil;

public partial class RegistroPage : ContentPage
{
    private static readonly Color Verde = Color.FromArgb("#2e7d32");
    private static readonly Color Gris = Color.FromArgb("#78909c");
    private static readonly Color Rojo = Color.FromArgb("#c62828");

    public RegistroPage()
    {
        InitializeComponent();
        OnPasswordCambio(null, null!);
    }

    private static void Marcar(Label l, string texto, bool cumplido)
    {
        l.Text = (cumplido ? "✓ " : "○ ") + texto;
        l.TextColor = cumplido ? Verde : Gris;
        l.FontAttributes = cumplido ? FontAttributes.Bold : FontAttributes.None;
    }

    private static bool CumpleRequisitos(string v) =>
        v.Length >= 8 && v.Any(char.IsUpper) && v.Any(char.IsLower) && v.Any(char.IsDigit);

    // Revisa requisitos y coincidencia mientras se escribe
    private void OnPasswordCambio(object? sender, TextChangedEventArgs e)
    {
        string v = PasswordEntry.Text ?? "";
        Marcar(ReqLargo, "Mínimo 8 caracteres", v.Length >= 8);
        Marcar(ReqMayuscula, "Una letra mayúscula", v.Any(char.IsUpper));
        Marcar(ReqMinuscula, "Una letra minúscula", v.Any(char.IsLower));
        Marcar(ReqNumero, "Un número", v.Any(char.IsDigit));

        string c = ConfirmarEntry.Text ?? "";
        if (c.Length == 0) { AvisoCoincidencia.Text = ""; return; }
        bool igual = c == v;
        AvisoCoincidencia.Text = igual ? "✓ Las contraseñas coinciden" : "Las contraseñas no coinciden";
        AvisoCoincidencia.TextColor = igual ? Verde : Rojo;
    }

    private void MostrarError(string texto)
    {
        ErrorLabel.Text = texto;
        ErrorLabel.IsVisible = true;
    }

    private async void OnRegistrar(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        string password = PasswordEntry.Text ?? "";

        if (!CumpleRequisitos(password))
        {
            MostrarError("La contraseña debe tener mínimo 8 caracteres, una mayúscula, una minúscula y un número.");
            return;
        }
        if (password != (ConfirmarEntry.Text ?? ""))
        {
            MostrarError("Las contraseñas no coinciden.");
            return;
        }

        RegistrarBtn.IsEnabled = false;
        var r = await Datos.Registro(NombreEntry.Text ?? "", CorreoEntry.Text ?? "", password, ConfirmarEntry.Text ?? "");
        RegistrarBtn.IsEnabled = true;

        if (r == null) { MostrarError("No se pudo conectar con el servidor. Revisa tu conexión."); return; }
        if (!r.Ok) { MostrarError(r.Mensaje); return; }

        await DisplayAlertAsync("¡Listo!", r.Mensaje, "OK");
        await Shell.Current.GoToAsync("//Login");
    }

    private async void OnIrLogin(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//Login");
}
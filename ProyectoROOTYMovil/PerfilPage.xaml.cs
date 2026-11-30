using ProyectoROOTYMovil.Services;

namespace ProyectoROOTYMovil;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Cargar();
    }

    private async void OnRefrescar(object? sender, EventArgs e)
    {
        await Cargar();
        Refresco.IsRefreshing = false;
    }

    private async Task Cargar()
    {
        var p = await Datos.Perfil();
        if (p == null || !p.Ok)
        {
            if (Datos.UsuarioId != null)
                await DisplayAlertAsync("Sin conexión", "No se pudieron cargar tus datos.", "OK");
            return;
        }

        InicialLabel.Text = p.Inicial;
        SaludoLabel.Text = $"¡Hola, {p.Nombre}!";
        NivelLabel.Text = p.Nivel;
        PuntosLabel.Text = $"{p.PuntosDisponibles} pts";
        KgLabel.Text = $"{p.TotalKg:0.0} kg";
        Co2Label.Text = $"{p.TotalCo2:0.00} kg";
        NivelesLabel.Text = $"{p.InsigniasObtenidas} / {p.InsigniasTotal}";

        BindableLayout.SetItemsSource(AportesLayout, p.Aportes);
        BindableLayout.SetItemsSource(CanjesLayout, p.Canjes);
        AportesVacio.IsVisible = p.Aportes.Count == 0;
        CanjesVacio.IsVisible = p.Canjes.Count == 0;
    }

    private async void OnSalir(object? sender, EventArgs e)
    {
        await Datos.CerrarSesion();
        await Shell.Current.GoToAsync("//Login");
    }
}
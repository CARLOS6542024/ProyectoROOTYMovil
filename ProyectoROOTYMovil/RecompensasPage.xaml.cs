using QRCoder;
using ProyectoROOTYMovil.Models;
using ProyectoROOTYMovil.Services;

namespace ProyectoROOTYMovil;

public partial class RecompensasPage : ContentPage
{
    private int saldo;
    private string urlDestino = "";

    public RecompensasPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Cargar();
    }

    private async Task Cargar()
    {
        var r = await Datos.Recompensas();
        if (r == null || !r.Ok)
        {
            if (Datos.UsuarioId != null)
                await DisplayAlertAsync("Sin conexión", "No se pudieron cargar las recompensas.", "OK");
            return;
        }

        saldo = r.PuntosDisponibles;
        SaldoLabel.Text = $"{saldo} pts";
        foreach (var item in r.Items) item.Saldo = saldo;   // para habilitar o bloquear cada botón
        ListaRecompensas.ItemsSource = r.Items;
    }

    // ------------------ CONFIRMAR Y CANJEAR ------------------
    private async void OnCanjear(object? sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Recompensa rec) return;

        bool acepta = await DisplayAlertAsync("¿Canjear esta recompensa?",
            $"{rec.Titulo}\n\nTu saldo actual: {saldo} pts\nCosto del canje: -{rec.CostoPuntos} pts\nTe quedarán: {saldo - rec.CostoPuntos} pts",
            "Sí, canjear", "Cancelar");
        if (!acepta) return;

        var res = await Datos.Canjear(rec.RecompensaId);

        if (res == null || !res.Ok)
        {
            if (Datos.UsuarioId == null) return;   // la sesión venció y ya se mandó al login
            await DisplayAlertAsync("No se pudo canjear",
                res?.Mensaje ?? "No se pudo procesar el canje. Intenta de nuevo.", "Entendido");
            await Cargar();
            return;
        }

        saldo = res.PuntosRestantes;
        SaldoLabel.Text = $"{saldo} pts";
        urlDestino = res.Url;
        TituloQr.Text = res.Titulo;
        CodigoQr.Text = res.Codigo;
        QrImage.Source = GenerarQr(res.Url);
        OverlayQr.IsVisible = true;
    }

    // QR que lleva a la página de la marca (equivalente a qrcode.js en la versión web)
    private static ImageSource GenerarQr(string texto)
    {
        using var generador = new QRCodeGenerator();
        using var datos = generador.CreateQrCode(texto, QRCodeGenerator.ECCLevel.Q);
        byte[] png = new PngByteQRCode(datos).GetGraphic(10);
        return ImageSource.FromStream(() => new MemoryStream(png));
    }

    private async void OnAbrirSitio(object? sender, EventArgs e)
    {
        if (Uri.TryCreate(urlDestino, UriKind.Absolute, out var uri))
            await Launcher.OpenAsync(uri);
    }

    private async void OnListo(object? sender, EventArgs e)
    {
        OverlayQr.IsVisible = false;
        await Cargar();   // actualiza saldo, stock y botones
    }
}
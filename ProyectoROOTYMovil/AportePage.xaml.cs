using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using ProyectoROOTYMovil.Models;
using ProyectoROOTYMovil.Services;

namespace ProyectoROOTYMovil;

public partial class AportePage : ContentPage
{
    private const decimal PesoMinimoKg = 0.1m;
    private const decimal PesoMaximoKg = 500m;
    private static readonly Regex PatronFolio = new(@"^[A-Z0-9\-]{6,20}$");
    private static readonly Color Verde = Color.FromArgb("#2e7d32");
    private static readonly Color Gris = Color.FromArgb("#78909c");
    private static readonly Color Rojo = Color.FromArgb("#c62828");
    private const string TextoFolioAyuda = "Es el folio que te entregan en el centro de acopio al pesar tus botellas.";

    private Catalogos? catalogos;
    private PuntoAcopio? puntoSel;

    public AportePage()
    {
        InitializeComponent();
        FechaPicker.MaximumDate = DateTime.Today;
        FechaPicker.Date = DateTime.Today;
        FolioEstado.Text = TextoFolioAyuda;
        FolioEstado.TextColor = Gris;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Paso3.IsVisible) Reiniciar();          // si regresa después de un comprobante, empieza de nuevo
        if (catalogos == null) await CargarCatalogos();
    }

    // ------------------ CARGA DE CENTROS Y MATERIALES ------------------
    private async Task CargarCatalogos()
    {
        var c = await Datos.Catalogos();
        if (c == null || !c.Ok)
        {
            if (Datos.UsuarioId != null)
                await DisplayAlertAsync("Sin conexión", "No se pudieron cargar los centros de acopio.", "OK");
            return;
        }

        for (int i = 0; i < c.Puntos.Count; i++) c.Puntos[i].Numero = i + 1;
        catalogos = c;
        ListaPuntos.ItemsSource = c.Puntos;
        MaterialPicker.ItemsSource = c.Materiales;
        if (c.Materiales.Count == 1) MaterialPicker.SelectedIndex = 0;   // hoy solo se aceptan botellas PET

        CargarMapa(c.Puntos);
    }

    // ------------------ MAPA (Leaflet dentro de un WebView) ------------------
    private void CargarMapa(List<PuntoAcopio> puntos)
    {
        string json = JsonSerializer.Serialize(puntos, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        const string plantilla = """
<!DOCTYPE html><html><head>
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css"/>
<style>
 html,body,#m{height:100%;margin:0}
 .pin{background:#2e7d32;color:#fff;width:34px;height:34px;border-radius:50%;display:flex;align-items:center;
      justify-content:center;font-size:17px;border:2px solid #fff;box-shadow:0 3px 10px rgba(0,0,0,.3)}
 .pin.sel{background:#f9a825}
</style></head><body><div id="m"></div>
<script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
<script>
 var pts = __PUNTOS__;
 var map = L.map('m').setView([25.695, -100.31], 10);
L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/{z}/{y}/{x}', {maxZoom:19, attribution:'Tiles &copy; Esri | Rooty'}).addTo(map);
 pts.forEach(function(p, i){ 
   var ic = L.divIcon({className:'', html:'<div class="pin" id="pin'+i+'">🌱</div>', iconSize:[36,36], iconAnchor:[18,36]});
   var m = L.marker([p.latitud, p.longitud], {icon: ic}).addTo(map);
   m.on('click', function(){ window.location.href = 'rooty://punto/' + i; });
 });
 function seleccionar(i){
   map.flyTo([pts[i].latitud, pts[i].longitud], 15, {duration: 1});
   document.querySelectorAll('.pin').forEach(function(e){ e.classList.remove('sel'); });
   var el = document.getElementById('pin'+i); if (el) el.classList.add('sel');
 }
</script></body></html>
""";

        MapaWebView.Source = new HtmlWebViewSource
        {
            Html = plantilla.Replace("__PUNTOS__", json),
            BaseUrl = "https://rooty.local/"   // OpenStreetMap pide un Referer; si los mosaicos salen en blanco, revisa esto
        };
    }

    // El marcador del mapa avisa con una URL rooty://punto/N: la interceptamos y seleccionamos ese centro
    private void OnMapaNavigating(object? sender, WebNavigatingEventArgs e)
    {
        const string prefijo = "rooty://punto/";
        if (!e.Url.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase)) return;

        e.Cancel = true;
        if (int.TryParse(e.Url[prefijo.Length..].TrimEnd('/'), out int i) && catalogos != null && i >= 0 && i < catalogos.Puntos.Count)
            ListaPuntos.SelectedItem = catalogos.Puntos[i];
    }

    // ------------------ PASO 1: SELECCIONAR CENTRO ------------------
    private async void OnPuntoSeleccionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not PuntoAcopio p) return;

        puntoSel = p;
        SeleccionTitulo.Text = $"Seleccionado: {p.NombrePunto}";
        SeleccionDetalle.Text = p.UbicacionDetalle;
        ContinuarBtn.IsEnabled = true;

        try { await MapaWebView.EvaluateJavaScriptAsync($"seleccionar({p.Numero - 1})"); }
        catch { /* el mapa aún no termina de cargar */ }
    }

    private void OnContinuar(object? sender, EventArgs e)
    {
        if (puntoSel == null) return;
        TituloPaso2.Text = puntoSel.NombrePunto;
        DireccionPaso2.Text = puntoSel.UbicacionDetalle;
        MostrarPaso(2);
    }

    private void OnCambiarCentro(object? sender, EventArgs e) => MostrarPaso(1);

    private void MostrarPaso(int paso)
    {
        Paso1.IsVisible = paso == 1;
        Paso2.IsVisible = paso == 2;
        Paso3.IsVisible = paso == 3;
        PasoLabel.Text = paso switch
        {
            1 => "Paso 1 de 3 · Elige el centro de acopio",
            2 => "Paso 2 de 3 · Detalla tu entrega",
            _ => "Paso 3 de 3 · Comprobante"
        };
    }

    // ------------------ PASO 2: FORMULARIO ------------------
    private bool TryPeso(out decimal peso)
    {
        string t = (PesoEntry.Text ?? "").Trim().Replace(',', '.');
        return decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out peso);
    }

    // Vista previa en vivo (misma fórmula que el servidor)
    private void OnCalcular(object? sender, EventArgs e)
    {
        if (!TryPeso(out decimal peso) || peso <= 0 || MaterialPicker.SelectedItem is not Material m)
        {
            PreviewPuntos.Text = "0 pts";
            PreviewCo2.Text = "0.00 kg";
            return;
        }
        peso = Math.Round(peso, 2);
        PreviewPuntos.Text = $"{(int)Math.Round(peso * m.PuntosPorKg)} pts";
        PreviewCo2.Text = $"{peso * m.Co2PorKg:0.00} kg";
    }

    // Validación en vivo del folio
    private void OnFolioCambio(object? sender, TextChangedEventArgs e)
    {
        string original = FolioEntry.Text ?? "";
        string valor = original.Trim().ToUpperInvariant();

        if (original != original.ToUpperInvariant())
        {
            FolioEntry.Text = original.ToUpperInvariant();   // dispara de nuevo este evento ya en mayúsculas
            return;
        }

        if (valor.Length == 0)
        {
            FolioEstado.Text = TextoFolioAyuda;
            FolioEstado.TextColor = Gris;
        }
        else if (PatronFolio.IsMatch(valor))
        {
            FolioEstado.Text = "✓ Folio válido";
            FolioEstado.TextColor = Verde;
            FolioEstado.FontAttributes = FontAttributes.Bold;
        }
        else
        {
            FolioEstado.Text = "Formato no válido: usa de 6 a 20 caracteres entre letras, números y guiones.";
            FolioEstado.TextColor = Rojo;
            FolioEstado.FontAttributes = FontAttributes.None;
        }
    }

    private void MostrarError(string texto)
    {
        ErrorLabel.Text = "⚠️ " + texto;
        ErrorLabel.IsVisible = true;
    }

    private async void OnConfirmar(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        if (puntoSel == null) { MostrarError("Selecciona un centro de acopio."); return; }
        if (MaterialPicker.SelectedItem is not Material mat) { MostrarError("Selecciona un material válido."); return; }
        if (!TryPeso(out decimal peso) || Math.Round(peso, 2) < PesoMinimoKg || Math.Round(peso, 2) > PesoMaximoKg)
        {
            MostrarError($"El peso debe estar entre {PesoMinimoKg:0.0} kg y {PesoMaximoKg:0} kg.");
            return;
        }
        string folio = (FolioEntry.Text ?? "").Trim().ToUpperInvariant();
        if (folio.Length == 0) { MostrarError("Escribe el folio del comprobante que te dio el centro de acopio."); return; }
        if (!PatronFolio.IsMatch(folio)) { MostrarError("El folio no es válido. Usa de 6 a 20 caracteres entre letras, números y guiones."); return; }

        ConfirmarBtn.IsEnabled = false;
        var r = await Datos.RegistrarAporte(new AporteRequest
        {
            PuntoId = puntoSel.PuntoId,
            MaterialId = mat.MaterialId,
            PesoKg = Math.Round(peso, 2),
            FechaEntrega = FechaPicker.Date ?? DateTime.Today,
            Folio = folio
        });
        ConfirmarBtn.IsEnabled = true;

        if (r == null) { MostrarError("No se pudo conectar con el servidor. Intenta de nuevo."); return; }
        if (!r.Ok) { MostrarError(r.Mensaje); return; }

        // ------------------ PASO 3: COMPROBANTE ------------------
        ExitoMensaje.Text = r.Mensaje;
        ExitoCentro.Text = $"Centro de acopio: {r.NombrePunto} · Peso entregado: {r.PesoKg:0.0} kg";
        ExitoFolio.Text = $"Folio del comprobante: {r.Folio}";
        ExitoPuntos.Text = $"+{r.PuntosGanados} pts";
        ExitoCo2.Text = $"+{r.Co2Ganado:0.00} kg";
        InsigniasBox.IsVisible = r.InsigniasNuevas.Count > 0;
        ExitoInsignias.Text = string.Join(" · ", r.InsigniasNuevas);
        ExitoExtra.Text = $"+{r.PuntosExtra} pts extra";
        MostrarPaso(3);
    }

    // ------------------ ACCIONES DEL COMPROBANTE ------------------
    private async void OnVolverMenu(object? sender, EventArgs e)
    {
        Reiniciar();
        await Shell.Current.GoToAsync("//App/Menu");
    }

    private void OnOtroAporte(object? sender, EventArgs e) => Reiniciar();

    private void Reiniciar()
    {
        PesoEntry.Text = "";
        FolioEntry.Text = "";
        FechaPicker.Date = DateTime.Today;
        ErrorLabel.IsVisible = false;
        puntoSel = null;
        ListaPuntos.SelectedItem = null;
        ContinuarBtn.IsEnabled = false;
        SeleccionTitulo.Text = "Ningún centro seleccionado";
        SeleccionDetalle.Text = "Toca un marcador del mapa o un centro de la lista.";
        OnCalcular(null, EventArgs.Empty);
        MostrarPaso(1);
    }
}
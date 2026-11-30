using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ProyectoROOTYMovil.Models;

namespace ProyectoROOTYMovil.Services;

// Versión con API: mismos métodos que la versión con SQL directo, así las páginas NO cambian.
public static class Datos
{
    // Con cable USB: adb reverse tcp:5000 tcp:5000 hace que localhost del teléfono apunte a la PC.
    // (Si luego usas Wi-Fi sin cable, cambia por "http://IP-DE-TU-PC:5000" en Android.)
    public static string BaseUrl { get; set; } = "http://localhost:5000";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web);

    private static string? Token;

    // Las páginas preguntan "Datos.UsuarioId != null" para saber si hay sesión: con la API basta con tener token
    public static int? UsuarioId => Token != null ? 1 : null;

    private static async Task<T?> Enviar<T>(HttpMethod metodo, string ruta, object? cuerpo = null) where T : class
    {
        try
        {
            using var req = new HttpRequestMessage(metodo, BaseUrl + ruta);
            if (Token != null) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
            if (cuerpo != null)
                req.Content = new StringContent(JsonSerializer.Serialize(cuerpo, Opciones), Encoding.UTF8, "application/json");

            using var resp = await Http.SendAsync(req);

            if (resp.StatusCode == HttpStatusCode.Unauthorized && Token != null)
            {
                Token = null;   // sesión vencida: regresar al login
                await MainThread.InvokeOnMainThreadAsync(() => Shell.Current.GoToAsync("//Login"));
                return null;
            }
            if (!resp.IsSuccessStatusCode) return null;

            return JsonSerializer.Deserialize<T>(await resp.Content.ReadAsStringAsync(), Opciones);
        }
        catch
        {
            return null;   // sin conexión, tiempo agotado, etc.
        }
    }

    public static async Task<LoginResponse?> Login(string correo, string password)
    {
        var r = await Enviar<LoginResponse>(HttpMethod.Post, "/api/login", new { correo, password });
        if (r is { Ok: true }) Token = r.Token;
        return r;
    }

    public static Task<ApiResult?> Registro(string nombre, string correo, string password, string confirmarPassword) =>
        Enviar<ApiResult>(HttpMethod.Post, "/api/registro", new { nombre, correo, password, confirmarPassword });

    public static async Task CerrarSesion()
    {
        await Enviar<ApiResult>(HttpMethod.Post, "/api/logout");
        Token = null;
    }

    public static Task<PerfilResponse?> Perfil() => Enviar<PerfilResponse>(HttpMethod.Get, "/api/perfil");
    public static Task<Models.Catalogos?> Catalogos() => Enviar<Models.Catalogos>(HttpMethod.Get, "/api/catalogos");
    public static Task<AporteResponse?> RegistrarAporte(AporteRequest a) => Enviar<AporteResponse>(HttpMethod.Post, "/api/aportes", a);
    public static Task<RecompensasResponse?> Recompensas() => Enviar<RecompensasResponse>(HttpMethod.Get, "/api/recompensas");
    public static Task<CanjeResponse?> Canjear(int recompensaId) => Enviar<CanjeResponse>(HttpMethod.Post, "/api/canjes", new { recompensaId });
}
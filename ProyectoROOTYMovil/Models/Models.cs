namespace ProyectoROOTYMovil.Models;

public class ApiResult
{
    public bool Ok { get; set; }
    public string Mensaje { get; set; } = "";
}

public class LoginResponse : ApiResult
{
    public string Token { get; set; } = "";
    public string Nombre { get; set; } = "";
}

public class PuntoAcopio
{
    public int PuntoId { get; set; }
    public string NombrePunto { get; set; } = "";
    public string UbicacionDetalle { get; set; } = "";
    public decimal Latitud { get; set; }
    public decimal Longitud { get; set; }
    public int Numero { get; set; }   // posición en la lista (1, 2, 3...)
}

public class Material
{
    public int MaterialId { get; set; }
    public string NombreMaterial { get; set; } = "";
    public int PuntosPorKg { get; set; }
    public decimal Co2PorKg { get; set; }
    public string Etiqueta => $"{NombreMaterial} ({PuntosPorKg} pts / kg)";
}

public class Catalogos : ApiResult
{
    public List<PuntoAcopio> Puntos { get; set; } = new();
    public List<Material> Materiales { get; set; } = new();
}

public class AporteRequest
{
    public int PuntoId { get; set; }
    public int MaterialId { get; set; }
    public decimal PesoKg { get; set; }
    public DateTime FechaEntrega { get; set; }
    public string Folio { get; set; } = "";
}

public class AporteResponse : ApiResult
{
    public string NombrePunto { get; set; } = "";
    public decimal PesoKg { get; set; }
    public string Folio { get; set; } = "";
    public int PuntosGanados { get; set; }
    public decimal Co2Ganado { get; set; }
    public List<string> InsigniasNuevas { get; set; } = new();
    public int PuntosExtra { get; set; }
}

public class Insignia
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public decimal Co2Requerido { get; set; }
    public int PuntosRecompensa { get; set; }
    public bool Desbloqueada { get; set; }
    public string Icono => Desbloqueada ? "⭐" : "🔒";
    public string PuntosTexto => $"+{PuntosRecompensa} pts";
    public double Opacidad => Desbloqueada ? 1 : 0.55;
}

public class AporteHistorial
{
    public DateTime Fecha { get; set; }
    public string Centro { get; set; } = "";
    public string Material { get; set; } = "";
    public decimal PesoKg { get; set; }
    public decimal Co2 { get; set; }
    public int Puntos { get; set; }
    public string Detalle => $"{Material} · {PesoKg:0.0} kg · {Co2:0.00} kg CO₂ · {Fecha:dd/MM/yyyy}";
    public string PuntosTexto => $"+{Puntos} pts";
}

public class CanjeHistorial
{
    public DateTime Fecha { get; set; }
    public string Recompensa { get; set; } = "";
    public int CostoPuntos { get; set; }
    public string Codigo { get; set; } = "";
    public string Estado { get; set; } = "";
    public string FechaTexto => Fecha.ToString("dd/MM/yyyy HH:mm");
    public string PuntosTexto => $"-{CostoPuntos} pts";
}

public class PerfilResponse : ApiResult
{
    public string Nombre { get; set; } = "";
    public string Inicial { get; set; } = "R";
    public string Nivel { get; set; } = "";
    public int PuntosDisponibles { get; set; }
    public decimal TotalKg { get; set; }
    public decimal TotalCo2 { get; set; }
    public int InsigniasObtenidas { get; set; }
    public int InsigniasTotal { get; set; }
    public List<Insignia> Insignias { get; set; } = new();
    public List<AporteHistorial> Aportes { get; set; } = new();
    public List<CanjeHistorial> Canjes { get; set; } = new();
}

public class Recompensa
{
    public int RecompensaId { get; set; }
    public string Titulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int CostoPuntos { get; set; }
    public int Stock { get; set; }
    public string ColorMarca { get; set; } = "#2e7d32";
    public string ImagenArchivo { get; set; } = "";
    public int Saldo { get; set; }   // lo llena la página después de cargar

    public string ImagenUrl => $"{ProyectoROOTYMovil.Services.Datos.BaseUrl}/images/recompensas/{ImagenArchivo}";   // imagen servida por tu sitio web
    public string CostoTexto => $"{CostoPuntos} pts";
    public bool PuedeCanjear => Stock > 0 && Saldo >= CostoPuntos;
    public string TextoBoton => Stock <= 0 ? "Agotado" : Saldo < CostoPuntos ? "Puntos insuficientes" : "Canjear ahora";
}

public class RecompensasResponse : ApiResult
{
    public int PuntosDisponibles { get; set; }
    public List<Recompensa> Items { get; set; } = new();
}

public class CanjeResponse : ApiResult
{
    public string Titulo { get; set; } = "";
    public string Codigo { get; set; } = "";
    public string Url { get; set; } = "";
    public int PuntosRestantes { get; set; }
}
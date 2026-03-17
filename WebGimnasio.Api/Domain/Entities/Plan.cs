using WebGimnasio.Api.Domain.Common;

namespace WebGimnasio.Api.Domain.Entities;

public enum EstadoPlan
{
    Inactivo = 0,
    Activo = 1
}

public class Plan : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int DuracionDias { get; set; }
    public EstadoPlan Estado { get; set; }

    // Navegaciones
    public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
}

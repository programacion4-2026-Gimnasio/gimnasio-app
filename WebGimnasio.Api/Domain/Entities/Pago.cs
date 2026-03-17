using WebGimnasio.Api.Domain.Common;

namespace WebGimnasio.Api.Domain.Entities;

public enum EstadoPago
{
    Pendiente = 0,
    Completado = 1,
    Fallido = 2,
    Reembolsado = 3
}

public class Pago : EntityBase
{
    public Guid ClienteId { get; set; }
    public Guid MembresiaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
    public EstadoPago Estado { get; set; }

    // Navegaciones
    public Cliente Cliente { get; set; } = null!;
    public Membresia Membresia { get; set; } = null!;
}

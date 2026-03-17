using WebGimnasio.Api.Domain.Common;

namespace WebGimnasio.Api.Domain.Entities;

public enum EstadoMembresia
{
    Inactiva = 0,
    Activa = 1,
    Vencida = 2,
    Cancelada = 3
}

public class Membresia : EntityBase
{
    public Guid ClienteId { get; set; }
    public Guid PlanId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public EstadoMembresia Estado { get; set; }

    // Navegaciones
    public Cliente Cliente { get; set; } = null!;
    public Plan Plan { get; set; } = null!;
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}

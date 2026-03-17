using WebGimnasio.Api.Domain.Common;

namespace WebGimnasio.Api.Domain.Entities;

public class Asistencia : EntityBase
{
    public Guid ClienteId { get; set; }
    public DateTime FechaHora { get; set; }

    // Navegación
    public Cliente Cliente { get; set; } = null!;
}

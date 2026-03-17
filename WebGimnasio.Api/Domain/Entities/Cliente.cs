using WebGimnasio.Api.Domain.Common;

namespace WebGimnasio.Api.Domain.Entities;

public enum EstadoCliente
{
    Inactivo = 0,
    Activo = 1
}

public class Cliente : EntityBase
{
    public string Documento { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public EstadoCliente Estado { get; set; }

    // Navegaciones
    public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
}

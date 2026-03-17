using System;

namespace WebGimnasio.Api.Application.DTOs.Responses
{
    public class PagoResponse
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }
        public Guid MembresiaId { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public int Estado { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}

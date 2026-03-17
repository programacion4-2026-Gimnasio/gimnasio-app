using System;

namespace WebGimnasio.Api.Application.DTOs.Requests
{
    public class CreatePagoRequest
    {
        public Guid ClienteId { get; set; }
        public Guid MembresiaId { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
    }

    public class UpdatePagoRequest
    {
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public int Estado { get; set; }
    }
}

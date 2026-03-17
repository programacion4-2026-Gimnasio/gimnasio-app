using System;

namespace WebGimnasio.Api.Application.DTOs.Responses
{
    public class PlanResponse
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int DuracionMeses { get; set; }
        public bool Activo { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}

using System;

namespace WebGimnasio.Api.Application.DTOs.Responses
{
    public class MembresiaResponse
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }
        public Guid PlanId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int Estado { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}

using System;

namespace WebGimnasio.Api.Application.DTOs.Requests
{
    public class CreateMembresiaRequest
    {
        public Guid ClienteId { get; set; }
        public Guid PlanId { get; set; }
        public DateTime FechaInicio { get; set; }
    }

    public class UpdateMembresiaRequest
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int Estado { get; set; }
    }
}

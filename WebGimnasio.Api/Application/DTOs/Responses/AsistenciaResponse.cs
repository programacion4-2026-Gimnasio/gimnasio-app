using System;

namespace WebGimnasio.Api.Application.DTOs.Responses
{
    public class AsistenciaResponse
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }
        public DateTime FechaHoraEntrada { get; set; }
        public DateTime? FechaHoraSalida { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}

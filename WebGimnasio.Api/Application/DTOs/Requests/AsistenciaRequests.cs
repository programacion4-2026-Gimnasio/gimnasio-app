using System;

namespace WebGimnasio.Api.Application.DTOs.Requests
{
    public class CreateAsistenciaRequest
    {
        public Guid ClienteId { get; set; }
        public DateTime FechaHoraEntrada { get; set; }
    }

    public class UpdateAsistenciaRequest
    {
        public DateTime? FechaHoraSalida { get; set; }
    }
}

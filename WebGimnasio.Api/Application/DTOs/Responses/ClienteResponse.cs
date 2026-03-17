using System;

namespace WebGimnasio.Api.Application.DTOs.Responses
{
    public class ClienteResponse
    {
        public Guid Id { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public int Estado { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}

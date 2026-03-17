using System;

namespace WebGimnasio.Api.Application.DTOs.Requests
{
    public class CreatePlanRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int DuracionMeses { get; set; }
    }

    public class UpdatePlanRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int DuracionMeses { get; set; }
        public bool Activo { get; set; }
    }
}

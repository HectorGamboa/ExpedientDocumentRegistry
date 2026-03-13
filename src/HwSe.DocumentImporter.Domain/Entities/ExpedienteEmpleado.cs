using System;

namespace HwSe.DocumentImporter.Domain.Entities;

public class ExpedienteEmpleado
{
    public int ExpedienteEmpleadoId { get; set; }
    public string Numemp { get; set; } = null!;
    public int IIdSistemaNomina { get; set; }
    public string Curp { get; set; } = null!;
    public string? Rfc { get; set; }
    public int EstatusId { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string UsuarioId { get; set; } = null!;
    public int? CajonId { get; set; }
    public bool? Completo { get; set; }
    public string? Observaciones { get; set; }

    public virtual ICollection<ExpedienteDocto> ExpedienteDoctos { get; set; } = new List<ExpedienteDocto>();
}

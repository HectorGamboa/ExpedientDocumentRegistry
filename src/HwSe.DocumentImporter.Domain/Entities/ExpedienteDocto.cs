using System;

namespace HwSe.DocumentImporter.Domain.Entities;

public class ExpedienteDocto
{
    public int ExpedienteEmpleadoId { get; set; }
    public int DocumentoId { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string UsuarioId { get; set; } = null!;
    public int EstatusId { get; set; }
    public bool? DocumentoCorrecto { get; set; }
    public int? ExpedienteSubcarpetaId { get; set; }
    public string? Observaciones { get; set; }

    // Navigation properties
    public virtual ExpedienteEmpleado ExpedienteEmpleado { get; set; } = null!;
    public virtual Documento Documento { get; set; } = null!;
    public virtual ExpedienteSubcarpeta? ExpedienteSubcarpeta { get; set; }
}

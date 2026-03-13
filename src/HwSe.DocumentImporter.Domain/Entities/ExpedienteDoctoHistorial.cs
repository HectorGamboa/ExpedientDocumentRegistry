using System;

namespace HwSe.DocumentImporter.Domain.Entities;

public class ExpedienteDoctoHistorial
{
    public int ExpedienteDoctoHistorialId { get; set; }
    public int ExpedienteEmpleadoId { get; set; }
    public int DocumentoId { get; set; }
    public int EstatusId { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string UsuarioId { get; set; } = null!;
    public string? Observaciones { get; set; }
}

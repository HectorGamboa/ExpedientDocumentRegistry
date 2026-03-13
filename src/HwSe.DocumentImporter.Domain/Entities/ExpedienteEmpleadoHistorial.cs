using System;

namespace HwSe.DocumentImporter.Domain.Entities;

public class ExpedienteEmpleadoHistorial
{
    public int ExpedienteEmpleadoHistorialId { get; set; }
    public int ExpedienteEmpleadoId { get; set; }
    public int EstatusId { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string UsuarioId { get; set; } = null!;
    public string? Observaciones { get; set; }
}

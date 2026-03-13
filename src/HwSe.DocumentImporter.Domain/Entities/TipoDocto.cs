using System;

namespace HwSe.DocumentImporter.Domain.Entities;

public class TipoDocto
{
    public int TipoDoctoId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripción { get; set; }
    public int? ClasificacionDoctoId { get; set; }
    public int? TipoDoctoPadreId { get; set; }
    public string? Tipo { get; set; }
    public string? Codigo { get; set; }
    public bool Deshabilitado { get; set; }
}

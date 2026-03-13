using System;

namespace HwSe.DocumentImporter.Domain.Entities;

public class Documento
{
    public int DocumentoId { get; set; }
    public int? TipoDoctoId { get; set; }
    public string Url { get; set; } = null!;
    public string NombreArchivo { get; set; } = null!;
    public string Extension { get; set; } = null!;
    public string Numemp { get; set; } = null!;
    public string Curp { get; set; } = null!;
    public string? Rfc { get; set; }
    public DateTime? FechaDocumento { get; set; }
    public int? ContratacionId { get; set; }
    public int? PropietarioId { get; set; }
    public int EstatusId { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string UsuarioId { get; set; } = null!;
    public string NombreArchivoOriginal { get; set; } = null!;

    // Navigation properties
    public virtual TipoDocto? TipoDocto { get; set; }
}

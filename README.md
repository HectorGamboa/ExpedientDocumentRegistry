# HwSe.DocumentImporter

Consola de importación de metadatos de documentos para el sistema HW_SE.

## Descripción

Esta aplicación sincroniza metadatos de archivos alojados en un servidor remoto (o carpeta compartida) hacia una base de datos SQL Server.
No copia los archivos físicamente, solo registra su existencia y relación con el expediente del empleado.

## Requisitos

- .NET 8 SDK
- SQL Server

## Estructura del Proyecto

- **HwSe.DocumentImporter.Domain**: Entidades de base de datos.
- **HwSe.DocumentImporter.Application**: Lógica de negocio, interfaces y servicios de importación.
- **HwSe.DocumentImporter.Infrastructure**: Persistencia (EF Core) y proveedores de archivos.
- **HwSe.DocumentImporter.Console**: Punto de entrada, configuración y logging.

## Configuración

Edite el archivo `appsettings.json` en el proyecto Console:

```json
{
  "ConnectionStrings": {
    "HwSeDb": "Server=...;Database=..."
  },
  "RemoteFileSource": {
    "RootPath": "\\\\servidor\\compartido\\expedientes"
  },
  "ImportOptions": {
    "DryRun": false,
    "CreateHistoryRecords": true
  }
}
```

## Ejecución

Desde la raíz de la solución:

```bash
dotnet run --project src/HwSe.DocumentImporter.Console/HwSe.DocumentImporter.Console.csproj
```

### Argumentos Opcionales

- `--dry-run=true`: Ejecuta el proceso sin guardar cambios en la base de datos.
- `--curp=XXXX000000HXXYYY00`: Procesa únicamente el empleado con ese CURP.
- `--max-employees=10`: Limita el proceso a los primeros 10 empleados encontrados.

## Reglas de Importación

1. La carpeta raíz debe contener subcarpetas cuyo nombre sea el CURP del empleado.
2. Se recorren todas las subcarpetas de forma recursiva.
3. Se asocia la `ExpedienteSubcarpetaId` si el nombre de la carpeta contenedora inmediata coincide con un registro en la tabla `ExpedienteSubcarpeta`.
4. La deduplicación se basa en `NombreArchivoOriginal` por empleado.
5. Se utiliza la fecha de última modificación del archivo como `FechaDocumento`.
6. Se genera un `Guid` para el campo `NombreArchivo` del documento.

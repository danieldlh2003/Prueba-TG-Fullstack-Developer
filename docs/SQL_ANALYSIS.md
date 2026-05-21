# Análisis del modelo SQL - Production Tracking

## Objetivo del modelo

Persistir órdenes de producción, ventanas identificables globalmente (GUID), estaciones de línea, movimientos auditables y usuarios autenticables, garantizando integridad referencial y reglas de avance secuencial.

## Tablas principales

### `ProductionOrders`

Representa el lote/orden. Campos clave:

- `OrderNumber` (único): identificador de negocio.
- `PlannedWindowCount`: cupo de ventanas.
- `StatusCode`: `Pending` | `InProgress` | `Completed` | `Cancelled`.
- Índice por `StatusCode` para consultas del dashboard.

### `Windows`

Unidad trazable. Campos clave:

- `PublicId` (UNIQUEIDENTIFIER, único): GUID expuesto a QR y APIs.
- `QrPayload`: contenido codificado (formato `WINDOW:{guid}`).
- `CurrentStationId`: estación activa (NULL entre estaciones).
- `LastCompletedStationSequence`: control de secuencia (0..4).
- Índices en `PublicId`, `ProductionOrderId`, `CurrentStationId` filtrado.

### `WindowMovementHistory`

Auditoría append-only. Cada fila registra acción, estaciones origen/destino, usuario y timestamp. Índice `(WindowId, PerformedAtUtc DESC)` optimiza trazabilidad.

### Catálogos

- `Stations`: 4 estaciones con `SequenceOrder` único (1-4).
- `Roles` / `Users`: autenticación y autorización base.

## Stored Procedures - decisión de diseño

| SP | Responsabilidad |
|----|-----------------|
| `usp_ProductionOrder_Create` | Alta de orden con validación de duplicado |
| `usp_Window_CreateBatch` | Generación masiva de ventanas + historial inicial |
| `usp_Window_AdvanceStation` | Reglas secuenciales transaccionales |
| `usp_ProductionOrder_TryComplete` | Cierre automático de orden |
| `usp_Window_GetDashboardSummary` | Agregaciones para tiempo casi real |

**Por qué SP y no SQL inline desde C#:**

- Contrato estable entre capas.
- Lógica transaccional cercana a los datos.
- Demuestra competencia SQL Server exigida en la prueba.

## Constraints relevantes

- `CK_Stations_SequenceOrder`: solo 1-4.
- `CK_Windows_StatusCode`: estados controlados.
- `UQ_Windows_Order_Sequence`: numeración única por orden.
- FKs con integridad referencial completa.

## Flujo de avance (resumen)

```
Created -> InProduction (Corte start) -> ... -> Completed (Empaque complete)
```

`usp_Window_AdvanceStation`:

- `StationStarted`: exige `TargetSequence = LastCompleted + 1` y sin estación activa.
- `StationCompleted`: exige estación activa; si secuencia 4, marca ventana `Completed`.

## Escalabilidad (consideraciones)

- Historial particionable por fecha en producción real.
- `PublicId` evita exponer IDs internos.
- SPs permiten optimizar planes de ejecución independientes del despliegue de la API.


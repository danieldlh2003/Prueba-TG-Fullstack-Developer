# Production Tracking - Prueba Técnica Fullstack

Sistema de trazabilidad de línea de producción de ventanas para **Tecnoglass / Energía Solar S.A.**

## Stack

| Capa | Tecnología |
|------|------------|
| Backend | ASP.NET Core 8, Clean Architecture |
| Datos | SQL Server, Dapper, Stored Procedures |
| Auth | JWT Bearer |
| Frontend | Angular 21, Angular Material |
| QR | QRCoder (backend) |

## Estructura del monorepo

```
/backend     -> API + Application + Domain + Infrastructure
/frontend    -> Angular 21 SPA
/database    -> Scripts SQL Server
/docs        -> Arquitectura y análisis
```

## Requisitos

- .NET 8 SDK
- SQL Server (LocalDB o instancia completa)
- Node.js 20+ y npm
- Angular CLI 21 (`npx @angular/cli@21`)

## Base de datos

Ejecutar en orden (SQL Server Management Studio o `sqlcmd`):

1. `database/scripts/001_Schema.sql`
2. `database/scripts/002_Seed.sql`
3. `database/scripts/004_StoredProcedures.sql`

Credenciales demo: **admin** / **Admin123!**

Ajustar connection string en `backend/ProductionTracking.API/appsettings.json`.

## Backend

```powershell
cd backend
dotnet build ProductionTracking.sln
dotnet run --project ProductionTracking.API
```

Swagger (perfil https): `https://localhost:7009/swagger`  
API HTTP (perfil por defecto http): `http://localhost:5000/swagger`

El frontend usa `http://localhost:5000/api` por defecto (evita errores de certificado HTTPS en desarrollo y se puede cambiar en cualquier momento).

### Endpoints principales

| Método | Ruta | Descripción |
| POST | `/api/auth/login` | Autenticación JWT |
| GET | `/api/dashboard/summary` | KPIs y carga por estación |
| POST | `/api/production-orders` | Crear orden |
| POST | `/api/production-orders/{id}/windows` | Registrar ventanas (GUID + QR) |
| POST | `/api/windows/{publicId}/advance` | Iniciar/completar estación |
| GET | `/api/windows/{publicId}/traceability` | Historial de movimientos |
| GET | `/api/windows/{publicId}/qr` | Imagen PNG del QR |

## Frontend

```powershell
cd frontend
npm install
npm start
```

App: `http://localhost:4200`

Configurar API en `frontend/src/environments/environment.ts`.

## Dashboard operativo

El endpoint `GET /api/dashboard/summary` expone:

- KPIs: órdenes activas, ventanas pendientes, completadas hoy
- **Avance global por lote:** porcentaje = ventanas empacadas / ventanas planificadas (barra de progreso por orden)
- **Distribución por estación:** ventanas actualmente en Corte, Troquel, Ensamble o Empaque

Actualización en UI cada **10 segundos** (polling). Ver sección *Tiempo casi real* más abajo.

## Tiempo casi real (decisión de diseño)

La prueba pide consulta en tiempo real del estado de las ventanas. La solución usa **refresco periódico (polling cada 10 s)** en el dashboard, lo cual:

- Cumple el monitoreo operativo sin añadir complejidad de infraestructura
- Es fácil de sustituir por **SignalR** o **SSE** si lo requiere

## Reglas de negocio implementadas

1. **GUID único** por ventana (`PublicId`).
2. **Secuencia obligatoria**: Corte -> Troquel -> Ensamble -> Empaque.
3. No se puede iniciar una estación sin completar la anterior (`LastCompletedStationSequence`).
4. **Historial completo** en `WindowMovementHistory`.
5. **Cierre de orden** automático cuando todas las ventanas están `Completed` (empacadas).

## Arquitectura y análisis

- [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) — capas y dependencias.
- [docs/SQL_ANALYSIS.md](docs/SQL_ANALYSIS.md) — modelo de datos propio.

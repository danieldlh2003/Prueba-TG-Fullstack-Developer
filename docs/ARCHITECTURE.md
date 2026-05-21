# Arquitectura - Production Tracking

## Capas y dependencias

```
API  -->  Application, Infrastructure (solo composición DI)
Infrastructure  -->  Application, Domain
Application  -->  Domain
Domain  -->  (ninguna)
```

| Capa | Responsabilidad |
| **Domain** | Entidades, enums, excepciones de dominio, reglas invariantes |
| **Application** | Casos de uso, DTOs, interfaces de repositorios, validación FluentValidation |
| **Infrastructure** | Dapper + SQL Server (SP), JWT, QR, implementación de repositorios |
| **API** | Controllers REST, middleware, configuración, sin lógica de negocio |

## Convenciones

- Acceso a datos exclusivamente vía **Stored Procedures** invocados desde Infrastructure.
- Reglas de avance secuencial y cierre de producción en **Application** (orquestación) con validación reforzada en **SP** donde aplique transaccionalidad.
- Identificador público de ventana: **GUID** (`PublicId`). Claves internas: `int` identity.
- Auditoría: tabla `WindowMovementHistory` + usuario y timestamp en cada movimiento.

## Estructura de carpetas

```
Domain/
  Entities/
  Enums/
  Exceptions/

Application/
  Common/          (Result, interfaces transversales)
  DTOs/
  Interfaces/
  Services/
  Validators/
  DependencyInjection/

Infrastructure/
  Persistence/
  Security/
  Services/
  DependencyInjection/

API/
  Controllers/
  Middleware/
  Extensions/
```

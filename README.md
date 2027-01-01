# RepairFlow
![CI](https://github.com/Fergcl/RepairFlow/actions/workflows/ci.yml/badge.svg)

Portal para aprobar presupuestos de taller entre talleres y empresas de renting.

> En desarrollo. Proyecto de portfolio mientras estudio desarrollo web con C# y .NET.

## El problema

En Euromaster tramité autorizaciones entre talleres y empresas de renting, con más de 200 órdenes de taller al día. Mientras un presupuesto espera aprobación, el coche está parado.

RepairFlow quiere automatizar ese paso: aprobar solo lo que cumple las reglas, enviar a revisión el resto, avisar al taller automáticamente y medir cuánto se tarda en aprobar.

## Estados de una orden

```mermaid
stateDiagram-v2
    [*] --> Borrador
    Borrador --> Enviada
    Enviada --> AutoAprobada
    Enviada --> EnRevision

    EnRevision --> InfoSolicitada
    InfoSolicitada --> Enviada

    EnRevision --> Aprobada
    EnRevision --> AprobadaParcial
    EnRevision --> Rechazada

    AutoAprobada --> EnReparacion
    Aprobada --> EnReparacion
    AprobadaParcial --> EnReparacion

    EnReparacion --> Finalizada
    Finalizada --> Facturada

    Rechazada --> [*]
    Facturada --> [*]
```

## Estado actual

- [x] Solución con proyecto de dominio y proyecto de tests
- [x] Estados de una orden de reparación
- [x] Transiciones entre estados y sus tests
- [x] Líneas de presupuesto con validación e importe calculado
- [x] Integración continua con GitHub Actions
- [x] Líneas dentro de la orden e importe total
- [ ] Persistencia con EF Core y SQL Server
- [ ] Web con ASP.NET Core MVC

## Hoja de ruta

El proyecto avanza por niveles. Cada uno se cierra cuando funciona y está probado.

## Hoja de ruta

- [x] **Dominio:** reglas de negocio, estados y tests
- [x] **Integración continua:** GitHub Actions
- [ ] **Datos:** SQL Server y EF Core
- [ ] **Web:** ASP.NET Core MVC
- [ ] **Git profesional:** ramas y Pull Requests
- [ ] **Docker:** Docker Compose
- [ ] **Despliegue:** demo pública
- [ ] **Extras:** roles, API REST, notificaciones e IA

## Estructura

Monolito modular: una sola aplicación, dividida en proyectos con responsabilidades separadas.

```
src/
  RepairFlow.Domain/ reglas del negocio: estados, líneas e importes
  RepairFlow.Infrastructure/ base de datos con EF Core (en construcción)
tests/
  RepairFlow.Domain.Tests/ pruebas de las reglas
```

```mermaid
flowchart BT
    Infrastructure --> Domain
    Tests[Domain.Tests] --> Domain
```

Las dependencias apuntan hacia el dominio, que no conoce a nadie. Así las reglas se prueban sin base de datos.

## Tecnologías

C#, .NET 10 y xUnit.

## Cómo ejecutar los tests

Necesitas el SDK de .NET 10.

```bash
dotnet test
```
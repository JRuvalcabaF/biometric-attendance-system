# Sistema de Control de Asistencia Biométrico

Aplicación para el **registro de asistencia de personal mediante huella dactilar**, con captura fotográfica del empleado (webcam) y de una cámara IP en el punto de acceso al momento del checado. Los registros se envían a un backend a través de una **API REST**.

> Proyecto de portafolio. Desarrollado desde cero con datos ficticios. Esta versión de demostración usa **biometría y cámaras simuladas** para poder ejecutar el flujo completo sin hardware; la lógica de negocio es la misma que en una versión productiva.

## Características

- **Identificación biométrica** por huella dactilar (interfaz `IFingerprintReader`).
- **Captura de imágenes**: foto del empleado (webcam) e imagen del punto de acceso (cámara IP) — interfaz `ICameraService`.
- **Resolución automática de entrada/salida** según el último registro del empleado en el día.
- **Envío a API REST** de cada checada, con resguardo local si la API no está disponible.
- Diseño desacoplado mediante interfaces: el hardware real se conecta implementando `IFingerprintReader` e `ICameraService`, sin tocar la lógica de negocio.

## Tecnologías

| Área | Tecnología |
|------|-----------|
| Lenguaje | C# |
| Plataforma | .NET 8 |
| Comunicación | HttpClient + API REST (JSON) |
| Patrón | Inyección de dependencias por interfaces (Ports & Adapters) |

## Arquitectura

```
        ┌────────────────────────┐
        │   AttendanceService     │  (orquestación del flujo)
        └───────────┬────────────┘
        ┌───────────┼─────────────┬───────────────┐
        ▼           ▼             ▼               ▼
IFingerprintReader ICameraService AttendanceApiClient  (modelos)
 (huella)          (webcam/IP)    (API REST)
```

Las implementaciones `Simulated*` permiten correr sin hardware. Para producción se
sustituyen por las que envuelven el SDK del lector y las cámaras reales.

## Cómo ejecutar

Requisito: **.NET SDK 8+**

```bash
dotnet run
```

Menú interactivo:
1. **Registrar checada** → selecciona un empleado (simula la huella) y genera el registro.
2. **Ver registros del día** → lista las checadas de la sesión.
0. **Salir**

## Estructura del proyecto

```
biometric-attendance-system/
├── BiometricAttendance.csproj
├── Program.cs
├── Models/
│   ├── Employee.cs
│   └── AttendanceRecord.cs
└── Services/
    ├── IFingerprintReader.cs        + SimulatedFingerprintReader.cs
    ├── ICameraService.cs            + SimulatedCameraService.cs
    ├── AttendanceApiClient.cs
    └── AttendanceService.cs
```

## Posibles mejoras

- Implementación real del SDK biométrico y de captura de cámaras.
- Persistencia local (SQLite) para la cola de reintentos.
- Interfaz gráfica (WinForms / WPF) además del modo consola.
- Autenticación y roles para la administración de empleados.

## Autor

**Ing. Jorge Guillermo Ruvalcaba Favela** — Ingeniero en Sistemas
[GitHub](https://github.com/JRuvalcabaF)

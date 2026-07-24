using BiometricAttendance.Models;
using BiometricAttendance.Services;

// ---------------------------------------------------------------------------
// Sistema de Control de Asistencia Biometrico - App de demostracion (consola).
//
// Version de portafolio con biometria y camaras SIMULADAS, para poder ejecutar
// el flujo completo sin el hardware. La logica de negocio (identificacion,
// resolucion de entrada/salida, captura y envio a la API) es la misma que en
// una version productiva.
// ---------------------------------------------------------------------------

var employees = new List<Employee>
{
    new() { Id = 1, FullName = "Empleado Uno",  Department = "Almacen",     FingerprintTemplateId = "TPL-001" },
    new() { Id = 2, FullName = "Empleado Dos",  Department = "Produccion",  FingerprintTemplateId = "TPL-002" },
    new() { Id = 3, FullName = "Empleado Tres", Department = "Administracion", FingerprintTemplateId = "TPL-003" },
};

var reader = new SimulatedFingerprintReader();
var camera = new SimulatedCameraService();
var api = new AttendanceApiClient("http://localhost:5000");
var service = new AttendanceService(reader, camera, api);

Console.WriteLine("==============================================");
Console.WriteLine("  Sistema de Control de Asistencia Biometrico ");
Console.WriteLine("  (version de demostracion)                   ");
Console.WriteLine("==============================================");

bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("Menu:");
    Console.WriteLine("  1) Registrar checada");
    Console.WriteLine("  2) Ver registros del dia");
    Console.WriteLine("  0) Salir");
    Console.Write("> ");

    switch (Console.ReadLine())
    {
        case "1":
            await service.RegisterCheckAsync(employees);
            break;

        case "2":
            Console.WriteLine();
            Console.WriteLine("Registros:");
            if (service.LocalLog.Count == 0)
            {
                Console.WriteLine("  (sin registros)");
            }
            else
            {
                foreach (var r in service.LocalLog)
                    Console.WriteLine($"  {r}");
            }
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Opcion no valida.");
            break;
    }
}

Console.WriteLine("Fin de la sesion.");

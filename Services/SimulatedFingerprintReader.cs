using BiometricAttendance.Models;

namespace BiometricAttendance.Services;

/// <summary>
/// Implementacion simulada del lector de huella.
/// Permite ejecutar la aplicacion sin el dispositivo biometrico real:
/// el operador escoge el empleado para simular una identificacion exitosa.
/// </summary>
public class SimulatedFingerprintReader : IFingerprintReader
{
    public Employee? CaptureAndIdentify(IEnumerable<Employee> enrolledEmployees)
    {
        var employees = enrolledEmployees.ToList();

        Console.WriteLine();
        Console.WriteLine(">> Coloque su dedo en el lector... (simulado)");
        Console.WriteLine("   Seleccione el empleado a identificar:");
        for (int i = 0; i < employees.Count; i++)
        {
            Console.WriteLine($"   {i + 1}) {employees[i].FullName} - {employees[i].Department}");
        }
        Console.WriteLine("   0) Huella no reconocida");
        Console.Write("   > ");

        if (int.TryParse(Console.ReadLine(), out int choice)
            && choice >= 1 && choice <= employees.Count)
        {
            return employees[choice - 1];
        }

        return null;
    }
}

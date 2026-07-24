using BiometricAttendance.Models;

namespace BiometricAttendance.Services;

/// <summary>
/// Abstraccion del lector de huella dactilar.
///
/// En produccion, la implementacion envuelve el SDK del lector fisico
/// (captura de la huella y comparacion contra las plantillas registradas).
/// Aqui se provee una implementacion simulada para poder ejecutar la
/// aplicacion sin el hardware.
/// </summary>
public interface IFingerprintReader
{
    /// <summary>
    /// Captura una huella y devuelve el empleado identificado, o null si no hay coincidencia.
    /// </summary>
    Employee? CaptureAndIdentify(IEnumerable<Employee> enrolledEmployees);
}

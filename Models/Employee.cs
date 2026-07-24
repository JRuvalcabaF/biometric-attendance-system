namespace BiometricAttendance.Models;

/// <summary>
/// Representa a un empleado registrado en el sistema de asistencia.
/// </summary>
public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Identificador de la plantilla de huella dactilar.
    /// En un entorno real corresponde al template biometrico devuelto por el SDK del lector.
    /// </summary>
    public string FingerprintTemplateId { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;
}

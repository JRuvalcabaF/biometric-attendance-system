namespace BiometricAttendance.Models;

public enum CheckType
{
    Entrada,
    Salida
}

/// <summary>
/// Representa un registro de checada (entrada o salida) de un empleado.
/// </summary>
public class AttendanceRecord
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public CheckType Type { get; set; }
    public DateTime Timestamp { get; set; }

    /// <summary>Ruta de la foto capturada con la webcam al momento del registro.</summary>
    public string EmployeePhotoPath { get; set; } = string.Empty;

    /// <summary>Ruta de la imagen capturada desde la camara IP del punto de acceso.</summary>
    public string AccessPointPhotoPath { get; set; } = string.Empty;

    public override string ToString()
        => $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] {EmployeeName} - {Type}";
}

namespace BiometricAttendance.Services;

/// <summary>
/// Abstraccion de la captura de imagenes.
/// En produccion: webcam local (foto del empleado) y camara IP (punto de acceso).
/// La implementacion simulada solo genera una ruta de archivo ficticia.
/// </summary>
public interface ICameraService
{
    /// <summary>Captura la foto del empleado con la webcam local.</summary>
    string CaptureEmployeePhoto(int employeeId);

    /// <summary>Captura una imagen desde la camara IP del punto de acceso.</summary>
    string CaptureAccessPointPhoto();
}

namespace BiometricAttendance.Services;

/// <summary>
/// Implementacion simulada del servicio de camaras.
/// Genera rutas de archivo ficticias en lugar de capturar imagenes reales,
/// para permitir la ejecucion sin hardware.
/// </summary>
public class SimulatedCameraService : ICameraService
{
    private readonly string _basePath;

    public SimulatedCameraService(string basePath = "capturas")
    {
        _basePath = basePath;
    }

    public string CaptureEmployeePhoto(int employeeId)
    {
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        Console.WriteLine("   [camara] Foto de empleado capturada (webcam).");
        return Path.Combine(_basePath, $"empleado_{employeeId}_{stamp}.jpg");
    }

    public string CaptureAccessPointPhoto()
    {
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        Console.WriteLine("   [camara] Imagen del punto de acceso capturada (camara IP).");
        return Path.Combine(_basePath, $"acceso_{stamp}.jpg");
    }
}

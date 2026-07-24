using BiometricAttendance.Models;

namespace BiometricAttendance.Services;

/// <summary>
/// Orquesta el flujo de una checada:
/// identificacion biometrica -> captura de imagenes -> registro -> envio a la API.
/// </summary>
public class AttendanceService
{
    private readonly IFingerprintReader _reader;
    private readonly ICameraService _camera;
    private readonly AttendanceApiClient _api;
    private readonly List<AttendanceRecord> _localLog = new();

    public AttendanceService(IFingerprintReader reader, ICameraService camera, AttendanceApiClient api)
    {
        _reader = reader;
        _camera = camera;
        _api = api;
    }

    public IReadOnlyList<AttendanceRecord> LocalLog => _localLog;

    /// <summary>
    /// Determina el tipo de checada (entrada/salida) alternando segun el ultimo
    /// registro del empleado en el dia.
    /// </summary>
    private CheckType ResolveCheckType(int employeeId)
    {
        var last = _localLog
            .Where(r => r.EmployeeId == employeeId && r.Timestamp.Date == DateTime.Today)
            .OrderByDescending(r => r.Timestamp)
            .FirstOrDefault();

        return last is { Type: CheckType.Entrada } ? CheckType.Salida : CheckType.Entrada;
    }

    /// <summary>
    /// Ejecuta una checada completa. Devuelve el registro generado, o null si
    /// la huella no fue reconocida.
    /// </summary>
    public async Task<AttendanceRecord?> RegisterCheckAsync(IEnumerable<Employee> employees)
    {
        var employee = _reader.CaptureAndIdentify(employees);
        if (employee is null)
        {
            Console.WriteLine("   Huella no reconocida. Registro cancelado.");
            return null;
        }

        var record = new AttendanceRecord
        {
            EmployeeId = employee.Id,
            EmployeeName = employee.FullName,
            Type = ResolveCheckType(employee.Id),
            Timestamp = DateTime.Now,
            EmployeePhotoPath = _camera.CaptureEmployeePhoto(employee.Id),
            AccessPointPhotoPath = _camera.CaptureAccessPointPhoto()
        };

        _localLog.Add(record);

        bool sent = await _api.SendAsync(record);
        Console.WriteLine(sent
            ? "   Registro enviado a la API correctamente."
            : "   API no disponible: registro guardado localmente para reintento.");

        Console.WriteLine($"   >> {record.EmployeeName} - {record.Type} - {record.Timestamp:HH:mm:ss}");
        return record;
    }
}

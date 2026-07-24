using System.Net.Http.Json;
using BiometricAttendance.Models;

namespace BiometricAttendance.Services;

/// <summary>
/// Cliente que envia los registros de asistencia al backend mediante una API REST.
///
/// La URL base se lee de configuracion (aqui, un valor por defecto local).
/// Si la API no esta disponible, el registro se conserva localmente para
/// reintentar el envio mas tarde (comportamiento simulado en esta demo).
/// </summary>
public class AttendanceApiClient
{
    private readonly HttpClient _http;
    private readonly string _endpoint;

    public AttendanceApiClient(string baseUrl = "http://localhost:5000")
    {
        _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        _endpoint = "/api/attendance";
    }

    /// <summary>
    /// Envia un registro de asistencia a la API. Devuelve true si el envio fue exitoso.
    /// </summary>
    public async Task<bool> SendAsync(AttendanceRecord record)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(_endpoint, record);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            // La API no respondio: en produccion se encolaria para reintento.
            return false;
        }
    }
}

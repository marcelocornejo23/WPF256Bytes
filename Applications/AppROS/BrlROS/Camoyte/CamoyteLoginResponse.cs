using EdlROS.Camoyte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text.Json;

namespace BrlROS.Camoyte
{
    #region ApiService
    public class ApiService : Bdl256.ApiService
    {
        private readonly HttpClient _httpClient;
        public ApiService(string apiUrl)
            : base(apiUrl) // llama al constructor de ApiService
        {
        }


        //public async Task<List<AutorizacionDto>> ObtenerAutorizacionesAsync(string token, string fcomu, int oper)
        //{
        //    // Construir la URL con parámetros de query
        //    string url = $"https://acewebapi.aceoncologia.com.ar/EnlaceACEDroguerias/api/v1/Autorizaciones/autorizaciones" +
        //                 $"?fcomu={fcomu}&oper={oper}";

        //    // Crear la solicitud POST vacía
        //    var request = new HttpRequestMessage(HttpMethod.Post, url);

        //    // Agregar encabezado Authorization
        //    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        //    // Enviar la solicitud
        //    HttpResponseMessage response = await _httpClient.SendAsync(request);

        //    // Verificar respuesta
        //    if (response.IsSuccessStatusCode)
        //    {
        //        string json = await response.Content.ReadAsStringAsync();
        //        return JsonSerializer.Deserialize<List<AutorizacionDto>>(json, new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true
        //        });
        //    }
        //    else
        //    {
        //        string error = await response.Content.ReadAsStringAsync();
        //        throw new Exception($"Error al obtener autorizaciones: {response.StatusCode} - {error}");
        //    }
        //}
    }
    #endregion

    #region LoginResponse
    public class LoginResponse : Bdl256.LoginResponse
    {
        public string CodDrog { get; set; }
    }
    #endregion
}

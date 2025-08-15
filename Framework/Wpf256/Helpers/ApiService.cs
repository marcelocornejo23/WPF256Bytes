using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Wpf256
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private string _token;

        // Credenciales guardadas para relogin automático
        private string _username;
        private string _password;

        // Última respuesta de login (base)
        private LoginResponse _loginResponse;
        public LoginResponse LoginResponse => _loginResponse;


        public ApiService(string apiUrl)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(apiUrl)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        #region LoginAsync Genérico
        public async Task<TLoginResponse> LoginAsync<TLoginResponse>(string username, string password)
            where TLoginResponse : LoginResponse, new()

        {
            var loginData = new LoginRequest
            {
                username = username,
                password = password
            };

            var json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("auth/login", content);

            if (response.IsSuccessStatusCode)
            {
                var jsonResult = await response.Content.ReadAsStringAsync();
                var loginResponse = JsonConvert.DeserializeObject<TLoginResponse>(jsonResult);

                if (loginResponse != null)
                {
                    _token = loginResponse.token;
                    _username = username;
                    _password = password;
                    _loginResponse = loginResponse;
                }

                return loginResponse;
            }

            return null;
        }

        // Sobrecarga para TryReloginAsync
        private async Task<bool> LoginAsync(string username, string password)
        {
            var loginResponse = await LoginAsync<LoginResponse>(username, password);
            return loginResponse != null;
        }
        #endregion

        #region TryReloginAsync
        private async Task<bool> TryReloginAsync()
        {
            if (!string.IsNullOrEmpty(_username) && !string.IsNullOrEmpty(_password))
            {
                return await LoginAsync(_username, _password);
            }

            return false;
        }
        #endregion

        #region Logout
        public void Logout()
        {
            _token = null;
            _username = null;
            _password = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
            _loginResponse = null;
        }
        #endregion

        #region AddAuthorizationHeaderIfNeeded
        private void AddAuthorizationHeaderIfNeeded()
        {
            if (!string.IsNullOrEmpty(_token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }
        #endregion

        #region GetAsync
        public async Task<T> GetAsync<T>(string endpoint)
        {
            AddAuthorizationHeaderIfNeeded();
            var response = await _httpClient.GetAsync(endpoint);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && await TryReloginAsync())
            {
                AddAuthorizationHeaderIfNeeded();
                response = await _httpClient.GetAsync(endpoint);
            }

            if (response.IsSuccessStatusCode)
            {
                var jsonResult = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(jsonResult);
            }

            throw new Exception($"GET Error: {response.StatusCode}");
        }
        #endregion

        #region PostAsync
        public async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            AddAuthorizationHeaderIfNeeded();

            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(endpoint, content);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && await TryReloginAsync())
            {
                AddAuthorizationHeaderIfNeeded();
                content = new StringContent(json, Encoding.UTF8, "application/json");
                response = await _httpClient.PostAsync(endpoint, content);
            }

            if (response.IsSuccessStatusCode)
            {
                var jsonResult = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<TResponse>(jsonResult);
            }

            throw new Exception($"POST Error: {response.StatusCode}");
        }
        #endregion

        #region GetLoginResponse<T>
        public TLoginResponse GetLoginResponse<TLoginResponse>()
            where TLoginResponse : LoginResponse
        {
            return _loginResponse as TLoginResponse;
        }
        #endregion
    }

    #region LoginRequest
    public class LoginRequest
    {
        public string username { get; set; }
        public string password { get; set; }
    }
    #endregion

    #region LoginResponse (base)
    public class LoginResponse
    {
        public string token { get; set; }
        public string username { get; set; }
    }
    #endregion

    #region LoginResponseCamoyte (heredado)
    public class LoginResponseCamoyte : LoginResponse
    {
        public string CodDrog { get; set; }
    }
    #endregion
}

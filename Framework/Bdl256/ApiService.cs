using System;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Web;
using System.Collections.Generic;

namespace Bdl256
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private string _token;

        private string _username;
        private string _password;

        private LoginResponse _loginResponse;
        public LoginResponse LoginResponse => _loginResponse;

        #region Constructores
        public ApiService(string apiUrl)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(apiUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
            ConfigureDefaultHeaders();
        }

        // Alternativo para DI o pruebas
        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            if (_httpClient.BaseAddress == null)
                throw new InvalidOperationException("HttpClient must have BaseAddress set.");

            ConfigureDefaultHeaders();
        }

        private void ConfigureDefaultHeaders()
        {
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }
        #endregion

        #region Login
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

            var responseContent = await response.Content.ReadAsStringAsync(); // 👈 capturamos el cuerpo

            if (response.IsSuccessStatusCode)
            {
                var loginResponse = JsonConvert.DeserializeObject<TLoginResponse>(responseContent);

                if (loginResponse != null)
                {
                    _token = loginResponse.token;
                    _username = username;
                    _password = password;
                    _loginResponse = loginResponse;

                    AddAuthorizationHeaderIfNeeded();
                }

                return loginResponse;
            }

            // 👇 Esto te va a decir exactamente qué pasó
            throw new ApiException(response.StatusCode, responseContent);
        }


        private async Task<bool> LoginAsync(string username, string password)
        {
            var loginResponse = await LoginAsync<LoginResponse>(username, password);
            return loginResponse != null;
        }
        #endregion

        #region ReLogin automático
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
            _loginResponse = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
        #endregion

        #region Headers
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

            if (response.StatusCode == HttpStatusCode.Unauthorized && await TryReloginAsync())
            {
                AddAuthorizationHeaderIfNeeded();
                response = await _httpClient.GetAsync(endpoint);
            }

            if (response.IsSuccessStatusCode)
            {
                var jsonResult = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(jsonResult);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            throw new ApiException(response.StatusCode, errorContent);
        }
        #endregion

        #region GetWithQueryAsync
        public async Task<T> GetWithQueryAsync<TRequest, T>(string endpoint, TRequest queryParams)
        {
            AddAuthorizationHeaderIfNeeded();
            var query = ToQueryString(queryParams);
            var fullUrl = string.IsNullOrWhiteSpace(query) ? endpoint : $"{endpoint}?{query}";

            var response = await _httpClient.GetAsync(fullUrl);

            if (response.StatusCode == HttpStatusCode.Unauthorized && await TryReloginAsync())
            {
                AddAuthorizationHeaderIfNeeded();
                response = await _httpClient.GetAsync(fullUrl);
            }

            if (response.IsSuccessStatusCode)
            {
                var jsonResult = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(jsonResult);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            throw new ApiException(response.StatusCode, errorContent);
        }

        #endregion

        #region PostAsync
        public async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            AddAuthorizationHeaderIfNeeded();

            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(endpoint, content);

            if (response.StatusCode == HttpStatusCode.Unauthorized && await TryReloginAsync())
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

            var errorBody = await response.Content.ReadAsStringAsync();
            throw new ApiException(response.StatusCode, errorBody);
        }
        #endregion

        #region PostWithQueryAsync
        public async Task<TResponse> PostWithQueryAsync<TRequest, TResponse>(string endpoint, TRequest queryParams)
        {
            AddAuthorizationHeaderIfNeeded();

            // Convertimos el modelo en query string
            var query = ToQueryString(queryParams);
            var fullUrl = string.IsNullOrWhiteSpace(query) ? endpoint : $"{endpoint}?{query}";

            // POST con body vacío
            var content = new StringContent("", Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(fullUrl, content);

            if (response.StatusCode == HttpStatusCode.Unauthorized && await TryReloginAsync())
            {
                AddAuthorizationHeaderIfNeeded();
                response = await _httpClient.PostAsync(fullUrl, content);
            }

            if (response.IsSuccessStatusCode)
            {
                var jsonResult = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<TResponse>(jsonResult);
            }

            var errorBody = await response.Content.ReadAsStringAsync();
            throw new ApiException(response.StatusCode, errorBody);
        }
        #endregion

        #region Utils
        public TLoginResponse GetLoginResponse<TLoginResponse>()
            where TLoginResponse : LoginResponse
        {
            return _loginResponse as TLoginResponse;
        }
        #endregion

        #region ConvertToJson
        public static string ConvertToJson(object data)
        {
            string json = JsonConvert.SerializeObject(data);
            return json;
        }
        #endregion

        #region ToQueryString
        private string ToQueryString<T>(T obj)
        {
            if (obj == null) return string.Empty;

            var properties = typeof(T).GetProperties();
            var queryString = new StringBuilder();

            foreach (var prop in properties)
            {
                var value = prop.GetValue(obj);
                if (value != null)
                {
                    if (queryString.Length > 0)
                        queryString.Append("&");

                    queryString.Append(WebUtility.UrlEncode(prop.Name));
                    queryString.Append("=");
                    queryString.Append(WebUtility.UrlEncode(value.ToString()));
                }
            }
            return queryString.ToString();
        }
        #endregion
    }

    #region Modelos
    public class LoginRequest
    {
        public string username { get; set; }
        public string password { get; set; }
    }

    public class LoginResponse
    {
        public string token { get; set; }
        public string username { get; set; }
    }

    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public string ErrorMessage { get; set; }
        public ValidationErrorResponse ValidationErrors { get; set; }

        public ApiException(HttpStatusCode statusCode, string rawContent)
            : base($"API Error ({(int)statusCode} - {statusCode}): {rawContent}")
        {
            StatusCode = statusCode;

            try
            {
                var msg = JsonConvert.DeserializeObject<ApiErrorMessage>(rawContent);
                if (!string.IsNullOrWhiteSpace(msg?.message))
                    ErrorMessage = msg.message;
            }
            catch { }

            try
            {
                var validation = JsonConvert.DeserializeObject<ValidationErrorResponse>(rawContent);
                if (validation?.Count > 0)
                    ValidationErrors = validation;
            }
            catch { }
        }
    }

    public class ApiErrorMessage
    {
        public string message { get; set; }
    }

    public class ValidationErrorResponse : Dictionary<string, List<string>>
    {
        // Ejemplo: this["IdAutorizacion"] -> ["ID debe contener solo números."]
    }
    #endregion
}

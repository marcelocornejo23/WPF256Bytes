using Bdl256;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AppConsole
{
    internal class Program
    {
        //static async Task Main(string[] args)
        //{
        //    string url = "https://reqres.in/api/login";
        //    string jsonBody = "{\"email\":\"eve.holt@reqres.in\", \"password\":\"cityslicka\"}";

        //    using (var client = new HttpClient())
        //    {
        //        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

        //        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        //        Console.WriteLine("Sending POST to: " + url);
        //        Console.WriteLine("Body: " + jsonBody);

        //        var response = await client.PostAsync(url, content);

        //        Console.WriteLine("Status: " + response.StatusCode);

        //        var responseBody = await response.Content.ReadAsStringAsync();
        //        Console.WriteLine("Response body:");
        //        Console.WriteLine(responseBody);
        //        Console.ReadLine();
        //    }
        //}

        static async Task Main(string[] args)
        {
            string url = "https://qa.aceoncologia.com.ar/TestEnlaceACEDroguerias/api/v1/login";
            string jsonBody = "{\"Usuario\":\"123\", \"password\"NOB@rosarioLeproso+\"}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                Console.WriteLine("Sending POST to: " + url);
                Console.WriteLine("Body: " + jsonBody);

                var response = await client.PostAsync(url, content);

                Console.WriteLine("Status: " + response.StatusCode);

                var responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Response body:");
                Console.WriteLine(responseBody);
                Console.ReadLine();

                //string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
                //string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
                //string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
                //var apiService = new Bdl256.ApiService(ApiUrl);
                //var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);
                //var request = new AutorizacionRequest
                //{
                //    oper = 5,
                //    fcomu = "20250912",
                //};
                //string endpoint = "Autorizaciones/autorizaciones";
                //List<AutorizacionResponse> coleccion = await apiService.PostAsync<AutorizacionRequest, List<AutorizacionResponse>>(endpoint, request);

            }
        }
    }
}



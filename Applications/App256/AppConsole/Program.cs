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
            }
        }
    }
}

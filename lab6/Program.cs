using System.Net.Http;
using System.Text.Json;
using lab6.models;

var client = new HttpClient();
var request = new HttpRequestMessage
{
    Method = HttpMethod.Get,
    RequestUri = new Uri("https://api.nasa.gov/planetary/apod?api_key=DEMO_KEY"),
};

using (var response = await client.SendAsync(request))
{
    if (response.IsSuccessStatusCode)
    {
        var jsonResponse = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<ApiModel>(jsonResponse);
        
        Console.WriteLine($"Copyright: {data?.copyright}");
        Console.WriteLine($"Date: {data?.date}");
        Console.WriteLine($"Explanation: {data?.explanation}");
        Console.WriteLine($"HDURL: {data?.hdurl}");
        Console.WriteLine($"Media Type: {data?.media_type}");
        Console.WriteLine($"Service Version: {data?.service_version}");
        Console.WriteLine($"Title: {data?.title}");
        Console.WriteLine($"URL: {data?.url}");
    }
    else
    {
        Console.WriteLine($"Status Code: {response.StatusCode}");
    }
}
        
Console.ReadKey();
using System.Net.Http;

var body = "";
var client = new HttpClient();
var request = new HttpRequestMessage
{
    Method = HttpMethod.Get,
    RequestUri = new Uri("https://api.nasa.gov/planetary/apod?api_key=DEMO_KEY"),
};
using (var response = await client.SendAsync(request))
{
    response.EnsureSuccessStatusCode();
    body = await response.Content.ReadAsStringAsync();
    Console.WriteLine(body);
}
Console.ReadKey();
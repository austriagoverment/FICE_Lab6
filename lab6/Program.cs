using System;
using System.Net.Http;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using lab6.models;

var client = new HttpClient();

while (true)
{
    var request = new HttpRequestMessage
    {
        Method = HttpMethod.Get,
        RequestUri = new Uri("https://api.nasa.gov/planetary/apod?api_key=DEMO_KEY"),
    };

    Console.WriteLine("1. Вибрати фото за конкретну дату (формат: YYYY-MM-DD)");
    Console.WriteLine("2. Вибрати фото за діапазон дат (формат: YYYY-MM-DD)");
    Console.WriteLine("3. Вибрати випадкове фото");
    Console.WriteLine("0. Вихід");

    var choice = Console.ReadLine();
    if (choice == "0")
    {
        break;
    }
    else if (choice == "1")
    {
        Console.WriteLine("Введіть дату (формат: YYYY-MM-DD):");
        var date = Console.ReadLine();
        request.RequestUri = new Uri($"https://api.nasa.gov/planetary/apod?api_key=DEMO_KEY&date={date}");
    }
    else if (choice == "2")
    {
        Console.WriteLine("Введіть початкову дату (формат: YYYY-MM-DD):");
        var startDate = Console.ReadLine();
        Console.WriteLine("Введіть кінцеву дату (формат: YYYY-MM-DD):");
        var endDate = Console.ReadLine();
        request.RequestUri = new Uri($"https://api.nasa.gov/planetary/apod?api_key=DEMO_KEY&start_date={startDate}&end_date={endDate}");
    }
    else if (choice == "3")
    {
        request.RequestUri = new Uri("https://api.nasa.gov/planetary/apod?api_key=DEMO_KEY&count=3");
    }
    else
    {
        Console.WriteLine("Невірний вибір");
        continue;
    }

    using (var response = await client.SendAsync(request))
    {
        if (response.IsSuccessStatusCode)
        {
            var jsonResponse = await response.Content.ReadAsStringAsync();

            if (choice == "1")
            {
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
                var dataList = JsonSerializer.Deserialize<List<ApiModel>>(jsonResponse);

                if (dataList != null)
                {
                    var processedList = dataList
                        .Where(x => x.media_type == "image")
                        .OrderByDescending(x => x.date)
                        .ToList();

                    foreach (var item in processedList)
                    {
                        Console.WriteLine($"\nDate: {item.date}");
                        Console.WriteLine($"Title: {item.title}");
                        Console.WriteLine($"URL: {item.url}");
                    }
                }
            }
        }
        else
        {
            Console.WriteLine($"Status Code: {response.StatusCode}");
        }
    }
    
    Console.ReadKey();
}
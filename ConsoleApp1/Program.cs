using System.Text.Json;
using ConsoleApp1;

HttpClient client = new();

client.BaseAddress = new Uri("https://swapi.py4e.com/api/");
int i = 1;
HttpResponseMessage result = client.GetAsync($"people/{i}/").Result;

string json = result.Content.ReadAsStringAsync().Result;

JsonSerializerOptions options = new()
{
  PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower  
};

People frank = JsonSerializer.Deserialize<People>(json);

Console.WriteLine(frank.mass);

Console.ReadLine();

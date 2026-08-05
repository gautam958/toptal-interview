using System.Net.Http;
using System.Text;
using System.Text.Json;
namespace toptal_interview;

public static class ApiCall
{
    public static async Task GetApiData(string url)
    {
        using var client = new HttpClient();
        var response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadAsStringAsync();
            File.WriteAllText("response1.json", data);
            Console.WriteLine("API data saved to response1.json");
        }
        else
        {
            Console.WriteLine($"Error: {response.StatusCode}");
        }
    }
    public static async Task PostUser(string url)
    {
        using var client = new HttpClient();
        var user = new
        {
            name = "Gautam Kumar",
            avatar = "gautam958@gmail.com"
        };
        var json = JsonSerializer.Serialize(user);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync(url, content);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("User created successfully");
        }
        else
        {
            Console.WriteLine($"Error: {response.StatusCode}");
        }
    }
}

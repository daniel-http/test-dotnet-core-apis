using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Logic.External;

public class CatFacts : ICatFact
{
    private static readonly HttpClient _httpClient = new(){ BaseAddress = new Uri("https://meowfacts.herokuapp.com/") };

    public async Task<string[]> GetRandomFact()
    {
        var response = await _httpClient.GetAsync("");
        response.EnsureSuccessStatusCode();
        var catFactResponse = await response.Content.ReadFromJsonAsync<CatFact>();

        return catFactResponse?.Data ?? [];
    }
}

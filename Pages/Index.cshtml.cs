using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace API.Pages;

public class IndexModel : PageModel
{
    // Esse campo vai guardar a instância do HttpClient
    private readonly HttpClient _http;
    // Um constructo da classe 
    public IndexModel (IHttpClientFactory factory)
    {
        _http = factory.CreateClient();
    }
    //Propriedade que armazena a lista de posts retornado pela API
    public Post? Post { get; set; }

    
    public class Resposta
    {
        public Post data { get; set; } = new();
    }

    public async Task OnGetAsync()
    {
        //Variavel que armazena a resposta da API
        var json = await _http.GetStringAsync("https://api.jikan.moe/v4/anime/49387");
        //mostra o que está vindo da API
        Console.WriteLine(json);
        //converte o json em uma lista
        var resposta = JsonSerializer.Deserialize<Resposta>(json) ?? new();
        Post = resposta.data;

    }
}

public class Post
{
    public int mal_id { get; set; }
    public string url { get; set; } = "";
    public string title { get; set; } = "";
}


/* 
using System.Text.Json;

using (HttpClient cliente = new HttpClient())
{
    try
    {
        string resposta = await cliente.GetStringAsync("https://api.jikan.moe/v4/anime/49387");
        using (JsonDocument jsonDoc = JsonDocument.Parse(resposta))
        {
            JsonElement root = jsonDoc.RootElement;
            string titulo = root.GetProperty("data").GetProperty("title").GetString();
            Console.WriteLine($"Titulo do anime: {titulo}");
        }
    }
    catch  (Exception ex)
    {
        Console.WriteLine($"Wifi caui {ex.Message}");
    }
}
*/

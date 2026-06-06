using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace API.Pages;

public class IndexModel : PageModel
{
    public string MensagemBoasVindas { get; private set; }
    public string DataHoraServidor { get; private set; }
    public void OnGet()
    {
        MensagemBoasVindas = "Bem-vindo à minha aplicação ASP.NET Core!";
        DataHoraServidor = $"A data e hora atual do servidor é: {DateTime.Now}";    
    }
}

# 📡 API — Consumo de API com ASP.NET Core

Projeto de estudo desenvolvido durante o curso da Alura, com o objetivo de aprender a consumir APIs externas usando **ASP.NET Core Razor Pages** e **HttpClient**.

---

## 🚀 O que o projeto faz

Faz uma requisição à [API pública do Jikan](https://jikan.moe/) (dados do MyAnimeList) e exibe informações de um anime na página principal, como ID, título e URL.

---

## 🛠️ Tecnologias utilizadas

- [.NET 10](https://dotnet.microsoft.com/)
- ASP.NET Core Razor Pages
- HttpClient / IHttpClientFactory
- System.Text.Json
- [Jikan API v4](https://docs.api.jikan.moe/)

---

## 📁 Estrutura do projeto

```
API/
├── Pages/
│   ├── Index.cshtml        # Página principal (view)
│   └── Index.cshtml.cs     # Lógica da página (controller)
├── wwwroot/                # Arquivos estáticos
├── Api.cs                  # Modelos de Api
├── Program.cs              # Configuração da aplicação
├── API.csproj              # Arquivo de projeto .NET
├── appsettings.json        # Configurações gerais
└── appsettings.Development.json  # Configurações de desenvolvimento
```

---

## ▶️ Como rodar

**Pré-requisitos:** ter o [.NET 10 SDK](https://dotnet.microsoft.com/download) instalado.

```bash
# Clone o repositório
git clone https://github.com/BruNo9861/API.git
cd API

# Rode o projeto
dotnet run
```

Acesse no navegador: `https://localhost:5001`

---

## 📖 O que aprendi

- Como registrar e usar `IHttpClientFactory` para fazer requisições HTTP
- Como desserializar JSON com `System.Text.Json`
- Como estruturar uma aplicação com Razor Pages
- Boas práticas com `.gitignore` para não subir `bin/` e `obj/` ao repositório

---

## 📄 Licença

Projeto de uso educacional, sem licença definida.

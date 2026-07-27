# 🎮 GameFinder

GameFinder é uma aplicação web desenvolvida utilizando **ASP.NET Core MVC** que consome a API da RAWG para buscar informações sobre jogos.

O projeto foi desenvolvido com o objetivo de praticar consumo de APIs REST, arquitetura MVC, desserialização de JSON e desenvolvimento de interfaces web utilizando Razor e CSS.

## 📌 Funcionalidades

- Pesquisa de jogos através da RAWG API
- Exibição de resultados em cards
- Página de detalhes de cada jogo
- Visualização de informações como:
  - Imagem
  - Avaliação
  - Data de lançamento
  - Descrição
  - Gêneros
  - Plataformas disponíveis

## 🚀 Tecnologias utilizadas

- C#
- ASP.NET Core MVC
- Razor Views
- HTML5
- CSS3
- Bootstrap
- HttpClient
- System.Text.Json
- RAWG API

## 🔎 Como funciona

A aplicação realiza requisições HTTP para a RAWG API utilizando `HttpClient`.

Os dados retornados em formato JSON são convertidos em objetos C# através da desserialização utilizando `System.Text.Json`.

O projeto utiliza a arquitetura MVC:

- **Model:** representa as entidades e estruturas dos dados dos jogos.
- **View:** responsável pela interface e apresentação das informações.
- **Controller:** recebe as requisições e controla o fluxo da aplicação.
- **Service:** responsável pela comunicação com a API externa.

## ⚙️ Como executar o projeto

### 1. Clone o repositório

```bash
git clone URL_DO_REPOSITORIO
```

### 2. Configure a API Key da RAWG

Crie ou edite o arquivo appsettings.json e adicione sua chave da RAWG API:

{
"RawgApiKey": "SUA_CHAVE_AQUI"
}

A chave pode ser obtida através do cadastro na RAWG API.

### 3. Execute o projeto

Abra o projeto no Visual Studio ou VS Code e execute a aplicação.

🔮 Próximas melhorias
Sistema de favoritos
Persistência de dados utilizando Entity Framework Core
Autenticação de usuários
Melhorias na responsividade
Possível separação entre API e Front-end

👨‍💻 Autor

João Pedro

Projeto desenvolvido para estudos e aprimoramento em desenvolvimento web utilizando o ecossistema .NET.

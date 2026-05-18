🛒 Catálogo Mercado API
API REST desenvolvida em .NET 8 para gerenciamento de produtos e categorias, com autenticação JWT, refresh token, paginação, rate limiting, health check e deploy em produção com Docker.
🔗 API em produção: https://catalogo-api-xpsn.onrender.com/swagger/index.html

🚀 Tecnologias

.NET 8 / ASP.NET Core Web API
Entity Framework Core + PostgreSQL
ASP.NET Core Identity
JWT Bearer Authentication + Refresh Token
AutoMapper
Serilog (Console + File)
Swagger / OpenAPI
Docker
xUnit, Moq e FluentAssertions


✅ Funcionalidades

Cadastro, listagem, edição e remoção de produtos e categorias
Registro e login de usuários com geração de access token e refresh token
Paginação com filtro de busca nos endpoints de listagem
Versionamento de API (v1)
Proteção de rotas com autenticação JWT
Rate limiting global e proteção especial no endpoint de login
Health check para monitoramento da API e do banco
Migrações automáticas do banco na inicialização


🏗️ Arquitetura
O projeto segue os princípios da Clean Architecture, separando responsabilidades em camadas independentes:
CatalogoApi/                          # Camada de apresentação (Controllers, Middlewares)
CatalogoMercado.Application/          # Serviços, DTOs e mapeamentos
CatalogoMercado.Domain/               # Entidades, regras de negócio e interfaces
CatalogoMercado.Infrastructure/       # Contexto EF, repositórios e migrations
CatalogoMercado.CrossCutting/         # Injeção de dependência e configurações
CatalogoMercado.Application.Tests/    # Testes da camada de aplicação
CatalogoMercado.Domain.Tests/         # Testes da camada de domínio
CatalogoMercado.Integration.Tests/    # Testes de integração

⚙️ Como executar localmente
Pré-requisitos

.NET SDK 8
PostgreSQL
Docker (opcional)

1. Clonar o repositório
bashgit clone https://github.com/matheusarrasca/CatalogoMercado.git
cd CatalogoMercado
2. Configurar o appsettings.Development.json
Crie o arquivo CatalogoApi/appsettings.Development.json com suas credenciais locais:
json{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=catalogoprodutos;Username=postgres;Password=sua_senha"
  },
  "Jwt": {
    "Key": "uma-chave-secreta-com-tamanho-seguro",
    "Issuer": "CatalogoMercado",
    "Audience": "CatalogoMercadoClients",
    "ExpiryMinutes": "60",
    "RefreshTokenExpiryDays": "7"
  }
}
3. Rodar a aplicação
bashdotnet restore
dotnet run --project CatalogoApi
Acesse o Swagger em: https://localhost:{porta}/swagger
4. Executar com Docker
bashdocker build -t catalogo-api .
docker run -p 8080:8080 catalogo-api
Acesse em: http://localhost:8080/swagger
5. Executar os testes
bashdotnet test

📡 Endpoints
Autenticação
MétodoRotaDescriçãoPOST/api/v1/Auth/registerRegistrar usuárioPOST/api/v1/Auth/loginLogin e geração de tokensPOST/api/v1/Auth/refresh-tokenRenovar access tokenPOST/api/v1/Auth/removeRemover usuário
Produtos (rotas de escrita exigem autenticação)
MétodoRotaDescriçãoGET/api/v1/ProdutoListar produtos (paginado)GET/api/v1/Produto/{id}Buscar produto por IDPOST/api/v1/ProdutoCriar produto 🔒PUT/api/v1/Produto?id={id}Atualizar produto 🔒DELETE/api/v1/Produto/{id}Remover produto 🔒
Categorias (rotas de escrita exigem autenticação)
MétodoRotaDescriçãoGET/api/v1/CategoriaListar categorias (paginado)GET/api/v1/Categoria/{id}Buscar categoria por IDPOST/api/v1/CategoriaCriar categoria 🔒PUT/api/v1/Categoria?id={id}Atualizar categoria 🔒DELETE/api/v1/Categoria/{id}Remover categoria 🔒
Health Check
MétodoRotaDescriçãoGET/healthStatus da API e do banco

📄 Exemplos de uso
Registro de usuário
jsonPOST /api/v1/Auth/register
{
  "email": "usuario@email.com",
  "password": "12345678",
  "confirmPassword": "12345678"
}
Login
jsonPOST /api/v1/Auth/login
{
  "email": "usuario@email.com",
  "password": "12345678"
}
Resposta:
json{
  "accessToken": "eyJhbGci...",
  "refreshToken": "abc123...",
  "expiresAt": "2026-05-18T12:00:00Z"
}
Criar produto
jsonPOST /api/v1/Produto
Authorization: Bearer {seu_token}

{
  "nome": "Notebook Gamer",
  "descricao": "Notebook com 16GB RAM e SSD 512GB",
  "preco": 4999.90,
  "imagemUrl": "https://exemplo.com/imagens/notebook.jpg",
  "estoque": 12,
  "categoriaId": 1
}
Paginação e busca
GET /api/v1/Produto?page=1&pageSize=10&search=notebook
GET /api/v1/Categoria?page=1&pageSize=10&search=eletronicos

pageSize mínimo: 1 | máximo: 50


🔐 Autorização
Rotas de criação, edição e exclusão exigem token JWT no header:
Authorization: Bearer {seu_token}

📊 Logs e Observabilidade
A aplicação utiliza Serilog para logging em:

Console
Arquivos em logs/log-{data}.txt

Endpoint de saúde disponível em /health, monitorando a API e a conexão com o PostgreSQL.

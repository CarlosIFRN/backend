# PetShop Manager

Projeto acadêmico (IFRN) para gerenciamento de animais atendidos por um pet shop, com CRUD de
animais/tutores/endereço, autenticação via JWT e preenchimento automático de endereço pela API
ViaCEP.

## Stack

- **Backend**: ASP.NET Core Web API (.NET 8) + Entity Framework Core
- **Frontend**: Angular (standalone components)
- **Banco de dados**: SQL Server
- **Autenticação**: JWT (login obrigatório para todas as telas, exceto `/login`)

## Estrutura do projeto

```
managepet/
├── backend/
│   ├── PetShop.Api/            # Controllers, Program.cs, configuração JWT
│   ├── PetShop.Domain/         # Entidades (Animal, Tutor, Endereco, Usuario)
│   ├── PetShop.Infrastructure/ # DbContext, Migrations
│   └── PetShop.Api.Tests/
├── frontend/
│   └── src/app/
│       ├── core/auth/          # AuthService, interceptor JWT, auth guard
│       ├── core/cep/           # ViaCepService
│       ├── features/login/
│       ├── features/animais/   # listagem e formulário
│       └── shared/
├── database/
│   └── schema.sql              # script de criação das tabelas
└── SPEC.md                     # especificação técnica completa
```

## Como rodar

### Backend

```bash
cd backend
dotnet restore
dotnet ef database update --project PetShop.Infrastructure --startup-project PetShop.Api
dotnet run --project PetShop.Api
```

A API sobe em `https://localhost:7177`. A connection string do SQL Server está em
`backend/PetShop.Api/appsettings.json` (`ConnectionStrings:PetShopDb`) — ajuste conforme sua
instância local.

### Frontend

```bash
cd frontend
npm install
npm start
```

A aplicação Angular sobe em `http://localhost:4200` e consome a API em `https://localhost:7177/api`
(configurado em `frontend/src/environments/environment.development.ts`).

## Credenciais de acesso (seed)

O cadastro de usuários não faz parte do escopo do sistema — o(s) usuário(s) de login já vem(êm)
pré-cadastrado(s) via seed do Entity Framework (`PetShopDbContext`), com a senha armazenada como
hash BCrypt no banco.

| Usuário | E-mail | Senha |
|---|---|---|
| admin | admin@petshop.com | Admin@123 |

> Projeto acadêmico, sem dados reais — credenciais expostas neste README apenas para fins de
> avaliação/demonstração pelo professor.

## Funcionalidades

- Login com JWT; rotas protegidas por guard no frontend e `[Authorize]` no backend
- CRUD completo de Animais (com Tutor e Endereço vinculados)
- Preenchimento automático de endereço via ViaCEP a partir do CEP informado
- Upload de foto do animal

Mais detalhes de modelo de dados, contrato de API e fluxo de autenticação em [SPEC.md](SPEC.md).

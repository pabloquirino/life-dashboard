# Life Dashboard

Visão do produto, arquitetura, modelo de dados e roteiro: @README.md

## Como trabalhar
- Responda em português.
- O dono do projeto está aprendendo: explique as decisões de forma breve.
- Faça uma etapa pequena do roteiro por vez. Apresente o plano antes de codar.
- Mantenha simples. Não crie camadas, abstrações ou dependências sem perguntar.
- Ao concluir uma etapa, rode os testes e atualize o roteiro no README.

## Convenções
- Código (classes, variáveis, tabelas) em inglês; textos da interface em português.
- Vue com `<script setup lang="ts">`.
- Quasar para componentes; Tailwind (prefixo `tw:`) só para ajustes de layout.
- Minimal APIs agrupadas em `Features/`.
- Toda mudança no banco gera uma migration.
- Regra de negócio nova vem com teste xUnit.

## Segurança
- Nunca versionar `.env`, chaves ou dados pessoais.
- A chave da API fica só no back-end.
- Portas do Docker publicadas apenas em `127.0.0.1`.

## Comandos
Rodar a partir da raiz do repositório:

- Compilar tudo: `dotnet build`
- Rodar a API: `dotnet run --project backend/LifeDashboard.Api` (abre em http://localhost:5265; teste em `/health`)
- Rodar os testes: `dotnet test`
- Front (dentro de `frontend/`): `npm install` na primeira vez, `npm run dev` para rodar (http://127.0.0.1:5173, com a API rodando junto) e `npm run build` para gerar e checar os tipos.
- Em desenvolvimento, o Vite repassa `/api/*` para a API removendo o prefixo (`/api/health` → `/health`).
- Tudo no Docker: `docker compose up --build` → http://127.0.0.1:8080 (o nginx repassa `/api/*` da mesma forma). Parar: `docker compose down` (os dados ficam no volume `db-data`; `down -v` apaga o banco).
- Só o banco no Docker (para rodar a API com `dotnet run`): `docker compose up -d db` → Postgres em `127.0.0.1:5432`.
- Primeira vez com `dotnet run`: `dotnet tool restore` e configurar a conexão no user-secrets (fora do repositório), com a senha do `.env`:
  `dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=lifedashboard;Username=lifedashboard;Password=<senha>" --project backend/LifeDashboard.Api`
- Criar migration: `dotnet ef migrations add <Nome> --project backend/LifeDashboard.Api --output-dir Data/Migrations`
- As migrations são aplicadas automaticamente quando a API sobe (exceto no ambiente `Testing`, usado pelos testes).

## Git
- Toda implementação em uma branch nova a partir de `develop` (ex.: `feature/backend-base`), com PR para `develop`.
- Nunca commitar direto em `main` ou `develop`. O dono decide quando mesclar na `main`.
- Mensagens de commit e PR descrevem a mudança, sem citar o número da etapa.

# Life Dashboard

Aplicação pessoal para definir metas de 3 a 6 meses em diferentes áreas da vida, dividi-las em tarefas pequenas, marcar o que foi feito e receber insights com IA.

> **Status:** em desenvolvimento. Veja o [roteiro](#roteiro).

## Conceito

Dividir para conquistar:

**Meta (3–6 meses) → Marcos mensais → Tarefas recorrentes → Check do dia**

Exemplo: a meta é ganhar 5 kg em 6 meses. As tarefas são bater a proteína e o carboidrato do dia e treinar 4x por semana. O peso é registrado periodicamente para medir o resultado.

## Áreas

| Área | Exemplo de meta | Exemplo de tarefa |
|---|---|---|
| Treino | Aumentar a carga no supino | Ir à academia (4x/semana) |
| Dieta | Ganhar 5 kg | Proteína do dia (g) |
| Estudo | Concluir um curso | Estudar 1h |
| Finanças | Guardar um valor | Registrar gastos |
| Sono | Dormir 8h por noite | Deitar até 23h |
| Projetos (personalizável) | Publicar um app | Avançar 1 tarefa do projeto |

A sexta área vem como **Projetos**, mas o nome e o ícone poderão ser trocados (ex.: Leitura, Idiomas, Carreira).

O tipo (check ou numérica) pertence à **tarefa**, não à área. Qualquer área pode misturar os dois: em Treino, "Ir à academia" é check e "Minutos de cardio" é numérica.

## Funcionalidades

### Visão geral (tela inicial)
- Tarefas de hoje de todas as áreas, com check
- Progresso de cada meta ativa
- Sequência de dias cumpridos
- Botão de insights

### Telas das áreas
Menu lateral com as seis áreas. Todas usam **o mesmo componente de tela**, com:
- Meta e marcos mensais
- Tarefas e frequência
- Histórico e gráfico de evolução
- Botão de insights da área

### Insights com IA
- Períodos: semana, mês, trimestre ou meta inteira
- Escopo: uma área ou todas
- Resposta: como foi, o que manter, o que melhorar e dicas

## Regras de negócio
- Cada meta pertence a uma área e dura de 3 a 6 meses.
- No início, há no máximo uma meta ativa por área. Uma meta é ativa até a data final (inclusive).
- A sexta área só pode ser renomeada quando não houver meta ativa nela.
- Metas antigas mantêm no histórico o nome que a área tinha quando foram criadas.
- Frequência da tarefa: diária, dias específicos ou X vezes por semana.
- Tipo da tarefa: **check** (feito ou não) ou **numérica** (concluída ao atingir o alvo).
- A semana vai de segunda a domingo.
- Adesão = tarefas concluídas ÷ tarefas previstas no período.
- Dias futuros não contam na adesão.

## Tecnologias

| Parte | Tecnologia |
|---|---|
| Front-end | Vue 3 (Composition API), TypeScript, Quasar, Tailwind CSS |
| Back-end | .NET 10, ASP.NET Core Minimal APIs, Entity Framework Core |
| Banco de dados | PostgreSQL 18 |
| IA | API do Claude (SDK oficial para C#) |
| Testes | xUnit; Cypress em etapa posterior |
| Ambiente | Docker e Docker Compose |

**Quasar + Tailwind:** o Quasar cuida dos componentes e o Tailwind, de ajustes de layout. Usar prefixo no Tailwind (`tw:`) e conferir o reset de estilos (preflight) para evitar conflitos.

## Arquitetura

Simples: um front-end, uma API e um banco.

```
Navegador → Vue/Quasar → API .NET → PostgreSQL
                             └────→ API do Claude (só nos insights)
```

```
life-dashboard/
├── frontend/
│   └── src/
│       ├── pages/          # VisaoGeral, Area
│       ├── components/
│       ├── services/       # chamadas à API
│       └── router/
├── backend/
│   └── LifeDashboard.Api/
│       ├── Features/       # Goals, Tasks, Dashboard, Insights
│       ├── Data/           # DbContext e migrations
│       └── Program.cs
├── tests/
│   └── LifeDashboard.Tests/
├── docker-compose.yml
├── .env.example
├── CLAUDE.md
└── README.md
```

Decisões:
- Um único projeto de API, organizado por funcionalidade.
- EF Core usado direto, sem camada de repositório, CQRS ou microsserviços.
- Regras de cálculo (adesão, sequência) em classes puras, fáceis de testar.

## Modelo de dados

| Entidade | Campos principais |
|---|---|
| `Goal` | área, nome da área na criação, título, data inicial, data final, valor inicial, valor alvo, unidade |
| `Milestone` | meta, mês, descrição, concluído |
| `TaskItem` | meta, título, tipo, frequência, alvo, unidade, ativa |
| `TaskLog` | tarefa, data, concluída, valor (um por tarefa e data) |
| `Measurement` | meta, data, valor (ex.: peso, saldo guardado) |
| `Insight` | área (opcional), período, texto, data de geração |
| `AreaSetting` | área, nome exibido, ícone |

As áreas são um `enum` no código; a sexta se chama `Custom`. O nome e o ícone exibidos ficam em `AreaSetting`, e a sexta começa como "Projetos". Os insights usam o nome escolhido.

## Como os insights funcionam

1. A API calcula os números do período (adesão, sequência, evolução e comparação com o período anterior).
2. Envia à IA apenas esse resumo, com os títulos das metas e tarefas.
3. Salva a resposta, para não pagar de novo ao reabrir.

- A chamada à IA é feita **somente pelo back-end** e somente quando o botão é clicado.
- Sem chave de API, o app funciona normalmente e mostra apenas os números.
- O modelo é configurável por variável de ambiente.
- A API do Claude é paga por uso, separada da assinatura do Claude.

## Uso por outras pessoas

Cada pessoa baixa o projeto do GitHub e roda a própria cópia, com banco e metas próprios. Por isso não há login.

- Cada um usa a própria chave de API.
- O arquivo `.env` **nunca** vai para o Git; o repositório traz só o `.env.example`.
- Nenhum dado pessoal ou meta de exemplo real é versionado.
- Como não há login, o app deve ficar acessível só no próprio computador (`127.0.0.1`). Não publicar na internet.

Variáveis do `.env.example`:

```
POSTGRES_DB=lifedashboard
POSTGRES_USER=lifedashboard
POSTGRES_PASSWORD=troque-esta-senha
ANTHROPIC_API_KEY=
ANTHROPIC_MODEL=claude-sonnet-5-5
```

## Como rodar

Requisito: Docker com Docker Compose.

```bash
git clone https://github.com/pabloquirino/life-dashboard.git
cd life-dashboard
cp .env.example .env   # depois, troque a POSTGRES_PASSWORD no .env
docker compose up --build
```

Abra http://127.0.0.1:8080. Para parar: `docker compose down` (os dados do banco são mantidos).

## Fluxo de trabalho (Git)

Repositório: https://github.com/pabloquirino/life-dashboard

- `main`: versão estável. Só recebe merge de `develop`, e **o dono do projeto decide quando**.
- `develop`: integração do que está pronto.
- Toda implementação é feita em uma **branch separada criada a partir de `develop`** (ex.: `feature/estrutura-inicial`) e volta para `develop` por pull request.
- Nada é commitado direto em `main` ou `develop`.

## Roteiro

- [x] **1. Base:** estrutura, Docker Compose, `.gitignore`, API e front conversando
  - [x] 1a. Estrutura: repositório, `.gitignore`, `.env.example` e pastas
  - [x] 1b. Back-end: solution, API com `/health` e projeto de testes xUnit
  - [x] 1c. Front-end: Vue + Quasar + Tailwind chamando o `/health`
  - [x] 1d. Docker: Compose com Postgres, API e front (portas em `127.0.0.1`)
- [ ] **2. Metas e tarefas:** cadastro completo em uma área
  - [x] 2a. Banco: EF Core com Postgres, `Goal` e `TaskItem`, primeira migration
  - [ ] 2b. API de metas: cadastro com as regras de duração e de meta ativa
  - [ ] 2c. API de tarefas: cadastro com tipo e frequência
  - [ ] 2d. Tela da área: rotas e formulários de meta e tarefas
- [ ] **3. Check diário:** registro e visão geral
- [ ] **4. Demais áreas:** marcos, medições e gráficos
- [ ] **5. Personalização:** trocar nome e ícone da sexta área
- [ ] **6. Insights:** cálculos e integração com a IA
- [ ] **7. Publicação:** Cypress nos fluxos principais, instruções de instalação e licença

## Testes
- **xUnit:** frequência, adesão, sequência e montagem do resumo para a IA. Os testes não chamam a API real.
- **Cypress (Etapa 7):** criar meta, marcar tarefa e gerar insight (com resposta simulada).

## Fora do escopo por enquanto
Login, vários usuários na mesma instalação, aplicativo móvel, notificações e integração com relógios ou bancos.

## Licença

[MIT](LICENSE)

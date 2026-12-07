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
Preencher na Etapa 1 (rodar, testar, criar migration).

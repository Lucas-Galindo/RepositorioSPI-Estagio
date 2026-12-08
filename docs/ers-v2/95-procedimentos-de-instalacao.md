# 4. PROCEDIMENTOS DE INSTALAÇÃO

<!-- ERS v1.4, p. 51 a 52. Fase 2, Resto: reescrita com base no código e nos scripts do repositório (global.json/csproj, package.json, database/, run-dev.ps1). Segredos e endereços de repositório não são registrados aqui. -->

Esta seção descreve o passo a passo para instalar e executar o SPI – Sistema para Professoras Independentes em um ambiente local (desktop), utilizado para fins de desenvolvimento, teste e avaliação do sistema. O SPI é uma aplicação web composta por um backend desenvolvido em C# (ASP.NET Core Web API), um frontend em Next.js com React e um banco de dados MySQL, sendo acessado por meio de um navegador. <!-- código: SPI.Api (net10.0); frontend/package.json (next 16, react 19). A v1.4 citava "React.js" -->

## 4.1 Requisitos de Software

- .NET SDK (versão 10.0) <!-- SPI.Api.csproj: net10.0. A v1.4 pedia 8.0 ou superior -->
- Node.js (versão LTS) e npm <!-- [A CONFIRMAR: versão mínima do Node.js; o projeto não declara "engines" e foi validado com a v24; a v1.4 dizia LTS 18 ou superior] -->
- MySQL Server (versão 8.0 ou superior) <!-- [A CONFIRMAR: versão do MySQL usada nos testes; o script de backup usa mysqldump] -->
- MySQL Workbench (opcional, para administração visual do banco)
- Git
- IDE: Visual Studio 2022 ou Visual Studio Code <!-- [A CONFIRMAR: o .NET 10 exige versão mais recente do Visual Studio; manter a IDE conforme a equipe] -->
- Navegador atualizado: Google Chrome, Microsoft Edge ou Mozilla Firefox

## 4.2 Instalação e configuração do banco de dados

- Instalar o MySQL Server e definir um usuário e senha de acesso.
- Criar o schema do banco de dados e as tabelas executando, **em ordem numérica**, os scripts da pasta `database/` do repositório: `01_criacao_schema.sql` (cria o schema `spi_db`), `02_criacao_tabelas.sql` e os demais, até `29_email_login_unico_cadastro_atomico.sql`. O sistema não usa migrations do Entity Framework: a estrutura vem desses scripts. <!-- database/01 a 29; spec 080 (script 29) -->
- Conferir se todas as tabelas (Professor, Alunos, Materias, Turma, Aula, Pagamento, Lembrete, etc.) foram criadas corretamente, conforme o Diagrama Entidade-Relacionamento (seção 3.2).
- Opcional: configurar o backup semanal automático do banco com `database/backup/registrar-tarefa-agendada.ps1` (usa `mysqldump` e guarda os 8 backups mais recentes). <!-- spec 050; database/backup/README.md -->

## 4.3 Configuração e execução do Backend (API)

- Clonar o repositório do projeto: git clone [A CONFIRMAR: endereço do repositório; o original deixava "[URL do repositório]" em branco].
- Abrir a pasta do backend na IDE (projeto `src/SPI.Api`).
- Configurar a string de conexão com o banco de dados (`ConnectionStrings:SpiDb`) fora do código: pelo .NET User Secrets ou por variável de ambiente (`ConnectionStrings__SpiDb`). A senha não deve ser gravada no `appsettings.json`. <!-- código; segredos em User Secrets / variáveis de ambiente -->
- Configurar também, da mesma forma, a chave de assinatura do token (`Jwt:Key`), a conta de e-mail de envio (`Smtp:Email` e `Smtp:Senha`, para o Gmail SMTP) e as credenciais do Administrador inicial (`AdminSeed:Email` e `AdminSeed:Senha`). <!-- spec 049, 087; AdminSeeder.cs -->
- Restaurar as dependências e executar a API: `dotnet restore` e `dotnet run` (projeto SPI.Api). Em desenvolvimento a API fica em `http://localhost:5217` e `https://localhost:7002`. <!-- launchSettings.json. A v1.4 citava "dotnet ef database update", que não se aplica: não há migrations -->
- Em desenvolvimento, todo e-mail é redirecionado ao endereço configurado em `Smtp:RedirecionarTodosPara`; sem ele, o envio é recusado. <!-- spec 060 (plan.md e quickstart.md) -->

## 4.4 Configuração e execução do Frontend (Next.js)

- Acessar a pasta `frontend` do projeto.
- Instalar as dependências: `npm install`.
- Copiar `.env.local.example` para `.env.local` e definir `NEXT_PUBLIC_API_URL` com o endereço do backend, sem barra no final. <!-- frontend/.env.local.example; client.ts -->
- Executar a aplicação em modo desenvolvimento: `npm run dev` (ou, para produção, `npm run build` e `npm start`). <!-- package.json -->
- Acessar o sistema pelo navegador em http://localhost:[porta] (no `run-dev.ps1` o frontend usa a porta 3000). <!-- run-dev.ps1 -->
- Atalho de desenvolvimento no Windows: `run-dev.ps1`, na raiz do repositório, sobe backend e frontend, cada um em sua janela. <!-- run-dev.ps1 -->

## 4.5 Primeiro acesso

- O Administrador é criado automaticamente na primeira execução da API, com o e-mail e a senha configurados em `AdminSeed`. <!-- AdminSeeder.cs -->
- Na tela de login, informar o e-mail e a senha do Administrador; o sistema leva à tela de cadastro da professora, onde o Administrador cadastra a professora responsável (Estória 1). <!-- spec 002, 043, 044 -->
- Depois, a professora entra com o e-mail e a senha cadastrados e é levada ao Dashboard (Estória 7). O acesso do aluno ainda não está disponível.

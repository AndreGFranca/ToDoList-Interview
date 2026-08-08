ToDo List API

Backend desenvolvido em .NET 6.0 para gerenciamento de tarefas (To-Do List), com suporte a autenticação por API Key e importação de tarefas em massa através de arquivos Excel.

Tecnologias
.NET 6.0 / C#
ASP.NET Core Web API
CQRS + MediatR para separação entre comandos e consultas
Entity Framework Core para acesso aos dados
DAPPER para leitura e manipulação dos dados
SQL Server como banco de dados
SqlBulkCopy para inserções de grandes volumes de dados
RabbitMQ para processamento assíncrono das importações
Docker / Docker Compose para execução e configuração dos serviços
Arquitetura

A aplicação utiliza uma arquitetura em camadas, separando responsabilidades entre:

API — exposição dos endpoints HTTP
Application — regras de aplicação, CQRS, Commands, Queries e Handlers
Domain — entidades e regras de domínio
Infrastructure — persistência, RabbitMQ, Redis, armazenamento de arquivos, integrações e scripts SQL
Worker — processamento assíncrono das importações em massa

Como executar
Pré-requisito
Docker

Todas as configurações e variáveis de ambiente necessárias já estão definidas no projeto.

No Visual Studio:

Selecione docker-compose como projeto de inicialização.
Execute a aplicação (F5 ou Ctrl + F5).
O Docker Compose iniciará automaticamente os containers necessários.
Após a inicialização deverá executar no banco de dados criado 'ToDoList' os scripts dentro da pasat Infrastructure/Persistence/Scripts, na ordem ascendente.

Autenticação

Para utilizar os endpoints de ToDo, primeiro é necessário criar uma Company através do endpoint de criação de empresa.

A resposta do endpoint retorna uma API Key, que deverá ser enviada nas requisições seguintes através do header:

X-API-Key: sua-api-key

A API Key é utilizada para identificar a empresa responsável pela requisição e garantir que os dados sejam associados à empresa correta.

Importação em massa

O endpoint de importação recebe um arquivo .xlsx contendo as tarefas.

Dessa forma, o processamento pesado é desacoplado da API e pode ser executado de maneira assíncrona, permitindo maior desempenho e escalabilidade para grandes volumes de dados.

O Excel possui apenas 2 Colunas e durante a leitura ignora a primeira linha
As colunas são:

Title e Description
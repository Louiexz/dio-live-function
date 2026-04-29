# Aprendendo Azure Functions

## Resumo

### 1. Descrição
### 2. Requesitos
### 3. Estrutura
### 4. Como utilizar
### 5. Aprendizado

## Descrição

Projeto criado para o Bootcamp da Dio:

Microsoft - GitHub Copilot e Azure Serverless na Prática

https://web.dio.me/track/github-copilot-azure-serverless-pratica

No laboratorio "Trabalhando aplicacoes serverless na azure"

Ministrado pelo Professor:

Eduardo Souza - https://github.com/hsouzaeduardo

Com objetivo de rodar o desafio localmente.

## Requisitos

```
Necessários:
    Docker
```

## Estrutura

```
dio-live-function/
|
|-- fn-input-blob/
|
|-- fn-ler-sb/
|
|-- fn-save-sql/
|
|-- fn-simples/
|
|-- fn-tempo/
|
|--fn-intput-blob.sln
/
```

## Como utilizar

1. Digite:

```
git clone https://github.com/Louiexz/dio-live-function.git
```
2. Rode com:
```
Docker compose up -d
```
3. Acesse:
```
http://localhost:8080/
```

## Endpoints

1. Função simples para teste (Obs: Utilize "Get"):
```
http://localhost:8081/api/Function1
```
2. Criação de tarefas (Obs: Utilize "Post"):
```
http://localhost:8080/api/PostFunction
```
2.1 Exemplo de requisição :

    {
        "order":1,
        "title":"Nova tarefa"
    }

## Aprendizados

Com esse projeto aprendi na prática a implementar funções na nuvem com a Azure,
serviços estes que visam facilitar a implementação e oferecer um local completo para desenvolvimento de software.

Foram necessários conhecimentos em csharp (C#) - Dotnet, além de Docker para facilitar e garantir que o software possa ser replicado em diferentes máquinas e conhecimentos na nuvem Microsoft Azure.

# Agradecimentos

Sinta-se livre para modificar e implementar novas funcionalidades,
além de abrir issues e pull requests.

Modificado por Luiz Lima - [Louiexz](https://github.com/Louiexz)
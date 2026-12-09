# ExoApi - MySQL (Livros e Usuarios)

Projeto acadêmico de API REST em C# / ASP.NET Core Web API, usando MySQL e arquitetura em camadas.

## 1. Tecnologias
- C# e ASP.NET Core 5
- MySQL
- MySql.Data (ADO.NET)
- Swagger
- JWT (autenticação Bearer)
- BCrypt (armazenamento seguro de senhas)

> Compatibilidade: o projeto usa .NET 5, que pode ser aberto no Visual Studio 2019 atualizado (16.8 ou superior). O .NET 5 está fora de suporte oficial; para um projeto novo de produção, prefira uma versão LTS atual e Visual Studio recente.

## 2. Banco de dados
1. Instale e inicie o MySQL Server.
2. Abra MySQL Workbench ou outro cliente MySQL.
3. Execute todo o arquivo `Banco/Chapter_MySQL.sql`.
4. O script cria o banco `Chapter`, as tabelas `Livros` e `Usuarios` e dois livros de exemplo.
5. O usuário de demonstração é `email@sp.br`, senha `1234`.

A senha do usuário de demonstração começa em texto simples para manter compatibilidade com o `db.sql` enviado. No primeiro login bem-sucedido, a API substitui essa senha por um hash BCrypt. Novos usuários já são cadastrados com hash.

## 3. Configurar a conexão
Abra `appsettings.json` e altere `Pwd=SUA_SENHA` para a senha do seu MySQL. Se seu usuário não for `root`, altere também `Uid`.

Altere `Jwt:Key` para uma chave longa, aleatória e privada. Não publique credenciais reais no GitHub.

## 4. Executar no Visual Studio 2019
1. Instale o .NET 5 SDK e atualize o Visual Studio 2019 para a versão 16.8 ou superior.
2. Abra `ExoApi.csproj` (ou crie uma solução e adicione o projeto).
3. Aguarde a restauração dos pacotes NuGet.
4. Configure o MySQL e o `appsettings.json`.
5. Execute com IIS Express ou pelo botão Iniciar.
6. Abra `/swagger` no endereço local exibido pelo Visual Studio.

## 5. Endpoints

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| GET | `/api/livros` | Público | Lista livros |
| GET | `/api/livros/{id}` | Público | Consulta um livro |
| POST | `/api/livros` | JWT | Cadastra livro |
| PUT | `/api/livros/{id}` | JWT | Atualiza livro |
| DELETE | `/api/livros/{id}` | JWT | Exclui livro |
| POST | `/api/auth/registrar` | Público | Cadastra usuário |
| POST | `/api/auth/login` | Público | Faz login e retorna token |

## 6. Testar no Swagger

### Registrar usuário
`POST /api/auth/registrar`
```json
{
  "email": "aluno@exemplo.com",
  "senha": "Senha123"
}
```

### Login
`POST /api/auth/login`
```json
{
  "email": "aluno@exemplo.com",
  "senha": "Senha123"
}
```
Copie o campo `token` da resposta. No Swagger, clique em **Authorize** e informe:
`Bearer SEU_TOKEN`

Para testar também com o usuário importado do banco:
- E-mail: `email@sp.br`
- Senha: `1234`

### Cadastrar livro
`POST /api/livros`
```json
{
  "titulo": "Meu primeiro livro",
  "quantidadePaginas": 150,
  "disponivel": true
}
```

### Atualizar livro
`PUT /api/livros/1`
```json
{
  "titulo": "Livro atualizado",
  "quantidadePaginas": 180,
  "disponivel": false
}
```

### Excluir livro
`DELETE /api/livros/1`

## 7. Códigos HTTP utilizados
- `200 OK`: consulta ou login realizado.
- `201 Created`: cadastro realizado.
- `204 No Content`: atualização ou exclusão realizada.
- `400 Bad Request`: dados inválidos.
- `401 Unauthorized`: token ausente/inválido ou credenciais incorretas.
- `404 Not Found`: livro não encontrado.
- `409 Conflict`: e-mail já cadastrado.
- `500 Internal Server Error`: erro inesperado.

## 8. Organização em camadas
- `Controllers`: recebe as requisições HTTP e devolve respostas.
- `Services`: valida regras da aplicação.
- `Repositories`: executa comandos SQL e acessa os dados.
- `Data`: configura a conexão com MySQL.
- `Models`: representa os dados.
- `Middleware`: captura e padroniza erros.

## 9. Publicação no GitHub
1. Crie um repositório público chamado `ExoApi`.
2. Envie todos os arquivos do projeto, exceto arquivos locais de compilação (`bin` e `obj`).
3. Não publique senhas reais nem chaves JWT de produção.
4. Copie o link público do repositório e envie no AVA do SENAI.

## Observação acadêmica
O arquivo `db.sql` original era escrito para SQL Server (IDENTITY, BIT e GO). O arquivo `Chapter_MySQL.sql` é a conversão para MySQL (AUTO_INCREMENT, TINYINT(1) e sem GO). Foram mantidas as tabelas e os campos `Livros` e `Usuarios`.

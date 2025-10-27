Agenda API

Projeto de estudo de uma Agenda de Compromissos com backend em .NET 8 e frontend simples em HTML/JS.

Funcionalidades

Adicionar compromissos com título, descrição e data.

Marcar compromissos como concluídos sem perder os dados.

Excluir compromissos com confirmação.

Frontend simples que consome a API local.

Como rodar
Backend (.NET 8)

1. Abra a pasta AgendaApi.

2. Execute no terminal:

```bash
dotnet run
```

3. A API estará disponível em: http://localhost:PORTA/api/compromissos

Substitua PORTA pela porta exibida ao iniciar a API.

Frontend (HTML/JS)

1. Abra o arquivo index.html no navegador.

2. Certifique-se de que a variável apiUrl no script.js aponta para a porta correta da API.

 const apiUrl = "http://localhost:5221/api/compromissos";

Adicione, conclua ou exclua compromissos diretamente pelo navegador.

Observações

Projeto de estudo e teste, sem persistência em banco de dados real (usa lista estática na memória).

Futuras versões podem incluir múltiplas listas de compromissos, autenticação e banco de dados persistente.

# 🚀 Desafio Prático — Fundamentos do C#

Exercícios do desafio prático do módulo **Fundamentos do C#**, da jornada de C# da [Rocketseat](https://www.rocketseat.com.br/).

## 🛠️ Tecnologias

- C#
- .NET 10
- Visual Studio

## 📋 Exercícios

| # | Exercício | O que faz |
|---|-----------|-----------|
| 1 | Boas-vindas | Lê o nome do usuário e exibe uma saudação personalizada |
| 2 | Nome completo | Concatena nome e sobrenome digitados pelo usuário |
| 3 | Calculadora | Soma, subtração, multiplicação, divisão e média de dois números |
| 4 | Contador de caracteres | Mostra quantos caracteres tem o texto digitado |
| 5 | Validador de placa | Verifica se uma placa segue o padrão brasileiro antigo (ABC1234) |
| 6 | Datas | Exibe a data atual em quatro formatos diferentes |

## ✨ Além do enunciado

- **Validação de entrada:** nome, sobrenome e números são pedidos novamente se vierem vazios ou inválidos
- **Conversão segura:** uso de `double.TryParse` para evitar que o programa quebre com letras
- **Divisão por zero:** verificada antes do cálculo, com mensagem própria
- **Cláusulas de guarda:** tratamento de entradas nulas e placas com tamanho incorreto
- **Organização:** cada exercício em sua própria classe, chamada a partir do `Main`

## ▶️ Como executar

```bash
git clone https://github.com/SEU-USUARIO/desafio-pratico-csharp.git
cd desafio-pratico-csharp
dotnet run
```

Para trocar o exercício executado, altere a chamada no `Program.cs`, por exemplo: `Ex3.Executar();`

---

Feito por **Murilo Pantoja Carneiro** 💜
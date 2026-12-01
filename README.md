# Monitor de Atividades (Time Tracker) — C# / Windows Forms

Trabalho prático de Programação Orientada a Objetos — UNIFESP (BCT, ênfase em Ciência da Computação).

Ferramenta de automonitoramento de produtividade: identifica a janela ativa a
cada segundo, registra o tempo gasto em cada aplicativo e envia o relatório de
uso por e-mail ao próprio usuário. Usa recursos do sistema operacional.

## Como executar
Abra `MonitorProdutividade.sln` no Visual Studio 2022 e pressione **F5**.
Requer .NET 8 (`net8.0-windows`) e **Windows** (usa a API `user32.dll`).

## Envio de e-mail
Usa a biblioteca **MailKit** (SMTP do Gmail, porta 465). No campo "Senha de app"
é preciso usar uma **senha de app** do Gmail (gerada em
`myaccount.google.com/apppasswords`, com verificação em 2 etapas ligada), não a
senha normal da conta.

## Recursos de sistema
- **user32.dll** (via P/Invoke): `GetForegroundWindow`, `GetWindowText`,
  `GetWindowThreadProcessId`.
- **MailKit**: envio SMTP do relatório.

## Classes (POO)
- **Win32** — acesso à `user32.dll`.
- **RegistroDeUso** — tempo acumulado de um aplicativo.
- **MonitorAtividade** — núcleo: lê a janela ativa e soma o tempo.
- **ServicoEmail** — envio do relatório por SMTP.
- **Form1** — interface (tabela, botões, campos de e-mail).

Conceitos aplicados: encapsulamento, construtores, associação, responsabilidade única.

## Vídeo
Demonstração: https://youtu.be/1kt1lIfvD0s

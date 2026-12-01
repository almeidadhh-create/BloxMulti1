# MultiBlox

Gerenciador simples de processos Roblox para Windows 10, feito em C# com Windows Forms.

## O que esta versão faz

- Abre a página inicial do Roblox no navegador.
- Detecta processos `RobloxPlayerBeta` em execução.
- Mostra PID, horário de início e memória aproximada.
- Atualiza a lista automaticamente a cada 2 segundos.
- Permite solicitar o fechamento normal da instância selecionada.

## O que esta versão ainda não faz

Esta versão **não abre várias instâncias simultâneas** e não altera mutexes, arquivos do Roblox, autenticação ou mecanismos de proteção. A compatibilidade com múltiplas instâncias precisa ser avaliada separadamente e respeitar as regras e os mecanismos de segurança da plataforma.

## Requisitos

- Windows 10.
- .NET 10 SDK (recomendado; versão LTS atual).
- Visual Studio compatível com .NET 10, ou Visual Studio Code com o SDK do .NET 10.

## Como abrir no Visual Studio

1. Baixe ou clone este repositório.
2. Abra `MultiBlox.csproj` no Visual Studio 2022.
3. Aguarde a restauração dos pacotes.
4. Pressione `F5` para executar.

## Como compilar pelo terminal

Na pasta que contém `MultiBlox.csproj`, execute:

```powershell
dotnet restore
dotnet build -c Release
dotnet run
```

## Estrutura

```text
MultiBlox/
├── MultiBlox.csproj
├── Program.cs
├── MainForm.cs
├── README.md
└── .gitignore
```

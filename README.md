# ToDo2

> **Evolução do projeto:** a ideia deste aplicativo foi levada para o módulo **Agenda** do [**Nebula**](https://github.com/JNeves07/Nebula), a plataforma acadêmica modular em .NET 10. O Nebula reimplementa o domínio do zero; este repositório permanece como registro do experimento original.

[![CI](https://github.com/JNeves07/ToDo2/actions/workflows/ci.yml/badge.svg)](https://github.com/JNeves07/ToDo2/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-10-512BD4)
![C%23](https://img.shields.io/badge/C%23-239120)

Aplicativo de lista de tarefas feito com **.NET MAUI**. Funciona offline, guarda as tarefas no próprio dispositivo e organiza tudo por categoria e prazo — sem backend, conta ou banco de dados externo.

## Funcionalidades

- Criar tarefas com título, categoria e prazo.
- Concluir e reabrir tarefas com um toque.
- Excluir tarefas da lista.
- Acompanhar quantas tarefas estão pendentes e quantas foram concluídas.
- Salvamento automático no dispositivo a cada alteração.
- Interface adaptável para Android, iOS, macOS e Windows.

## Stack

| Camada | Tecnologia |
|---|---|
| Interface | .NET MAUI 10 / XAML |
| Regras de negócio | C# / .NET 10 |
| Persistência local | `Preferences` + System.Text.Json |
| Testes | xUnit |
| CI | GitHub Actions |

## Estrutura

```text
ToDo2.slnx
├── src/
│   ├── ToDo2/                 # aplicativo MAUI (telas, plataformas e persistência)
│   │   ├── Services/
│   │   │   └── PreferencesTaskStore.cs
│   │   ├── MainPage.xaml
│   │   └── ToDo2.csproj
│   └── ToDo2.Core/            # modelo e regras de negócio sem dependência de UI
│       ├── Models/
│       └── Services/
├── tests/
│   └── ToDo2.Core.Tests/      # testes automatizados do núcleo
└── .github/workflows/ci.yml
```

O `ToDo2.Core` concentra validação, inclusão, conclusão e exclusão de tarefas. O aplicativo só cuida da interface e da gravação local, o que permite testar as regras sem abrir um emulador.

## Como executar

Pré-requisitos:

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Workload do .NET MAUI: `dotnet workload install maui`
- Para Android: Android SDK configurado (o Visual Studio instala junto)
- Para Windows: Windows 10 1809 ou superior

Compilar para Windows:

```bash
dotnet build src/ToDo2/ToDo2.csproj -f net10.0-windows10.0.19041.0
```

Compilar para Android:

```bash
dotnet build src/ToDo2/ToDo2.csproj -f net10.0-android
```

Para executar, abra `ToDo2.slnx` no Visual Studio ou no Rider, selecione o projeto **ToDo2** como inicial e escolha o destino (emulador Android, Windows etc.).

## Testes

```bash
dotnet test tests/ToDo2.Core.Tests/ToDo2.Core.Tests.csproj
```

A suíte cobre validação de título, categoria padrão, conclusão e reabertura, exclusão, carregamento de tarefas salvas e notificações de propriedade usadas pela interface.

## Dados e privacidade

As tarefas ficam no armazenamento local do aplicativo, na chave `todo2.tasks.v1`. Nada é enviado para servidores e não há credenciais ou conexão com banco de dados externo.

## CI

O workflow [`.github/workflows/ci.yml`](.github/workflows/ci.yml) roda a suíte de testes em Linux e compila o alvo Windows do aplicativo a cada push ou pull request para a `main`.

## Próximos passos

- Edição de tarefas já criadas.
- Filtros por categoria e status.
- Lembretes de prazo.
- Exportação e importação da lista.

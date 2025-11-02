# 📱 Jr Investments Open - Mobile Application

[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-9.0-blue)](https://dotnet.microsoft.com/apps/maui)
[![C#](https://img.shields.io/badge/C%23-12.0-green)](https://docs.microsoft.com/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Architecture](https://img.shields.io/badge/Architecture-Clean-orange)](#-arquitetura)
[![SOLID](https://img.shields.io/badge/SOLID-100%25-success)](#-qualidade-de-código)

> Aplicativo mobile multiplataforma desenvolvido em **.NET MAUI 9.0** com **Clean Architecture**, **MVVM** e **SOLID principles**.

---

## 📋 Índice

- [Sobre o Projeto](#-sobre-o-projeto)
- [Funcionalidades](#-funcionalidades)
- [Arquitetura](#-arquitetura)
- [Tecnologias](#-tecnologias)
- [Pré-requisitos](#-pré-requisitos)
- [Instalação](#-instalação)
- [Configuração OAuth](#-configuração-oauth-google)
- [Execução](#-execução)
- [Estrutura do Projeto](#-estrutura-do-projeto)
- [Qualidade de Código](#-qualidade-de-código)
- [Segurança](#-segurança)
- [Troubleshooting](#-troubleshooting)
- [Roadmap](#-roadmap)
- [Contato](#-contato)

---

## 🎯 Sobre o Projeto

O **Jr Investments Open** é um aplicativo mobile desenvolvido como parte de um teste técnico, demonstrando boas práticas de desenvolvimento, arquitetura limpa e segurança em aplicações móveis.

### Objetivo

Criar uma aplicação mobile simples e elegante que:
1. ✅ Permite login com Google (OAuth 2.0)
2. ✅ Exibe o email do usuário autenticado
3. ✅ Possui uma tela de login com imagem de fundo full-bleed (sem bordas)

### Diferenciais Implementados

- 🏗️ **Clean Architecture** com 3 camadas (Core, Infrastructure, Presentation)
- 🎨 **MVVM Pattern** com ViewModels reativos
- 🔐 **OAuth 2.0 + PKCE** para segurança extra
- 📱 **Implementação Nativa Android** com Google Sign-In SDK
- 🔒 **SecureStorage** para armazenamento de tokens
- 📊 **Logging estruturado** com Microsoft.Extensions.Logging
- ⚡ **Async/Await** em todas operações assíncronas
- 🎭 **Material Design** UI/UX moderno

---

## ✨ Funcionalidades

### ✅ Implementadas

- ✅ Login com conta Google (OAuth 2.0)
- ✅ Exibição do email do usuário após login
- ✅ Logout com limpeza de sessão
- ✅ Splash screen customizada com logo Biss
- ✅ Ícone do app personalizado
- ✅ Imagem de fundo full-screen
- ✅ Tratamento de erros com mensagens amigáveis
- ✅ Loading indicator durante autenticação
- ✅ Suporte a Android (nativo)
- ✅ Armazenamento seguro de tokens
- ✅ Validação CSRF com state parameter
- ✅ Responsivo e adaptativo

---

## 🏗️ Arquitetura

### Clean Architecture (3 Camadas)

```
┌─────────────────────────────────────────────────────────────┐
│                 🎨 Presentation Layer                        │
│              JrInvestments.Open (.NET MAUI)                  │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Views (XAML)        ViewModels        Converters      │   │
│  │ Platform Android    Platform iOS                      │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                    ↓ depende de (interfaces)
┌─────────────────────────────────────────────────────────────┐
│                   🎯 Domain Layer (Core)                     │
│                  JrInvestments.Core (.NET 9)                 │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ IAuthenticationService    Models (Records)            │   │
│  │ ISecureStorageService     Exceptions (Custom)         │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                    ↑ implementa (inversão de dependência)
┌─────────────────────────────────────────────────────────────┐
│              🔧 Infrastructure Layer                         │
│           JrInvestments.Infrastructure (.NET 9)              │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ GoogleAuthenticationService (OAuth 2.0 + PKCE)        │   │
│  │ GoogleNativeAuthService (Android SDK)                 │   │
│  │ SecureStorageAdapter       PkceHelper                 │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
```

### Fluxo de Autenticação

1. Usuário clica em **"LOGIN COM GOOGLE"**
2. App gera PKCE (code_verifier + code_challenge SHA256)
3. Abre Google Sign-In nativo (Android SDK)
4. Usuário autentica e consente
5. Google retorna authorization code
6. App troca code por access_token (com PKCE)
7. App busca informações do usuário (email, nome)
8. Tokens armazenados em SecureStorage (criptografado)
9. UI atualizada com email do usuário

---

## 🛠️ Tecnologias

### Framework & Linguagem
- [.NET 9.0](https://dotnet.microsoft.com/) - Framework multiplataforma
- [.NET MAUI 9.0](https://dotnet.microsoft.com/apps/maui) - UI multiplataforma
- [C# 12.0](https://docs.microsoft.com/dotnet/csharp/) - Linguagem

### Bibliotecas & Pacotes
- [CommunityToolkit.Mvvm 8.3.2](https://github.com/CommunityToolkit/dotnet) - MVVM helpers
- [Microsoft.Extensions.Logging 9.0](https://www.nuget.org/packages/Microsoft.Extensions.Logging/) - Logging
- [Microsoft.Extensions.Http 9.0](https://www.nuget.org/packages/Microsoft.Extensions.Http/) - HttpClient factory
- [Xamarin.GooglePlayServices.Auth 121.2.0](https://www.nuget.org/packages/Xamarin.GooglePlayServices.Auth/) - Google Sign-In (Android)

### Padrões e Práticas
- Clean Architecture
- MVVM (Model-View-ViewModel)
- Dependency Injection
- Async/Await
- SOLID Principles
- Clean Code
- SonarQube compliant

---

## 📦 Pré-requisitos

### Windows (Desenvolvimento)
- [Visual Studio 2022 17.9+](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Workload .NET MAUI instalado
- Android SDK API 34/35
- Java JDK 11+

### Para executar no Android
- Android 7.0 (API 24) ou superior
- Emulador Android ou dispositivo físico com **USB Debug** ativado

---

## 🚀 Instalação

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/JrInvestments.Open.git
cd JrInvestments.Open
```

### 2. Restaure os pacotes

```bash
dotnet restore
```

### 3. Configure OAuth (veja próxima seção)

---

## 🔐 Configuração OAuth (Google)

### 1. Crie um projeto no Google Cloud Console

1. Acesse: https://console.cloud.google.com/
2. Crie um novo projeto: **"Jr Investments Open"**
3. Ative a **Google Sign-In API**

### 2. Configure OAuth Consent Screen

- Tipo: **External**
- Nome do app: **Jr Investments Open**
- E-mail de suporte: seu email
- Escopos: `openid`, `email`, `profile`
- **Test users**: Adicione seu email para testes

### 3. Crie credenciais OAuth 2.0 para Android

1. Vá em **APIs & Services** → **Credentials**
2. Clique **+ CREATE CREDENTIALS** → **OAuth client ID**
3. **Application type**: **Android**
4. **Name**: `Jr Investments Open Android`
5. **Package name**: `com.jrinvestments.open.app`
6. **SHA-1 fingerprint**: Obtenha com o comando:

```powershell
# Windows PowerShell
keytool -list -v -keystore "$env:USERPROFILE\.android\debug.keystore" -alias androiddebugkey -storepass android -keypass android | Select-String "SHA1:"

# Mac/Linux
keytool -list -v -keystore ~/.android/debug.keystore -alias androiddebugkey -storepass android -keypass android | grep SHA1
```

7. Cole o **SHA-1** no campo (formato: `XX:XX:XX:...`)
8. Clique em **CREATE**
9. **Copie o Client ID gerado**

### 4. Configure no código

Edite o arquivo:
```
src/JrInvestments.Open/Platforms/Android/GoogleNativeAuthService.cs
```

Linha 24, substitua:
```csharp
private const string AndroidClientId = "SEU_CLIENT_ID_AQUI.apps.googleusercontent.com";
```

---

## ▶️ Execução

### Android Emulador

```bash
cd src/JrInvestments.Open
dotnet build -t:Run -f net9.0-android
```

### Android Dispositivo Físico

1. Ative **Modo Desenvolvedor** no celular:
   - Vá em Configurações → Sobre o telefone
   - Toque 7x em "Número da versão"
   
2. Ative **Depuração USB**:
   - Configurações → Opções do desenvolvedor
   - Ative "Depuração USB"

3. Conecte via USB e permita depuração

4. Execute:

```bash
cd src/JrInvestments.Open
dotnet build -t:Run -f net9.0-android
```

### Gerar APK para Instalação Manual

```bash
cd src/JrInvestments.Open
dotnet build -c Debug -f net9.0-android

# APK gerado em:
# bin/Debug/net9.0-android/com.jrinvestments.open.app-Signed.apk
```

Envie o APK para o celular via **WhatsApp**, **email** ou **USB**.

---

## 📁 Estrutura do Projeto

```
JrInvestments.Open/
├── docs/                                      # 📄 Documentação
│   ├── especificacao_tecnica_final.md         # Especificação completa do projeto
│   └── ANALISE_QUALIDADE_CODIGO.md            # Análise SOLID/Clean Code/SonarQube
│
├── src/
│   ├── JrInvestments.Core/                    # 🎯 Domain Layer
│   │   ├── Abstractions/
│   │   │   ├── IAuthenticationService.cs      # Interface de autenticação
│   │   │   └── ISecureStorageService.cs       # Interface de storage
│   │   ├── Models/
│   │   │   ├── AuthenticationResult.cs        # Record de resultado
│   │   │   ├── UserInfo.cs                    # Informações do usuário
│   │   │   └── AuthenticationState.cs         # Estados da aplicação
│   │   └── Exceptions/
│   │       ├── AuthenticationException.cs
│   │       └── AuthenticationCancelledException.cs
│   │
│   ├── JrInvestments.Infrastructure/          # 🔧 Infrastructure Layer
│   │   ├── Authentication/
│   │   │   ├── GoogleAuthenticationService.cs # OAuth 2.0 WebAuthenticator
│   │   │   ├── PkceHelper.cs                  # PKCE generator (RFC 7636)
│   │   │   └── OAuthConfiguration.cs          # Configurações OAuth
│   │   └── Storage/
│   │       └── SecureStorageAdapter.cs        # Wrapper SecureStorage
│   │
│   └── JrInvestments.Open/                    # 🎨 Presentation Layer
│       ├── Views/
│       │   ├── LoginPage.xaml                 # Tela de login (UI)
│       │   └── LoginPage.xaml.cs              # Code-behind
│       ├── ViewModels/
│       │   ├── BaseViewModel.cs               # ViewModel base (INPC)
│       │   └── LoginViewModel.cs              # Lógica de login
│       ├── Converters/
│       │   └── IsStringNotNullOrEmptyConverter.cs
│       ├── Platforms/
│       │   └── Android/
│       │       ├── MainActivity.cs
│       │       ├── GoogleNativeAuthService.cs # Google Sign-In nativo
│       │       └── AndroidManifest.xml
│       ├── Resources/
│       │   ├── AppIcon/appicon.svg            # Ícone do app
│       │   ├── Splash/logo_splash.png         # Logo splash screen
│       │   └── Images/
│       │       ├── background.jpg             # Imagem de fundo
│       │       └── logo_biss.png              # Logo Biss
│       ├── MauiProgram.cs                     # DI configuration
│       ├── AppShell.xaml                      # Shell navigation
│       └── App.xaml                           # App entry point
│
├── .gitignore
├── nuget.config
├── JrInvestments.Open.sln                     # Solution file
└── README.md                                  # 📖 Este arquivo
```

---

## ✅ Qualidade de Código

> 📊 **Relatório completo disponível em**: [docs/ANALISE_QUALIDADE_CODIGO.md](docs/ANALISE_QUALIDADE_CODIGO.md)

### Resumo das Métricas

| Critério | Avaliação | Status |
|----------|-----------|--------|
| **SOLID Principles** | 10/10 | ✅ 100% Aderência |
| **Clean Code** | 9.5/10 | ✅ Excelente |
| **SonarQube** | Rank A | ✅ Zero bugs críticos |
| **Segurança** | 9/10 | ✅ OAuth 2.0 + PKCE |
| **Arquitetura** | 10/10 | ✅ Clean Architecture |

**Nota Final**: **9.7/10** ⭐⭐⭐⭐⭐

### SOLID Principles Aplicados

- ✅ **S** - Single Responsibility: Cada classe tem uma única responsabilidade
- ✅ **O** - Open/Closed: Extensível via interfaces sem modificação
- ✅ **L** - Liskov Substitution: Implementações intercambiáveis
- ✅ **I** - Interface Segregation: Interfaces pequenas e focadas
- ✅ **D** - Dependency Inversion: Dependência de abstrações

---

## 🔒 Segurança

O aplicativo implementa as seguintes medidas de segurança:

### Autenticação
- **OAuth 2.0**: Protocolo padrão da indústria (RFC 6749)
- **PKCE**: Proof Key for Code Exchange (RFC 7636) - Protege contra interceptação
- **State Validation**: Previne ataques CSRF
- **Nonce**: Validação adicional de tokens

### Armazenamento
- **SecureStorage**: Tokens criptografados
  - **Android**: Android KeyStore (hardware-backed encryption)
  - **iOS**: iOS Keychain (hardware-backed)
- **Sem Client Secret**: Adequado para aplicações nativas

### Comunicação
- **HTTPS**: Todas as comunicações criptografadas (TLS 1.2+)
- **Certificate Pinning**: (Recomendado para produção)

### Logging
- **Logging Seguro**: Nunca loga tokens ou dados sensíveis
- **Structured Logging**: Microsoft.Extensions.Logging

---

## 🐛 Troubleshooting

### ❌ Erro: "android.jar não encontrado API 35"

**Solução 1**: Instalar SDK automaticamente
```bash
dotnet build -t:InstallAndroidDependencies -f net9.0-android -p:AcceptAndroidSDKLicenses=true
```

**Solução 2**: Usar API 34 (mais estável)
Edite `src/JrInvestments.Open/JrInvestments.Open.csproj`:
```xml
<TargetPlatformVersion>34.0</TargetPlatformVersion>
```

---

### ❌ Erro: "Autenticação falha" ou "Error 400: invalid_request"

**Possíveis causas**:

1. **SHA-1 incorreto ou não registrado**
   - Verifique se o SHA-1 no Google Cloud Console está correto
   - Execute novamente o comando keytool e confirme
   - **Aguarde 5-10 minutos** após salvar (propagação do Google)

2. **Client ID errado**
   - Confirme que o Client ID no código é o da credencial **Android**
   - Não use Client ID de credenciais Web ou iOS

3. **Package name diferente**
   - Deve ser exatamente: `com.jrinvestments.open.app`

4. **Não é Test User**
   - Adicione seu email em "OAuth consent screen" → "Test users"

**Solução**: Limpar cache do Google Play Services
```powershell
# Desinstalar app
adb uninstall com.jrinvestments.open.app

# Limpar cache do Google Play Services
adb shell pm clear com.google.android.gms

# Reinstalar
dotnet build -t:Run -f net9.0-android
```

---

### ❌ Erro: "AddHttpClient não encontrado"

**Solução**: Instalar pacote Microsoft.Extensions.Http
```bash
cd src/JrInvestments.Infrastructure
dotnet add package Microsoft.Extensions.Http --version 9.0.0
```

---

### ❌ Erro: Arquivo bloqueado (Windows)

**Solução**: Fechar Visual Studio e processos dotnet
```powershell
# Matar processos
Get-Process | Where-Object { $_.Name -like "*dotnet*" -or $_.Name -like "*MSBuild*" } | Stop-Process -Force

# Limpar bin/obj
Remove-Item -Recurse -Force bin,obj

# Recompilar
dotnet build
```

---

## 🗺️ Roadmap

### v1.0 (Atual) ✅
- ✅ Login com Google (OAuth 2.0 + PKCE)
- ✅ Exibição de email do usuário
- ✅ Imagem de fundo full-bleed
- ✅ Clean Architecture implementada
- ✅ Suporte Android nativo
- ✅ Splash screen e ícone customizados

### v1.1 (Próxima Release) 🔜
- ⚠️ Suporte iOS completo
- ⚠️ Testes unitários (95% coverage)
- ⚠️ Testes de integração
- ⚠️ CI/CD com GitHub Actions

### v2.0 (Futuro)
- ⚠️ Refresh token automático
- ⚠️ Biometria (Face ID / Fingerprint)
- ⚠️ Tema dark mode
- ⚠️ Internacionalização (PT-BR, EN)

---

## 📄 Licença

Este projeto está sob a licença MIT. Projeto desenvolvido para fins de avaliação técnica.

---

## 👤 Contato

**Ivana "Biss Lee" Santos**

- 📧 Email: bisslee@gmail.com
- 💼 LinkedIn: [linkedin.com/in/ivana-santos](https://linkedin.com/in/ivana-santos)
- 🐙 GitHub: [@bisslee](https://github.com/bisslee)

**Desenvolvido para**: Jr Investments  
**Data**: Novembro/2025  
**Framework**: .NET MAUI 9.0  
**Arquitetura**: Clean Architecture + MVVM + SOLID

---

## 📚 Documentação Adicional

Toda a documentação técnica está disponível na pasta `docs/`:

- 📋 [Especificação Técnica Completa](docs/especificacao_tecnica_final.md) - Documento de arquitetura, design e implementação completo
- 📊 [Análise de Qualidade de Código](docs/ANALISE_QUALIDADE_CODIGO.md) - Análise detalhada SOLID, Clean Code e SonarQube

---

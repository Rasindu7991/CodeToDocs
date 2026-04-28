# Code-to-Docs AI | .NET 9 Micro-SaaS

Code-to-Docs AI automatically generates and updates technical documentation for your .NET projects using Roslyn analysis and Azure OpenAI.

## Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js & npm](https://nodejs.org/) (for the React UI)

## Getting Started

### 1. Configuration
Update the following settings in `src/CodeToDocs.Api/appsettings.json`:
- **AzureOpenAI**: Endpoint, ApiKey, and DeploymentName.
- **GitHub**: AppId, PrivateKey, WebhookSecret, and AccessToken.
- **Stripe**: ApiKey and WebhookSecret.

### 2. Run the Backend (API)
```bash
cd src/CodeToDocs.Api
dotnet run
```
The API will be available at `https://localhost:5001`.
- **API Explorer (Scalar)**: [https://localhost:5001/scalar/v1](https://localhost:5001/scalar/v1)

### 3. Run the Frontend (React UI)
```bash
cd src/CodeToDocs.Web
npm install
npm run dev
```
The UI will be available at `http://localhost:5173`.

## Features
- **Roslyn Analysis**: Deep code understanding for .NET 9.
- **AI Documentation**: Azure OpenAI powered README and API reference generation.
- **GitHub Integration**: Automated PRs and webhook updates.
- **Premium UI**: Modern React Dashboard with glassmorphism design.
- **SaaS Ready**: Stripe billing integration for subscriptions.

## Testing
Run unit tests across the solution:
```bash
dotnet test
```

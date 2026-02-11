# 🚀 AI Code Explainer API (.NET + Azure OpenAI)

## 📌 Project Overview

AI Code Explainer is an ASP.NET Core Web API that integrates **Azure
OpenAI (GPT-4o)** using **Microsoft Semantic Kernel** to analyze and
explain source code.

The API returns structured explanations including:

-   Purpose
-   How the code works
-   Improvements
-   Security considerations
-   Performance notes

This project demonstrates enterprise-grade AI integration in a modern
.NET backend architecture.

------------------------------------------------------------------------

## 🏗 Architecture

Client (Swagger / Postman / Frontend) ↓ ASP.NET Core Web API ↓
AzureAIService (Semantic Kernel) ↓ Azure OpenAI (GPT-4o Deployment)

------------------------------------------------------------------------

## 🛠 Tech Stack

-   .NET 8
-   ASP.NET Core Web API
-   Azure OpenAI (GPT-4o)
-   Microsoft Semantic Kernel
-   Swagger (Swashbuckle)
-   Dependency Injection
-   ILogger Logging
-   Global Exception Handling

------------------------------------------------------------------------

## ⚙ Setup Instructions

### 1️⃣ Clone Repository

``` bash
git clone https://github.com/YOUR_USERNAME/dotnet-ai-code-explainer.git
cd dotnet-ai-code-explainer
```

### 2️⃣ Restore Packages

``` bash
dotnet restore
```

### 3️⃣ Configure Azure OpenAI

Update `appsettings.json`:

``` json
{
  "AzureOpenAI": {
    "DeploymentName": "gpt-4o",
    "Endpoint": "https://your-resource-name.openai.azure.com/"
  }
}
```

Store your API key securely using User Secrets:

``` bash
dotnet user-secrets set "AzureOpenAI:ApiKey" "YOUR_API_KEY"
```

### 4️⃣ Run the Application

``` bash
dotnet run
```

Open Swagger UI:

https://localhost:xxxx/swagger

------------------------------------------------------------------------

## 📤 Sample Request

**POST** `/api/code/explain`

``` json
{
  "code": "public class Test { public void SayHello() { Console.WriteLine(\"Hello\"); } }",
  "language": "csharp"
}
```

------------------------------------------------------------------------

## 📥 Sample Response

``` json
{
  "explanation": "Detailed structured explanation of the code..."
}
```

------------------------------------------------------------------------

## 🔐 Production-Ready Features

-   Clean Service Abstraction (IAIService)
-   Dependency Injection
-   Secure API Key Handling (User Secrets)
-   Structured System Prompt Engineering
-   Global Exception Handling Middleware
-   Logging with ILogger
-   Swagger API Documentation

------------------------------------------------------------------------

## 📈 Future Enhancements

-   Streaming responses (real-time AI output)
-   Persistent conversation memory
-   Retrieval-Augmented Generation (RAG)
-   Azure App Service deployment
-   Angular frontend integration
-   Rate limiting & API security hardening

------------------------------------------------------------------------

## 👨‍💻 Author

Santosh MV\
Senior .NET Developer exploring enterprise AI integration.

------------------------------------------------------------------------

## 📄 License

This project is for educational and portfolio demonstration purposes.

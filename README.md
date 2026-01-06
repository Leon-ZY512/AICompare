# AI Comparison Platform

This project is a .NET-based platform designed to compare responses from different Large Language Models (LLMs). It allows users to submit questions, receive responses from multiple models (OpenAI, Claude, Gemini, DeepSeek), and rate/compare these responses. The goal is to facilitate Reinforcement Learning from Human Feedback (RLHF) by collecting high-quality comparison data.

## Features

-   **Multi-Model Comparison**: Query multiple LLMs simultaneously.
-   **Response Rating**: Rate responses based on instruction following, truthfulness, harmlessness, and usefulness.
-   **Microservices Architecture**: Built with scalability in mind using separate services for core logic and AI integration.
-   **Azure Hosted**: Deployed and hosted on Microsoft Azure.

## Architecture

The project follows a microservices architecture:

-   **AICompare**: The main web application (MVC) handling user interaction, authentication, and frontend logic.
-   **AICompare.AIService**: A dedicated microservice for interfacing with external LLM APIs.
-   **RewardsMicroservice**: Handles user rewards and gamification elements.

## Tech Stack

-   **Framework**: .NET 8
-   **Database**: MySQL (Azure Database for MySQL)
-   **Hosting**: Azure App Service
-   **Frontend**: ASP.NET Core MVC with Razor Views

## Getting Started

### Prerequisites

-   .NET 8 SDK
-   MySQL Server (local or remote)
-   API Keys for:
    -   OpenAI
    -   Anthropic (Claude)
    -   Google (Gemini)
    -   DeepSeek

### Installation

1.  **Clone the repository**
    ```bash
    git clone <repository-url>
    cd AIComparewithmicro
    ```

2.  **Configure Secrets**
    Navigate to `AICompare/appsettings.json` and `AICompare.AIService/appsettings.json`. Update the placeholder values with your actual API keys and database connection strings.
    
    *Note: `appsettings.json` contains placeholders. Do not commit your actual keys.*

3.  **Database Setup**
    The project uses Entity Framework Core. Run the migrations to create the database schema.
    ```bash
    cd AICompare
    dotnet ef database update
    ```
    Alternatively, you can use the SQL scripts provided in the `Data` folder or `AICompare/DB.txt` to initialize the database manually.

4.  **Run the Application**
    You can run the services individually.
    
    For the main app:
    ```bash
    cd AICompare
    dotnet run
    ```

    For the AI Service:
    ```bash
    cd AICompare.AIService
    dotnet run
    ```

## Contributing

1.  Fork the repository.
2.  Create a feature branch.
3.  Commit your changes.
4.  Push to the branch.
5.  Open a Pull Request.

## License

[License Name]

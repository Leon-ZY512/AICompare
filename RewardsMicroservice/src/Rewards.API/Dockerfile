FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["src/Rewards.API/Rewards.API.csproj", "src/Rewards.API/"]
COPY ["src/Rewards.Domain/Rewards.Domain.csproj", "src/Rewards.Domain/"]
COPY ["src/Rewards.Infrastructure/Rewards.Infrastructure.csproj", "src/Rewards.Infrastructure/"]
RUN dotnet restore "src/Rewards.API/Rewards.API.csproj"
COPY . .
WORKDIR "/src/src/Rewards.API"
RUN dotnet build "Rewards.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Rewards.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Rewards.API.dll"] 
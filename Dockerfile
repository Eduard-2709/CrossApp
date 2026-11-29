# ==========================================
# Етап 1: Збірка (Build)
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Спочатку копіюємо лише .csproj файли, щоб працював кеш (Крок 3)
COPY *.sln ./
COPY src/Core/*.csproj src/Core/
COPY src/Infrastructure/*.csproj src/Infrastructure/
COPY src/Api/*.csproj src/Api/
COPY src/Cli/*.csproj src/Cli/
COPY src/Web/*.csproj src/Web/
COPY tests/Core.Tests/*.csproj tests/Core.Tests/

# Відновлюємо пакети
RUN dotnet restore src/Api/Api.csproj

# Копіюємо весь інший код і публікуємо
COPY . .
RUN dotnet publish src/Api/Api.csproj -c Release -o /app/publish --no-restore

# ==========================================
# Етап 2: Фінальний образ (Runtime)
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Створюємо папку для бази даних (щоб уникнути помилки SQLite: unable to open database file)
RUN mkdir -p /app/data

# Копіюємо лише скомпільований код з першого етапу
COPY --from=build /app/publish .

# Налаштовуємо порти та середовище (Крок 6)
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

ENTRYPOINT ["dotnet", "Api.dll"]
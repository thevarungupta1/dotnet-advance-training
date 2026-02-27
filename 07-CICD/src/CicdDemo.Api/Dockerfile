# Build stage - run from repo root: docker build -f src/CicdDemo.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/CicdDemo.Api/CicdDemo.Api.csproj", "src/CicdDemo.Api/"]
RUN dotnet restore "src/CicdDemo.Api/CicdDemo.Api.csproj"

COPY . .
RUN dotnet publish "src/CicdDemo.Api/CicdDemo.Api.csproj" -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CicdDemo.Api.dll"]

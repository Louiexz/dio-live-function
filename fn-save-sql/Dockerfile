# =========================
# BUILD
# =========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY . .

WORKDIR /src

RUN dotnet restore "fn-save-sql.csproj"

RUN dotnet publish \
    "fn-save-sql.csproj" \
    -c Release \
    -o /home/site/wwwroot \
    /p:UseAppHost=false

# =========================
# RUNTIME
# =========================
FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated8.0-slim

ENV AzureWebJobsScriptRoot=/home/site/wwwroot
ENV AzureFunctionsJobHost__Logging__Console__IsEnabled=true
ENV FUNCTIONS_WORKER_RUNTIME=dotnet-isolated

COPY --from=build /home/site/wwwroot /home/site/wwwroot

EXPOSE 80
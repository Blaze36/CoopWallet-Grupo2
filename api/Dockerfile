FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props CoopWallet.slnx ./
COPY CoopWallet.Domain/CoopWallet.Domain.csproj CoopWallet.Domain/
COPY CoopWallet.Application/CoopWallet.Application.csproj CoopWallet.Application/
COPY CoopWallet.Infrastructure/CoopWallet.Infrastructure.csproj CoopWallet.Infrastructure/
COPY CoopWallet.Api/CoopWallet.Api.csproj CoopWallet.Api/
COPY CoopWallet.Tests/CoopWallet.Tests.csproj CoopWallet.Tests/
RUN dotnet restore CoopWallet.slnx

COPY . .
RUN dotnet publish CoopWallet.Api/CoopWallet.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true \
    Database__Path=/tmp/coopwallet.db \
    DemoMode__Enabled=true \
    Seed__Enabled=true \
    Swagger__Enabled=true

COPY --from=build /app/publish .
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "CoopWallet.Api.dll"]

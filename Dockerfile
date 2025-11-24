# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ./src/Commissions.Core/ ./Commissions.Core/
COPY ./src/Commissions.Api/ ./Commissions.Api/

RUN dotnet restore ./Commissions.Api/Commissions.Api.csproj
RUN dotnet publish ./Commissions.Api/Commissions.Api.csproj -c Release -o /app/publish

# Etapa de runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "Commissions.Api.dll"]

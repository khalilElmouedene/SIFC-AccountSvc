# Utilisez une image de base .NET 8 SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env

# Copiez les fichiers de la solution dans le conteneur
WORKDIR /app
COPY . .

# Restaurez les dépendances
RUN dotnet restore

# Construisez l'image de publication
RUN dotnet publish -c Release -o /app/output

# Utilisez une image de base .NET 8 Runtime pour l'exécution
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build-env /app/output .

# Exposez le port (ajuster en fonction de votre application)
EXPOSE 8080

# Commande par défaut pour exécuter l'application
ENTRYPOINT ["dotnet", "Sifc.AccountSvc.Api.dll"]
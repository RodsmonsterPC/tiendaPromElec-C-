#  build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiar archivos del proyecto y restaurar dependencias
COPY *.csproj ./
RUN dotnet restore

# Copiar el resto del código
COPY . ./

# Compilar en Release
RUN dotnet publish -c Release -o /app/publish

# runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copiar binarios compilados desde la etapa de build
COPY --from=build /app/publish .

# Exponer puerto
EXPOSE 80

# Comando para ejecutar la API
ENTRYPOINT ["dotnet", "TiendaPromElec.dll"]
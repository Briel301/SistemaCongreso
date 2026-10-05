# Etapa base para runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

# Etapa de construcción
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar csproj y restaurar como capa independiente (optimización de caché de Docker)
COPY ["CongressSystem/CongressSystem/CongressSystem.csproj", "CongressSystem/CongressSystem/"]
RUN dotnet restore "./CongressSystem/CongressSystem/CongressSystem.csproj"

# Copiar el resto del código
COPY . .
WORKDIR "/src/CongressSystem/CongressSystem"

# Compilar
RUN dotnet build "./CongressSystem.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publicar
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CongressSystem.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Etapa final: configurar el contenedor de producción
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Render puede sobreescribir el puerto usando la variable de entorno ASPNETCORE_HTTP_PORTS
ENV ASPNETCORE_HTTP_PORTS=8080

ENTRYPOINT ["dotnet", "CongressSystem.dll"]

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Copia todos os arquivos da solution
COPY . ./

# Restaura apenas o projeto da API
RUN dotnet restore "ProjetoEstadosIBGE.API/ProjetoEstadosIBGE.API.csproj"

# Publica apenas a API
RUN dotnet publish "ProjetoEstadosIBGE.API/ProjetoEstadosIBGE.API.csproj" -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

# Copia o resultado da publicação
COPY --from=build /app/out .

# Expõe a porta usada pela API
EXPOSE 80

# Define a URL que o ASP.NET Core escuta
ENV ASPNETCORE_URLS="http://+:80"

# Comando para rodar a API
ENTRYPOINT ["dotnet", "ProjetoEstadosIBGE.API.dll"]

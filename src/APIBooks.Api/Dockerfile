FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/APIBooks.Api/APIBooks.Api.csproj", "src/APIBooks.Api/"]
RUN dotnet restore "src/APIBooks.Api/APIBooks.Api.csproj"

COPY . .
WORKDIR "/src/src/APIBooks.Api"
RUN dotnet publish "APIBooks.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "APIBooks.Api.dll"]

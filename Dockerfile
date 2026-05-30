FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["MiniErp/MiniErp.csproj", "MiniErp/"]
RUN dotnet restore "MiniErp/MiniErp.csproj"
COPY . .
WORKDIR "/src/MiniErp"
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MiniErp.dll"]

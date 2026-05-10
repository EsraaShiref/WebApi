FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
      WORKDIR /src

      # Copy csproj and restore — separate layer for caching
      COPY ["WebApi.csproj", "./"]
      RUN dotnet restore "./WebApi.csproj"

      # Copy everything else and build for Release
      COPY . .
      RUN dotnet build "WebApi.csproj" -c Release -o /app/build

      # Stage 2: Publish
      FROM build AS publish
      RUN dotnet publish "WebApi.csproj" -c Release -o /app/publish --no-restore

      # Stage 3: Runtime (final, smallest image)
      FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
      WORKDIR /app


      EXPOSE 8080

      ENV ASPNETCORE_URLS=http://+:8080
      ENV ASPNETCORE_ENVIRONMENT=Production

      COPY --from=publish /app/publish .
      ENTRYPOINT ["dotnet", "WebApi.dll"]
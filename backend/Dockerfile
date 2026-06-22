FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Copy solution and project files
COPY *.sln ./
COPY SportsPlatform.Auth.Api/*.csproj ./SportsPlatform.Auth.Api/
COPY SportsPlatform.Auth.Core/*.csproj ./SportsPlatform.Auth.Core/
COPY SportsPlatform.Auth.Infrastructure/*.csproj ./SportsPlatform.Auth.Infrastructure/

# Restore dependencies
RUN dotnet restore

# Copy all the source code
COPY . ./

# Publish
WORKDIR /app/SportsPlatform.Auth.Api
RUN dotnet publish -c Release -o /app/publish

# Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Install poppler-utils for pdftotext (required by MatchStatsPdfController)
RUN apt-get update \
    && apt-get install -y --no-install-recommends poppler-utils \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "SportsPlatform.Auth.Api.dll"]

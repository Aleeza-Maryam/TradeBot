# Stage 1: Build
FROM mcr.microsoft.com/dotnet/framework/sdk:4.8 AS build

WORKDIR /src

# Project file copy karo
COPY TradeBot.csproj .
COPY packages.config .

# NuGet packages restore karo
RUN nuget restore TradeBot.csproj

# Saara code copy karo
COPY . .

# Release mode mein build karo
RUN msbuild TradeBot.csproj /p:Configuration=Release /p:OutputPath=/app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/framework/runtime:4.8 AS runtime

WORKDIR /app

# Build se files copy karo
COPY --from=build /app/publish .

# Reports folder banao
RUN mkdir reports

# App start karo
ENTRYPOINT ["TradeBot.exe"]
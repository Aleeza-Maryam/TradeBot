# .NET Framework 4.7.2 Windows Container
FROM mcr.microsoft.com/dotnet/framework/sdk:4.7.2-windowsservercore-ltsc2019 AS build

WORKDIR /src

COPY packages.config .
COPY TradeBot.csproj .

RUN nuget restore TradeBot.csproj

COPY . .

RUN msbuild TradeBot.csproj /p:Configuration=Release /p:OutputPath=C:\app\publish

FROM mcr.microsoft.com/dotnet/framework/runtime:4.7.2-windowsservercore-ltsc2019 AS runtime

WORKDIR /app

COPY --from=build C:\app\publish .

RUN mkdir reports

ENTRYPOINT ["TradeBot.exe"]
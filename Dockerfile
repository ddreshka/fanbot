FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY TelegramBot.csproj ./
RUN dotnet restore ./TelegramBot.csproj

COPY . ./
RUN dotnet publish ./TelegramBot.csproj -c Release -o /out /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final
WORKDIR /opt/bot

COPY --from=build /out ./

ENV DOTNET_EnableDiagnostics=0
ENTRYPOINT ["dotnet", "/opt/bot/TelegramBot.dll"]

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS base

WORKDIR /app

COPY . .

RUN dotnet restore

RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime

WORKDIR /app

COPY --from=base /app/out .

ENTRYPOINT ["dotnet", "MachineOverlordsChat.dll"]
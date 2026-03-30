FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS deps
ARG platform=linux-x64
WORKDIR /app
COPY ./nuget.config /root/.nuget/NuGet/NuGet.Config
COPY src/Ingestion.Worker/*.csproj ./Ingestion.Worker/
RUN dotnet restore -r ${platform} "./Ingestion.Worker/Ingestion.Worker.csproj"

FROM deps AS build
ARG platform=linux-x64
COPY src/ .
WORKDIR "/app/."
RUN dotnet build "./Ingestion.Worker/Ingestion.Worker.csproj" -c Release --no-restore -r ${platform}

FROM build AS publish
RUN dotnet publish "./Ingestion.Worker/Ingestion.Worker.csproj" -c Release --no-restore -r ${platform} -o /app/publish

FROM base AS final
ENV ASPNETCORE_URLS=http://*:5000
WORKDIR /app
COPY --from=publish /app/publish .
RUN chgrp -R 0 . && chmod -R g=u .
ENTRYPOINT ["dotnet", "Ingestion.Worker.dll"]

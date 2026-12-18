FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Lernzeit.Api/Lernzeit.Api.csproj Lernzeit.Api/
RUN dotnet restore Lernzeit.Api/Lernzeit.Api.csproj

COPY Lernzeit.Api/ Lernzeit.Api/
RUN dotnet publish Lernzeit.Api/Lernzeit.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Lernzeit.Api.dll"]
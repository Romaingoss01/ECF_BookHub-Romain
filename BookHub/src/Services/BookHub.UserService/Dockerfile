FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Shared/BookHub.Shared Shared/BookHub.Shared

COPY Services/BookHub.UserService Services/BookHub.UserService

WORKDIR /src/Services/BookHub.UserService
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BookHub.UserService.dll"]

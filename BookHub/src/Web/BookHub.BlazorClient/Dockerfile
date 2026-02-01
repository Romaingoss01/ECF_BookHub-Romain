FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Shared/BookHub.Shared Shared/BookHub.Shared

COPY Web/BookHub.BlazorClient Web/BookHub.BlazorClient

WORKDIR /src/Web/BookHub.BlazorClient
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM nginx:alpine
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY Web/BookHub.BlazorClient/nginx.conf /etc/nginx/conf.d/default.conf

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/Rivalscope.BlazorUi/Rivalscope.BlazorUi.csproj -c Release -o /app/wwwroot

FROM nginx:alpine AS runtime
COPY --from=build /app/wwwroot/wwwroot /usr/share/nginx/html
COPY --from=build /app/wwwroot/web.config /etc/nginx/nginx.conf
EXPOSE 80

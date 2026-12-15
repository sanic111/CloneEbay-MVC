# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore CloneEbay.Web/CloneEbay.Web.csproj
RUN dotnet publish CloneEbay.Web/CloneEbay.Web.csproj -c Release -o /app/publish --no-restore

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
# writable folders: logs, uploaded avatars, shared data-protection keys
RUN mkdir -p /app/logs /app/wwwroot/uploads/avatars /keys \
 && chown -R app:app /app/logs /app/wwwroot/uploads /keys
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "CloneEbay.Web.dll"]

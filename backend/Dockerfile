FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY nuget.config ./
COPY . .

ARG PROJECT_PATH
RUN test -n "$PROJECT_PATH" && dotnet restore "$PROJECT_PATH"
RUN dotnet publish "$PROJECT_PATH" --configuration Release --output /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ARG APP_DLL
ENV APP_DLL=$APP_DLL
COPY --from=build /app/publish .
ENTRYPOINT ["sh", "-c", "dotnet \"$APP_DLL\""]

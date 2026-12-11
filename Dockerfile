FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY LeaveFlow.sln ./
COPY src/LeaveFlow.Api/LeaveFlow.Api.csproj src/LeaveFlow.Api/
COPY tests/LeaveFlow.Tests/LeaveFlow.Tests.csproj tests/LeaveFlow.Tests/
RUN dotnet restore

COPY . .
RUN dotnet publish src/LeaveFlow.Api/LeaveFlow.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LeaveFlow.Api.dll"]

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY SultanaStaffPlanner.sln ./
COPY src/SultanaStaffPlanner.Domain/SultanaStaffPlanner.Domain.csproj src/SultanaStaffPlanner.Domain/
COPY src/SultanaStaffPlanner.Application/SultanaStaffPlanner.Application.csproj src/SultanaStaffPlanner.Application/
COPY src/SultanaStaffPlanner.Infrastructure/SultanaStaffPlanner.Infrastructure.csproj src/SultanaStaffPlanner.Infrastructure/
COPY src/SultanaStaffPlanner.Api/SultanaStaffPlanner.Api.csproj src/SultanaStaffPlanner.Api/
RUN dotnet restore src/SultanaStaffPlanner.Api/SultanaStaffPlanner.Api.csproj

COPY . .
RUN dotnet publish src/SultanaStaffPlanner.Api/SultanaStaffPlanner.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SultanaStaffPlanner.Api.dll"]

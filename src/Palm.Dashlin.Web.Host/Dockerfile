FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/Palm.Dashlin.Web.Host/Palm.Dashlin.Web.Host.csproj", "src/Palm.Dashlin.Web.Host/"]
COPY ["src/Palm.Dashlin.Web.Core/Palm.Dashlin.Web.Core.csproj", "src/Palm.Dashlin.Web.Core/"]
COPY ["src/Palm.Dashlin.Application/Palm.Dashlin.Application.csproj", "src/Palm.Dashlin.Application/"]
COPY ["src/Palm.Dashlin.Core/Palm.Dashlin.Core.csproj", "src/Palm.Dashlin.Core/"]
COPY ["src/Palm.Dashlin.EntityFrameworkCore/Palm.Dashlin.EntityFrameworkCore.csproj", "src/Palm.Dashlin.EntityFrameworkCore/"]
WORKDIR "/src/src/Palm.Dashlin.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/Palm.Dashlin.Web.Host", "src/Palm.Dashlin.Web.Host"]
COPY ["src/Palm.Dashlin.Web.Core", "src/Palm.Dashlin.Web.Core"]
COPY ["src/Palm.Dashlin.Application", "src/Palm.Dashlin.Application"]
COPY ["src/Palm.Dashlin.Core", "src/Palm.Dashlin.Core"]
COPY ["src/Palm.Dashlin.EntityFrameworkCore", "src/Palm.Dashlin.EntityFrameworkCore"]
WORKDIR "/src/src/Palm.Dashlin.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "Palm.Dashlin.Web.Host.dll"]

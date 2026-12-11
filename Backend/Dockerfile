FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app
COPY ./src/Api/Api.csproj ./src/Api/
COPY ./src/DataAccess/DataAccess.csproj ./src/DataAccess/
COPY ./src/Domain/Domain.csproj ./src/Domain/
COPY ./src/DTO/DTO.csproj ./src/DTO/
COPY ./src/DependencyInjection/DependencyInjection.csproj ./src/DependencyInjection/
COPY ./src/Services/Services.csproj ./src/Services/
COPY ./src/Exceptions/Exceptions.csproj ./src/Exceptions/

RUN dotnet restore ./src/Api/Api.csproj

COPY ./src ./src

RUN dotnet publish ./src/Api/Api.csproj -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app
COPY --from=build /app/out .

EXPOSE 8080

ENTRYPOINT ["dotnet", "Api.dll"]


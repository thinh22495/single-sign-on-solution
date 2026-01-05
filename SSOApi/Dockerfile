FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build

RUN mkdir /app

COPY SSOApi/SSOApi.csproj /app/SSOApi/SSOApi.csproj

COPY Models/Models.csproj /app/Models/Models.csproj

COPY Repositories/Repositories.csproj /app/Repositories/Repositories.csproj

#COPY Services/Services.csproj /app/Services/Services.csproj

COPY Utilities/Utilities.csproj /app/Utilities/Utilities.csproj

WORKDIR /app

RUN dotnet restore SSOApi/SSOApi.csproj --disable-parallel

COPY . /app/

WORKDIR /app/SSOApi/

RUN dotnet publish SSOApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime

RUN mkdir /app
WORKDIR /app
COPY --from=build /app/publish .


EXPOSE 80

ENTRYPOINT [ "dotnet","SSOApi.dll" ]
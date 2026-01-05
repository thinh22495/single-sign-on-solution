FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build

RUN mkdir /app

COPY SSO/SSO.csproj /app/SSO/SSO.csproj

COPY Models/Models.csproj /app/Models/Models.csproj

COPY Repositories/Repositories.csproj /app/Repositories/Repositories.csproj

#COPY Services/Services.csproj /app/Services/Services.csproj

COPY Utilities/Utilities.csproj /app/Utilities/Utilities.csproj

WORKDIR /app

RUN dotnet restore SSO/SSO.csproj --disable-parallel

COPY . /app/

WORKDIR /app/SSO/

RUN dotnet publish SSO.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime

RUN mkdir /app
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80

EXPOSE 443

ENTRYPOINT [ "dotnet","SSO.dll" ]
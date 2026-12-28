FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["BenmansourHassaniYahya_MVC/BenmansourHassaniYahya_MVC.csproj", "BenmansourHassaniYahya_MVC/"]
RUN dotnet restore "BenmansourHassaniYahya_MVC/BenmansourHassaniYahya_MVC.csproj"

COPY . .
RUN dotnet publish "BenmansourHassaniYahya_MVC/BenmansourHassaniYahya_MVC.csproj" \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development

EXPOSE 8080

ENTRYPOINT ["dotnet", "BenmansourHassaniYahya_MVC.dll"]

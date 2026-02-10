FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["OrderGenerator.API/OrderGenerator.API.csproj", "OrderGenerator.API/"]
RUN dotnet restore "OrderGenerator.API/OrderGenerator.API.csproj"
COPY . .
RUN dotnet build "OrderGenerator.API/OrderGenerator.API.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/aspnet:8.0
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/build .
EXPOSE 5000 5001
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "OrderGenerator.API.dll"]

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["OrderAccumulator/OrderAccumulator.csproj", "OrderAccumulator/"]
RUN dotnet restore "OrderAccumulator/OrderAccumulator.csproj"
COPY . .
RUN dotnet build "OrderAccumulator/OrderAccumulator.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/runtime:8.0
RUN apt-get update && apt-get install -y netcat-traditional && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/build .
EXPOSE 9898
ENTRYPOINT ["dotnet", "OrderAccumulator.dll"]

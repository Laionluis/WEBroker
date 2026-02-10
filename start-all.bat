@echo off
echo Starting OrderAccumulator...
cd OrderAccumulator
start dotnet run --configuration Release
cd ..

timeout /t 2

echo Starting OrderGenerator.API...
cd OrderGenerator.API
start dotnet run --configuration Release
cd ..

timeout /t 2

echo Starting Frontend...
cd frontend
start npm start
cd ..

echo All services started!
pause

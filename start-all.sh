#!/bin/bash

echo "Starting OrderAccumulator..."
cd OrderAccumulator
dotnet run --configuration Release &
ACCUMULATOR_PID=$!
cd ..

sleep 2

echo "Starting OrderGenerator.API..."
cd OrderGenerator.API
dotnet run --configuration Release &
GENERATOR_PID=$!
cd ..

sleep 2

echo "Starting Frontend..."
cd frontend
npm start &
FRONTEND_PID=$!
cd ..

echo "All services started!"
echo "Press Ctrl+C to stop all services"

wait

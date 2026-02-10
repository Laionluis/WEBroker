#!/bin/bash

echo ""
echo "===== WebBroker Docker Setup ====="
echo ""

echo "Verificando Docker..."
if ! command -v docker &> /dev/null; then
    echo "[ERROR] Docker não está instalado"
    exit 1
fi
echo "[OK] Docker encontrado"

echo ""
echo "Verificando Docker Compose..."
if ! command -v docker-compose &> /dev/null; then
    echo "[ERROR] Docker Compose não está instalado"
    exit 1
fi
echo "[OK] Docker Compose encontrado"

echo ""
echo "Construindo imagens..."
docker-compose build
if [ $? -ne 0 ]; then
    echo "[ERROR] Erro ao construir imagens"
    exit 1
fi
echo "[OK] Imagens construidas com sucesso"

echo ""
echo "Iniciando containers..."
docker-compose up -d
if [ $? -ne 0 ]; then
    echo "[ERROR] Erro ao iniciar containers"
    exit 1
fi
echo "[OK] Containers iniciados"

echo ""
echo "Aguardando health checks..."
sleep 10

echo ""
echo "Verificando status..."
docker-compose ps

echo ""
echo "===== WebBroker está rodando ====="
echo ""
echo "URLs:"
echo "  Frontend:   http://localhost:3000"
echo "  API:        http://localhost:5000"
echo "  Swagger:    http://localhost:5000/swagger"
echo ""
echo "Para ver logs: docker-compose logs -f"
echo "Para parar: docker-compose down"
echo ""

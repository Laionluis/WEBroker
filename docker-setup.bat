@echo off
REM Script de teste e build do Docker Compose

echo.
echo ===== WebBroker Docker Setup =====
echo.

echo Verificando Docker...
docker --version > nul 2>&1
if errorlevel 1 (
    echo [ERROR] Docker nao esta instalado ou nao esta no PATH
    exit /b 1
)
echo [OK] Docker encontrado

echo.
echo Verificando Docker Compose...
docker-compose --version > nul 2>&1
if errorlevel 1 (
    echo [ERROR] Docker Compose nao esta instalado
    exit /b 1
)
echo [OK] Docker Compose encontrado

echo.
echo Construindo imagens...
docker-compose build
if errorlevel 1 (
    echo [ERROR] Erro ao construir imagens
    exit /b 1
)
echo [OK] Imagens construidas com sucesso

echo.
echo Iniciando containers...
docker-compose up -d
if errorlevel 1 (
    echo [ERROR] Erro ao iniciar containers
    exit /b 1
)
echo [OK] Containers iniciados

echo.
echo Aguardando health checks...
timeout /t 10 /nobreak

echo.
echo Verificando status...
docker-compose ps

echo.
echo ===== WebBroker está rodando =====
echo.
echo URLs:
echo   Frontend:   http://localhost:3000
echo   API:        http://localhost:5000
echo   Swagger:    http://localhost:5000/swagger
echo.
echo Para ver logs: docker-compose logs -f
echo Para parar: docker-compose down
echo.
pause

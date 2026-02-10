# WebBroker - Order Generator e Order Accumulator

Sistema de geração e acumulação de ordens usando protocolo FIX 4.4.

## Arquitetura

- **OrderGenerator.API**: API em .NET 8 que expõe endpoints REST para criar ordens
- **OrderAccumulator**: Aplicação console em .NET 8 que recebe ordens via FIX e gerencia exposição
- **frontend**: Aplicação React para interface do usuário

## Pré-requisitos

### Opção 1: Docker (Recomendado)
- Docker
- Docker Compose

### Opção 2: Local
- .NET 8 SDK
- Node.js 16+ e npm
- Visual Studio Code ou Visual Studio

## Instalação & Execução

### Com Docker Compose

```bash
docker-compose up -d
```

Acesse:
- Frontend: http://localhost:3000
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

### Sem Docker (Local)

1. Restaurar dependências .NET:
```bash
cd "c:\Users\laion.ferreira\Desktop\Projetos 2.0\WEBroker\Front"
dotnet restore
```

2. Instalar dependências Node:
```bash
cd frontend
npm install
```

3. Iniciar OrderAccumulator (Terminal 1):
```bash
cd OrderAccumulator
dotnet run
```

4. Iniciar OrderGenerator.API (Terminal 2):
```bash
cd OrderGenerator.API
dotnet run
```

5. Iniciar Frontend (Terminal 3):
```bash
cd frontend
npm start
```
Em outro terminal:
```bash
cd frontend
npm start
```

A aplicação estará disponível em `http://localhost:3000`.

## Funcionalidades

### OrderGenerator
- Formulário web para criar ordens
- Campos: Símbolo, Lado, Quantidade, Preço
- Validações de entrada:
  - Símbolo: PETR4, VALE3 ou VIIA4
  - Lado: Compra ou Venda
  - Quantidade: 1 a 99.999
  - Preço: 0.01 a 999.99 (múltiplo de 0.01)
- Exibição de histórico de ordens
- Interface responsiva

### OrderAccumulator
- Recebe ordens via protocolo FIX 4.4
- Calcula exposição financeira por símbolo
- Fórmula de exposição:
  - Exposição = Σ(preço × quantidade executada) de compras - Σ(preço × quantidade executada) de vendas
- Limite de exposição por símbolo: R$ 100.000.000
- Rejeita ordens que ultrapassam o limite em valor absoluto
- Responde com ExecutionReport (ExecType = 0 para New, 8 para Rejected)

## Protocolo FIX

Versão: 4.4

### Comunicação
- Cliente: OrderGenerator.API (SocketClient)
- Servidor: OrderAccumulator (SocketListener)
- Porta: 9898
- Protocolo: TCP/IP

### Mensagens

#### NewOrderSingle (Campo 35=D)
- 11: ClOrdID
- 55: Symbol
- 54: Side (1=Buy, 2=Sell)
- 38: OrderQty
- 44: Price

#### ExecutionReport (Campo 35=8)
- 37: OrderID
- 11: ClOrdID
- 39: OrdStatus (0=New, 8=Rejected)
- 150: ExecType

## Endpoints API

### POST /api/orders/send
Envia uma ordem para o OrderAccumulator.

**Request:**
```json
{
  "symbol": "PETR4",
  "side": "Compra",
  "quantity": 100,
  "price": 10.50
}
```

**Response Success:**
```json
{
  "success": true,
  "message": "Order accepted",
  "orderId": "ORD123456",
  "execType": "0",
  "status": "New"
}
```

**Response Rejected:**
```json
{
  "success": false,
  "message": "Order rejected",
  "orderId": "ORD123456",
  "execType": "8",
  "status": "Rejected"
}
```

## Validações

### OrderGenerator (Frontend + API)
- Símbolo obrigatório e válido
- Lado obrigatório
- Quantidade: inteiro positivo, menor que 100.000
- Preço: decimal positivo, múltiplo de 0.01, menor que 1.000

### OrderAccumulator
- Exposição por símbolo limitada a R$ 100.000.000
- Compras aumentam exposição (+)
- Vendas diminuem exposição (-)
- Rejeição automática ao ultrapassar limite

## Tecnologias Utilizadas

- **Backend**: C# .NET 8.0
- **Frontend**: React 18
- **Protocolo**: FIX 4.4 (implementação customizada em .NET)
- **HTTP**: ASP.NET Core
- **Cliente HTTP Frontend**: Axios

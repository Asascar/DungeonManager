#!/bin/bash

echo "🚀 Iniciando Dungeon Manager..."

# Verificar se o .NET está instalado
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK não encontrado. Instalando..."
    curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel LTS
    export PATH="$PATH:/home/ubuntu/.dotnet"
fi

# Verificar se o Node.js está instalado
if ! command -v node &> /dev/null; then
    echo "❌ Node.js não encontrado. Instalando..."
    curl -fsSL https://deb.nodesource.com/setup_18.x | sudo -E bash -
    sudo apt-get install -y nodejs
fi

# Restaurar dependências do .NET
echo "📦 Restaurando dependências do .NET..."
cd src/DungeonManager.API
dotnet restore

# Restaurar dependências do Angular
echo "📦 Restaurando dependências do Angular..."
cd ../../client
npm install

# Iniciar o backend em background
echo "🔧 Iniciando backend..."
cd ../src/DungeonManager.API
dotnet run &
BACKEND_PID=$!

# Aguardar o backend iniciar
echo "⏳ Aguardando backend iniciar..."
sleep 10

# Iniciar o frontend
echo "🎨 Iniciando frontend..."
cd ../../client
npm start &
FRONTEND_PID=$!

echo "✅ Dungeon Manager iniciado!"
echo "🌐 Frontend: http://localhost:4200"
echo "🔧 Backend: https://localhost:7001"
echo "📚 Swagger: https://localhost:7001/swagger"
echo ""
echo "Pressione Ctrl+C para parar os serviços"

# Função para parar os serviços
cleanup() {
    echo "🛑 Parando serviços..."
    kill $BACKEND_PID 2>/dev/null
    kill $FRONTEND_PID 2>/dev/null
    exit 0
}

# Capturar Ctrl+C
trap cleanup SIGINT

# Aguardar
wait
#!/bin/bash
# Script para executar localmente (Linux/Mac)

echo "Iniciando serviços Docker..."
docker compose up -d

echo "Aguardando serviços iniciarem..."
sleep 30

echo "Serviços iniciados!"
echo "API disponível em: http://localhost:5000"
echo "Swagger UI: http://localhost:5000/swagger"
echo "RabbitMQ Management: http://localhost:15672 (guest/guest)"


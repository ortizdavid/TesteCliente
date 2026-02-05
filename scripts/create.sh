#!/bin/bash

echo "Enviando requisição POST para cadastrar cliente..."

curl -X POST http://localhost:5000/clientes \
-H "Content-Type: application/json" \
-d '{
    "nome": "David Ortiz",
    "email": "david.ortiz@exemplo.com"
}'

echo -e "\n\nTeste finalizado."
#!/bin/bash

echo "Enviando requisição GET para listar clientes..."

curl -X GET http://localhost:5000/clientes

echo -e "\n\nListagem concluída."
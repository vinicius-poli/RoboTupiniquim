# Jogo Dos Dados


## Introdução

O Robô Tupiniquim é um programa baseado em coordenadas cartesianas onde o usuário irá inserir as coordenadas iniciais do robô e posteriormente o comando que deseja que o robô realize.

Instruções

1. O usuário insere as coordenadas iniciais do robô separadas por espaço: (Posição no eixo X) (Posição no eixo Y) (Direção do Robô), ex.: 2 1 N
2. Em seguida o usuário escolhe o comando que o robo irá realizar, ex.:MEMDME
3. O programa retornará com a posição final após o comando.

## Como utilizar

1. Clone o repositório ou baixe o código fonte.
2. Abra o terminal ou o prompt de comando e navegue até a pasta raiz
3. Utilize o comando abaixo para restaurar as dependências do projeto.

   ```
   dotnet restore
   ```

4. Para executar o projeto compilando em tempo real

   ```
   dotnet run --project RoboTupiniquim.ConsoleApp
   ```

## Requisitos

- .NET 10.0 SDK
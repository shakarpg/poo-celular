# Desafio: Sistema de Celulares (POO em C#)

Este projeto é a solução para o desafio **Programação Orientada a Objetos** da trilha .NET da DIO.

## Objetivo
Modelar um sistema que representa diferentes celulares utilizando abstração, herança e polimorfismo.

## Estrutura do projeto
- **Smartphone.cs**: classe abstrata base, define as propriedades e métodos comuns.
- **Nokia.cs**: classe derivada de `Smartphone`, implementa a instalação de aplicativos via Nokia Store.
- **Iphone.cs**: classe derivada de `Smartphone`, implementa a instalação de aplicativos via App Store.
- **Program.cs**: realiza testes instanciando `Nokia` e `Iphone`.

## Regras
1. `Smartphone` é **abstrata** e não pode ser instanciada.
2. `Nokia` e `Iphone` herdam de `Smartphone` e sobrescrevem o método `InstalarAplicativo`.
3. `Ligar` e `ReceberLigacao` são métodos comuns a todos os smartphones.

## Como executar
1. Tenha o SDK do .NET 6 ou superior instalado.
2. No diretório do projeto, rode:
   ```bash
   dotnet run
   ```

## Exemplo de saída
```
Testando Nokia:
Ligando...
Instalando aplicativo "WhatsApp" via Nokia Store no modelo Nokia 3310.

Testando iPhone:
Recebendo ligação...
Instalando aplicativo "Instagram" via App Store no modelo iPhone 14.
```

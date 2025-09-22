

-----

# Desafio de Projeto: Sistema de Gestão de Hotel em C\#

![Diagrama de classe estacionamento](diagrama_classe_hotel.png)

## 📄 Descrição

Este projeto é uma solução em C\# para um sistema de gestão de reservas de hotel, desenvolvido como desafio prático do bootcamp **Trilha .NET** da [Digital Innovation One (DIO)](https://www.dio.me/).

A aplicação simula o processo de reserva de uma suíte, permitindo o cadastro de hóspedes, a associação a uma suíte com capacidade específica, e o cálculo do valor total da estadia, aplicando regras de negócio como validação de capacidade e políticas de desconto.

## ✨ Funcionalidades Implementadas

  * **Cadastro de Hóspedes e Suíte:** Permite a criação de objetos que representam os hóspedes e a suíte escolhida.
  * **Criação de Reserva:** Relaciona uma lista de hóspedes e uma suíte a uma reserva com um número específico de dias.
  * **Validação de Capacidade:** O sistema impede que uma reserva seja criada se o número de hóspedes exceder a capacidade da suíte, lançando uma `Exception` para sinalizar a violação da regra de negócio.
  * **Cálculo do Valor Total:** O método `CalcularValorDiaria` calcula o custo total da estadia multiplicando o número de dias reservados pelo valor da diária da suíte.
  * **Política de Desconto:** Para incentivar estadias mais longas, o sistema aplica um **desconto de 10%** sobre o valor total para reservas de 10 dias ou mais.

## 🛠️ Conceitos e Tecnologias Aplicadas

Este desafio permitiu aplicar conhecimentos fundamentais da linguagem C\# e do ecossistema .NET, incluindo:

  * **Programação Orientada a Objetos (POO):** Utilização de Classes e Objetos (`Pessoa`, `Suite`, `Reserva`) para modelar o domínio do problema.
  * **Encapsulamento:** Proteção e controle do estado dos objetos através de propriedades e métodos.
  * **Coleções:** Uso de `List<T>` para gerir a coleção de hóspedes de uma reserva.
  * **Tratamento de Exceções:** Lançamento de `Exception` para sinalizar falhas na validação das regras de negócio.
  * **Lógica Condicional:** Uso de estruturas `if/else` para implementar as políticas de validação e desconto.

## 🏛️ Diagrama de Classes

O modelo de classes foi estruturado da seguinte forma para representar as entidades e seus relacionamentos:

## 🚀 Como Executar o Projeto

1.  **Clone o repositório:**

    ```bash
    git clone https://seurepositorio.com/link-para-o-projeto.git
    ```

2.  **Navegue até a pasta do projeto:**

    ```bash
    cd nome-da-pasta-do-projeto
    ```

3.  **Execute a aplicação:**
    O projeto pode ser executado utilizando o .NET CLI. O comando abaixo irá compilar e iniciar a aplicação.

    ```bash
    dotnet run
    ```

-----

*Feito com base no desafio de projeto da trilha .NET da DIO.*




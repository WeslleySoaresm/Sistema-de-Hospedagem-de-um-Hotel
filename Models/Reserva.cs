using System;
using System.Collections.Generic;

namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }
        public Suite Suite { get; set; }
        public int DiasReservados { get; set; }

        public Reserva() { }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            // Verifica se a suíte foi definida antes de cadastrar hóspedes.
            if (Suite == null)
            {
                throw new InvalidOperationException("É necessário cadastrar uma suíte antes de adicionar os hóspedes.");
            }
            
            // Verifica se a capacidade da suíte é maior ou igual ao número de hóspedes.
            if (Suite.Capacidade >= hospedes.Count) 
            {
                Hospedes = hospedes;
            }
            else
            {
                // Retorna uma exceção caso a capacidade seja menor que o número de hóspedes.
                throw new Exception($"A capacidade da suíte ({Suite.Capacidade}) é menor que o número de hóspedes ({hospedes.Count}).");
            }
        }


            //Métado cadastrar Suite 
        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

            //Obtento quantidade de Hospedes 
        public int ObterQuantidadeHospedes()
        {
            // Retorna a quantidade de hóspedes (propriedade Hospedes).
            // Usamos .Count para obter o número de elementos na lista.
            // O '?? 0' garante que se a lista for nula, o retorno seja 0.
            return Hospedes?.Count ?? 0;  //"Tente obter a contagem de hóspedes, mas se a lista Hospedes nem sequer existir, não cause um erro; em vez disso, o resultado é null."
        }

        public decimal CalcularValorDiaria()
        {
            // Retorna o valor total da reserva.
            // Cálculo: DiasReservados X Suite.ValorDiaria
            decimal valorTotal = DiasReservados * Suite.ValorDiaria;

            // Regra: Caso os dias reservados sejam 10 ou mais, conceder um desconto de 10%.
            if (DiasReservados >= 10)
            {
                // Aplica o desconto de 10%. Multiplicar por 0.90m é o mesmo que subtrair 10%.
                // O 'm' no final indica que o número é do tipo decimal.
                valorTotal *= 0.90m;
            }

            return valorTotal;
        }
    }
}
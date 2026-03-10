using System;
using System.Collections.Generic;
using System.Text;

namespace aula_PW
{
    internal class prioritaria : envios
    {
        public double prioritario;
        public void envioPrioritario()
        {
            prioritario = Math.Round(((distancia * 10) + (peso / 10) / 0.5));
            Console.WriteLine("o valor a ser pago é" + prioritario + "reais");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace aula_PW
{
    internal class normal: envios
    {
        public double Norm;

        public void envioNorm()
        {
            Norm = Math.Round ((( distancia*10) + (peso/10) /2)); 
            Console.WriteLine(" o valor a ser pago é" + Norm );

        }
    }
}

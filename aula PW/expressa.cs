using System;
using System.Collections.Generic;
using System.Text;

namespace aula_PW
{
    internal class expressa : envios
    {
        public double expresso;

      public void envioExpresso()
        {
            expresso = Math.Round(((distancia * 10) + (peso / 10) / 1));
            Console.WriteLine("o valor a ser pago é" + expresso + "reais");
    }
    }
}

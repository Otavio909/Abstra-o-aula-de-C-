using System;
using System.Collections.Generic;
using System.Text;

namespace aula_PW
{
    internal class economico:envios
    {
        public double tara;
        
        public void envioEconomico()
        {
            tara = Math.Round(((distancia * 10) + (peso / 10)) / 3);
            Console.WriteLine("o valor a ser pago é:" + tara+" reais");
            
        }
    }
}

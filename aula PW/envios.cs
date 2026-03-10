using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace aula_PW
{
    internal class envios
    {
       
        public double peso;
        public string nome;
        public double distancia;
        public int dia, mes, ano;
       
        

        public void pedido()
        {
            Console.WriteLine("digite seu nome");
            nome=Console.ReadLine();

            Console.WriteLine("digite o peso do seu produto em gramas");
            peso= Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("digite a distancia em quîlometros que o produto irá percorrer");
            distancia=Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("digite o dia de envio");
           dia = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("digite o mes de envio");
            mes = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("digite o ano de envio");
            ano = Convert.ToInt16(Console.ReadLine());
        }
       public void id()
        {

        }

    }
}

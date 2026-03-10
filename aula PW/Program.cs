using aula_PW;
int opcao = 0;
Console.WriteLine("escolha uma opção de envio para seu pedido");
Console.WriteLine("1-ECONOMICO");
Console.WriteLine("2-NORMAL");
Console.WriteLine("3-EXPRESSO");
Console.WriteLine("4-PRIORITARIO");
opcao = Convert.ToInt32(Console.ReadLine());
if (opcao == 5)
{
    Console.WriteLine("OPÇÃO INVALIDA");
}

if (opcao == 1)
{
    economico produto = new economico();
    produto.pedido();
    produto.envioEconomico();
    Console.WriteLine("SEU PEDIDO FOI CADASTRADO DIA: "+ produto.dia + "/" + produto.mes + "/" + produto.ano);
}

if (opcao == 2) 
{ 
    normal produto = new normal();
    produto.pedido();
    produto.envioNorm();
    Console.WriteLine("seu pedido foi cadastrado dia" + produto.dia +"/" + produto.mes+"/" + produto.ano);
}
if (opcao == 3)
{
    expressa produto = new expressa();
    produto.pedido();           
    produto.envioExpresso();
    Console.WriteLine("seu pedido foi cadastrado dia" + produto.dia + "/" + produto.mes + "/" + produto.ano);
}
if (opcao == 4)
{
   prioritaria produto = new prioritaria();
    produto.pedido();
    produto.envioPrioritario();
    Console.WriteLine("seu pedido foi cadastrado dia" + produto.dia + "/" + produto.mes + "/" + produto.ano);
}

 
double sal; //sal é saldo
int ten; // número de tentativas
sal = 500;
ten = 0;
while (ten > 3);
{
    Console.WriteLine("lembre-se que o valor mínimo a ser retirado da sua conta deve ser maior que 10, digite o valor a ser retirado: "); // explicando as condições
    sal = double.Parse(Console.ReadLine());
}
if (sal > 10 & sal < 500) // o saque deve ser maior que 10 e menor que seu limite
{   
    Console.WriteLine("valor aprovado, faça a retirada aqui no nosso banco! :)"); // foi concluído com sucesso
}
else
{
    Console.WriteLine("valor indisponivel no momento, entre em contao com a nossa agencia  aumente seu limite"); // não deu ceto
}


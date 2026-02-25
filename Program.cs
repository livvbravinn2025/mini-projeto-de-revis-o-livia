//Parte 0
using System.ComponentModel;

string nome;
int moeda = 0;
int vidaI;
int VidaM = 10;
int turno = 1;
//parte4 
//array é uma bolsinha que guarda as coisinhas que a gente quer, coisas do mesmo tipo e tem um valor especifico de coisinhas que a gente pode guardar
string[] bolsinha = new string[67];
//lista é uma bolsinha que guarda as coisinhas do mesmo tipo sem valor especifico.
List<string> inventario = new List<string>();
//como adicinar coisnhias nas bolsinhas
bolsinha[10] = "gloss";
inventario.Add("pulseira");

Console.WriteLine("Qual é seu nome?");
nome = Console.ReadLine();

Console.WriteLine("Digite sua vida inicial(um valor de 1 a 10)");
vidaI = int.Parse(Console.ReadLine());

if (vidaI > 10)
{
    Console.WriteLine("Sua Vida Inicial é: 5");
    vidaI = 5;
}

else
{
    Console.WriteLine("Sua vida inicial é: " + vidaI);
}

Console.WriteLine("--NOME: " + nome + " --VIDA: " + vidaI + "/" + VidaM + " --MOEDAS: " + moeda + " --TURNO: " + turno);

//Parte 1
string escolha = "";


while (escolha != "4")
{
    Console.WriteLine("digite 1 para jogar 2 para creditos 3 para configurações 4 para loja ou 5 para inventário ou 6 para sair");
    escolha = Console.ReadLine();

    switch (escolha)
    {
        case "1":
            //Parte 2
            for (turno = 1; turno < 6; turno++)
            {
                Console.WriteLine("--NOME: " + nome + " --VIDA: " + vidaI + "/" + VidaM + " --MOEDAS: " + moeda + " --TURNO: " + turno);
                string acao = "";
                Console.WriteLine("digite um para atacar e dois para descansar");
                acao = Console.ReadLine();
                switch (acao)
                {
                    case "1":
                        if (turno % 2 == 0)
                        {
                            //projeto 3
                            Random rnd = new Random();
                            int sorte = rnd.Next(1, 100);
                            vidaI--;
                            if (sorte >= 1 && sorte < 60)
                            {
                                Console.WriteLine("voce explorou e ganhou um real e perdeu uma life");
                                moeda++;
                            }
                            else if (sorte >= 60 && sorte < 90)
                            {
                                Console.WriteLine("se deu mal perdeu mais um");
                                vidaI--;
                            }
                            else
                            {
                                //Projeto 4
                                Console.WriteLine("voce ganhou uma poção");
                                inventario.Add("Poção");
                            }

                        }
                        else
                        {
                            moeda++;
                            Console.WriteLine("voce ganhou um real");

                        }
                        break;
                    case "2":
                        Console.WriteLine("voce descansou e ganhou um de life");
                        vidaI++;
                        if (vidaI >= VidaM)
                        {
                            vidaI = VidaM;
                        }
                        break;
                    default:
                        Console.WriteLine("voce errou escolhe dnv");
                        break;
                }
            }
            break;
        case "2":
            Console.WriteLine("duda que fez o jogo");
            break;
        case "3":
            Console.WriteLine("tela em progresso");
            break;
        case "4":
            Console.WriteLine("loja----- [1] comprar poção (3 moedas) [2] comprar vida maxima (5 moedas) [3] sair");
            string loja = Console.ReadLine();
            switch (loja)
            {
                case "1":
                    if (moeda > 2)
                    {
                        moeda = moeda - 3;
                        inventario.Add("poção");
                        Console.WriteLine("você comprou uma poção com sucesso");
                    }
                    else
                    {
                        Console.WriteLine("você não tem dinheiro  T-T");
                    }
                    break;
                case "2":
                    if (moeda > 4)
                    {
                        moeda -= 5;
                        VidaM++;
                        vidaI = VidaM;
                        Console.WriteLine("você comprou uma vida a mais. POGGG");
                    }
                    else
                    {
                        Console.WriteLine("você não tem dinheiro tananã");

                    }
                    break;
                case "3":
                    Console.WriteLine("você saiu da loja.");
                    break;
                default:
                    Console.WriteLine("você saiu da loja.");
                    break;
            }
            break;
        case "5":
            int index = 0;
            Console.WriteLine("inventário:");
            foreach (string item in inventario)
            {
                index++;
                Console.WriteLine(index + " - " + item);
            }
            break;


        case "6":
            Console.WriteLine("voce saiu do jogo");
            break;
        default:
            Console.WriteLine("digite um numero valido");
            break;


    }
}
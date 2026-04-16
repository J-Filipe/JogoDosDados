using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        const int limite = 30;
        const int bonus = 3;
        const int recuo = 2;

        while (true)
        {
            int posJ = 0;
            int posPc = 0;

            while (true)
            {
                posJ = RodadaJ(posJ, limite, bonus, recuo);

                MsgJ(posJ, limite);

                if (posJ >= limite)
                    break;

                posPc = RodadaPc(posPc, limite, bonus, recuo);

                MsgPc(posPc, limite);

                if (posPc >= limite)
                    break;
            }

            Console.WriteLine("--------------------------------------");
            Console.Write("Continuar? (s/N): ");
            string op = Console.ReadLine()?.ToUpper();

            if (op != "S")
                break;
        }
    }

    static int RodadaJ(int posJ, int limite, int bonus, int recuo)
    {
        Console.Clear();
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Jogo");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Jogador");
        Console.WriteLine("--------------------------------------");

        Console.Write("ENTER para jogar...");
        Console.ReadLine();

        int dado = RandomNumberGenerator.GetInt32(1, 7);

        posJ += dado;

        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Saiu: " + dado);
        Console.WriteLine("--------------------------------------");

        Console.WriteLine("Posição: " + posJ + " de " + limite);

        if (posJ == 5 || posJ == 10 || posJ == 15 || posJ == 25)
        {
            Console.WriteLine("\nAvançou + " + bonus);
            posJ += bonus;
            Console.WriteLine("Posição: " + posJ);
        }
        else if (posJ == 7 || posJ == 13 || posJ == 20)
        {
            Console.WriteLine("\nVoltou - " + recuo);
            posJ -= recuo;
            if (posJ < 0) posJ = 0;
            Console.WriteLine("Posição: " + posJ);
        }

        if (dado == 6)
        {
            Console.WriteLine("\nTirou 6, joga de novo");
            Console.ReadLine();
            return RodadaJ(posJ, limite, bonus, recuo);
        }

        return posJ;
    }

    static void MsgJ(int posJ, int limite)
    {
        if (posJ >= limite)
        {
            Console.WriteLine("Você ganhou!");
            Console.WriteLine("--------------------------------------");
            Console.Write("ENTER...");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("--------------------------------------");
            Console.Write("ENTER...");
            Console.ReadLine();
        }
    }

    static int RodadaPc(int posPc, int limite, int bonus, int recuo)
    {
        Console.Clear();
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Jogo");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Computador");

        int dado = RandomNumberGenerator.GetInt32(1, 7);

        posPc += dado;

        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Saiu: " + dado);
        Console.WriteLine("--------------------------------------");

        Console.WriteLine("Posição: " + posPc + " de " + limite);

        if (posPc == 5 || posPc == 10 || posPc == 15 || posPc == 25)
        {
            Console.WriteLine("\nAvançou + " + bonus);
            posPc += bonus;
            Console.WriteLine("Posição: " + posPc);
        }
        else if (posPc == 7 || posPc == 13 || posPc == 20)
        {
            Console.WriteLine("\nVoltou - " + recuo);
            posPc -= recuo;
            if (posPc < 0) posPc = 0;
            Console.WriteLine("Posição: " + posPc);
        }

        if (dado == 6)
        {
            Console.WriteLine("\nPC tirou 6, joga de novo");
            Console.ReadLine();
            return RodadaPc(posPc, limite, bonus, recuo);
        }

        return posPc;
    }

    static void MsgPc(int posPc, int limite)
    {
        if (posPc >= limite)
        {
            Console.WriteLine("Computador ganhou!");
            Console.WriteLine("--------------------------------------");
            Console.Write("ENTER...");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("--------------------------------------");
            Console.Write("ENTER...");
            Console.ReadLine();
        }
    }
}
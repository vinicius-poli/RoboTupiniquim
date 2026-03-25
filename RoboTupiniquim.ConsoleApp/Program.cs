using System.Runtime.InteropServices;

namespace RoboTupiniquim.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {   
        Console.Clear();
        Console.WriteLine("------------------");
        Console.WriteLine("Robô Tupiniquim");
        Console.WriteLine("------------------");
        Console.Write("Digite as coordenadas iniciais do robô:");
        string? coordenadas = Console.ReadLine();

        string[] partes = (coordenadas ?? "").Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);

        int x = int.Parse(partes[0]);
        int y = int.Parse(partes[1]);
        string direcao = partes[2].ToUpper();

        Console.WriteLine(x);
        Console.WriteLine(y);
        Console.WriteLine(direcao);

        Console.WriteLine("Digite o comando que deseja executar:");
        Console.WriteLine("M - Mover para frente");
        Console.WriteLine("E - Girar 90 para a esquerda");
        Console.WriteLine("D - Girar 90 para a direita");
        string? comando = Console.ReadLine();
        
        foreach (char acao in (comando ?? "").ToUpper())
        {
            if (acao == 'E')
            {
                if (direcao == "N") direcao = "O";
                else if (direcao == "O") direcao = "S";
                else if (direcao == "S") direcao = "L";
                else if (direcao == "L") direcao = "N";
            }
            else if (acao == 'D')
            {
                if (direcao == "N") direcao = "L";
                else if (direcao == "L") direcao = "S";
                else if (direcao == "S") direcao = "O";
                else if (direcao == "O") direcao = "N";
            }
            else if (acao == 'M')
            {
                if (direcao == "N") y++;
                else if (direcao == "S") y--;
                else if (direcao == "L") x++;
                else if (direcao == "O") x--;
            }
        }
    Console.WriteLine($"Posição final: {x} {y} {direcao}");
    }
}



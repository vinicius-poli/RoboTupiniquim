using System.Runtime.InteropServices;

namespace RoboTupiniquim.ConsoleApp;

static class Robo
{
    public static int x = 1; //int.Parse(partes[0]);
    public static int y = 2; //int.Parse(partes[1]);
    public static char direcao = 'N'; //partes[2].ToUpper();

    public static void Configurar(int px, int py, char dir)
    {
       x = px;
       y = py;
       direcao = dir; 
    }

    public static void ExecutarComando(string comando)
    {
        for (int contador = 0; contador < comando?.Length; contador++)
        {
            char acao = comando.ToUpper()[contador];

            if (acao == 'E')
                GirarParaEsquerda();
            
            else if (acao == 'D')
                GirarParaDireita();
            
            else if (acao == 'M')
            {
                Avancar();
            }
        }
    }

    public static void GirarParaEsquerda()
    {
        if (direcao == 'N') direcao = 'O';
        else if (direcao == 'O') direcao = 'S';
        else if (direcao == 'S') direcao = 'L';
        else if (direcao == 'L') direcao = 'N';       
    }

    public static void GirarParaDireita()
    {
        if (direcao == 'N') direcao = 'L';
        else if (direcao == 'L') direcao = 'S';
        else if (direcao == 'S') direcao = 'O';
        else if (direcao == 'O') direcao = 'N';
    }

    public static void Avancar()
    {
        if (direcao == 'N') y++;
        else if (direcao == 'S') y--;
        else if (direcao == 'L') x++;
        else if (direcao == 'O') x--;
    }
}

class Program
{
    static void Main(string[] args)
    {   
        Robo.Configurar(1 , 2 , 'N');

        Console.Clear();
        Console.WriteLine("------------------");
        Console.WriteLine("Robô Tupiniquim");
        Console.WriteLine("------------------");
        
        Console.WriteLine($"Posição Inicial: {Robo.x} {Robo.y} {Robo.direcao}");        

        
        Robo.ExecutarComando("DMDMDMDMDDM");
        
        Console.WriteLine($"Posição final: {Robo.x} {Robo.y} {Robo.direcao}");
    }
}



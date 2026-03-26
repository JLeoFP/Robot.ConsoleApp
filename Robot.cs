partial class Program
{
    static class Robot
    {   
        public static int x;
        public static int y;
        public static char direccion;
        public static void ExeComand(char[] comandosRecibidos)
        {   
            foreach (char comando in comandosRecibidos)
            {
                if(comando == 'M')
                {
                    Advance();
                }
                if(comando == 'D')
                {
                    MoveRight();
                }
                if(comando == 'E')
                {
                    MoveLeft();
                }
            }    
        }
        public static void LeerPosicion()
        {
            Console.WriteLine("Insira as coordenadas:");
            string? input = Console.ReadLine();
            string[] partes = input!.Split(' ');

            x = Convert.ToInt32(partes[0]);
            y = Convert.ToInt32(partes[1]);
            direccion = partes[2][0];
        }
        public static char[] LeerComandos()
        {
            Console.WriteLine("Insira os comandos de movimento (E, D, M):");
            string? comandos = Console.ReadLine();
            return comandos!.ToArray();
        }
        public static void Advance()
        {
            if(direccion == 'N') y++;
            else if(direccion == 'S') y--;
            else if(direccion == 'O') x--;
            else if(direccion == 'L') x++;
        }
        public static void MoveRight()
        {
            if(direccion == 'N') direccion ='L';
            else if(direccion == 'L') direccion ='S';
            else if(direccion == 'S') direccion ='O';
            else if(direccion == 'O') direccion ='N';
            
        }
        public static void MoveLeft()
        {
            if(direccion == 'N') direccion ='O';
            else if(direccion == 'O') direccion ='S';
            else if(direccion == 'S') direccion ='L';
            else if(direccion == 'L') direccion ='N';
            
        }
    }
}
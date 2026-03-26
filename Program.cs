partial class Program
{
    static void Main(string[] args)
    {

        Robot.LeerPosicion();
        char[] listComandos = Robot.LeerComandos();
        Robot.ExeComand(listComandos);

        Console.WriteLine($"Posição alcançada: {Robot.x} {Robot.y} {Robot.direccion}");
        Console.ReadLine();

    }
}
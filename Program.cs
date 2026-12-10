using System.Threading;

class Program
{
    static void Main()
    {
        Fullscreen.Toggle();
        
        Renderer3D.UseConsoleSize();
        new Game().Run();
    }
}
using System;

namespace OpenTKComputadora3D
{
    internal static class Program
    {
        [STAThread]
        [Obsolete]
        static void Main()
        {
            using var game = new Game(1280, 720, "Computadora 3D - OpenTK4");
            game.Run();
        }
    }
}

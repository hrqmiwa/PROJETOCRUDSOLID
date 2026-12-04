using System;

namespace ProjetoSOLID.view
{
    public class EntradaConsoleView : IEntradaView
    {
        public int? LerInteiro(string rotulo)
        {
            Console.Write(rotulo);
            return int.TryParse(Console.ReadLine(), out int valor) ? valor : (int?)null;
        }

        public void Limpar()
        {
            try { Console.Clear(); }
            catch (System.IO.IOException) { /* saída redirecionada: ignora */ }
        }

        public void Pausar()
        {
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");

            if (Console.IsInputRedirected)
                Console.ReadLine();
            else
                Console.ReadKey(true);
        }
    }
}

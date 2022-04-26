using System;

namespace Controle_de_permissao_de_usuario_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Processar();

            Console.ReadKey();
          }
        private static void Processar()
          {
            int Idade;
            Console.Write("Informe a sua idade: ");
            int.TryParse(Console.ReadLine(), out Idade);

            if (Idade >= 18)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Acesso permitido ");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Acesso negado");
            }

            
        }
    }
}

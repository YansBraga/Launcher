using System.IO;
using System.Reflection;

namespace Launcher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AbrirArquivo(CaminhoCorreto());            
        }

        private static string CaminhoCorreto()
        {
            string exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            Console.WriteLine(exePath);
            string pastaProjeto = Directory.GetParent(exePath).Parent.Parent.FullName;           

            using (StreamReader sr = File.OpenText($"{pastaProjeto}\\version.txt"))
            {
                return $"{pastaProjeto}\\{sr.ReadLine()}\\ListaExercícios02.pdf"; // Pensar em como mudar o nome do arquivo
            }
        }

        private static void AbrirArquivo(string caminho)
        {
            Console.WriteLine(caminho);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = caminho,
                UseShellExecute = true
            });
        }
    }
}

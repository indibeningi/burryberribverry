using FilesUpdaterLib;
using System.Diagnostics;

namespace FilesCompiler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Compiler.BrotliFile("C:\\Riot Games\\VALORANT\\VALORANT\\live\\ShooterGame\\Content\\Paks\\pakchunk10-WindowsClient.ucas", "C:\\Users\\Mrgaton\\Downloads\\zstd-v1.5.7-win64\\zstd-v1.5.7-win64\\output.file.br");


            //return;

            Console.WriteLine("FilesCompiler!!!!");

#if DEBUG
            args = ["compile", "..\\..\\..\\..\\FilesUpdater\\updater.config.ini", "C:\\Users\\Mrgaton\\Downloads\\Plants-vs-Zombies-GOTY-AtopGames.com\\Plants vs. Zombies GOTY Edition", "https://github.com/Mrgaton/Pvzvmacpm.git"];
            //args = ["git", "G:\\juegos\\CHUCHEL", "https://github.com/PayasoConEstilo/Chucklels.git"];
#endif

            Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
             
            if (args.Length > 0)
            {
                Console.WriteLine(@"Usage:
    compile 'configFile' 'pathToCompile' 'repoUrl'
    git  'filesDir' 'repoUrl'");

                if (string.Equals(args[0], "compile", StringComparison.InvariantCultureIgnoreCase))
                {
                    string path = Path.GetFullPath(args[1]);

                    Console.WriteLine("Config path: " + path);

                    UserConfigStruct.LoadFrom(File.ReadAllText(args[1]));

                    Console.WriteLine("Target Path: " + Path.GetFullPath(args[2]));

                    Compiler.Compile(args[2] ?? ".");

                    if (args.Length >= 4 && !string.IsNullOrEmpty(args[3]))
                    {
                        GitConfigure.SetupAndPushNewRepoHistory(Path.Combine(args[2], Utils.OutputFolder), args[3]);
                    }
                }
                else if (string.Equals(args[0], "git", StringComparison.InvariantCultureIgnoreCase))
                {
                    string path = Path.GetFullPath(args[1]);

                    GitConfigure.SetupAndPushNewRepoHistory(Path.Combine(path, Utils.OutputFolder), args[2]);

                    throw new Exception("Not working now");
                }
                else
                {
                    Console.WriteLine("Uknown argument :c");
                }
            }
        }
    }
}

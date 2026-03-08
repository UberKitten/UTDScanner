using CommandLine.Text;
using System;
using System.Linq;
using System.Threading;


namespace UTDScanner
{
    class Program
    {

        static void Main(string[] args)
        {
            var options = new Options();
            if (CommandLine.Parser.Default.ParseArguments(args, options))
            {
                Console.WriteLine("Startup at " + DateTime.Now.ToString());
                if (options.CheckAllFiles)
                {
                    Console.WriteLine("Checking all files");
                }
                Parser.Parse(options.CheckAllFiles);
            }
            else
            {
                Console.WriteLine(HelpText.AutoBuild(options));
            }
        }
    }
}

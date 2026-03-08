using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UTDScanner
{
    class Options
    {
        [Option('a',"allfiles", Required = false, DefaultValue = false, HelpText = "Whether to try to process all files or just the past three months")]
        public bool CheckAllFiles { get; set; }
    }
}

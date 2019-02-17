using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    public class edProcess
    {
        public int ProcNo { get; set; }
        public string ProcessName { get; set; }
        public string Flag { get; set; }
        public string ErrorMsg { get; set; }
        public string FullPath { get; set; }
        public string SourceFile { get; set; }
    }

    public class edProcFile
    {
        public string FileName { get; set; }
        public string FullPath { get; set; }
        public string TargetFolder { get; set; }
        public bool? Success { get; set; }
    }
}

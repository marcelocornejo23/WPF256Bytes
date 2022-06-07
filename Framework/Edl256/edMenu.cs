using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    public class edMenu
    {
        public int UserID { get; set; }
        public int PadOrdNum { get; set; }
        public string PadName { get; set; }
        public int MenuID { get; set; }
        public int OrdNum { get; set; }
        public string SubMenu { get; set; }
        public string Header { get; set; }
        public string AssemblyName { get; set; }
        public string ParentControl { get; set; }
        public string UserControl { get; set; }
        public string Icon { get; set; }
        public string Parameter { get; set; }
        public bool IsEnabled { get; set; }
        public int UserLevelID { get; set; }
        public int TemplateID { get; set; }
        public string TemplateUserControl { get; set; }
        public bool IsEnabledQ { get; set; }
        public bool IsEnabledR { get; set; }
        public bool IsEnabledI { get; set; }
        public bool IsEnabledU { get; set; }
        public bool IsEnabledD { get; set; }
        public bool IsEnabledS { get; set; }
        public bool Attachments { get; set; }
        public bool IsOpen { get; set; }
        public bool OpenMenu { get; set; }
    }
}

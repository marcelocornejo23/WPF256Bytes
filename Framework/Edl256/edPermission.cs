using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Edl256
{
    public class edPermission
    {
        public int MenuID { get; set; }
        public int UserLevelID { get; set; }
        public int TemplateID { get; set; }
        public bool IsEnabledQ { get; set; }
        public bool IsEnabledR { get; set; }
        public bool IsEnabledI { get; set; }
        public bool IsEnabledU { get; set; }
        public bool IsEnabledD { get; set; }
        public bool IsEnabledS { get; set; }
        public bool Attachments { get; set; }
        public bool IsCustom { get; set; }
    }
}

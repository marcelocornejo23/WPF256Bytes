using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace Wpf256
{
    public class cnChildForm: UserControl
    {
        public int MenuID = 0;
        public int UserLevelID = 0;
        public string FormID = "";
        public int TemplateID = 0;
        public string MenuParameter = "";
        public Edl256.cmBaseINPC _oEntContext;
        public virtual void Debug() { }
        public int _AlertUserLevelID = 2;
        public bool _AlertSaveMessage = true;
        public Forms.Action FormAction;
        public Forms.Action _FormAction;
        public virtual void SetResolution() { }
    }

    public class cnDockForm : DockPanel
    { }
 }

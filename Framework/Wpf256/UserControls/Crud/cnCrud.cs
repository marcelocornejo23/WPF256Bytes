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
using System.Reflection;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;

namespace Wpf256
{
    public class cnCRUD : cnINPC
    {
        #region AfterAddItem
        public override void AfterAddItem()
        {
            Edl256.cmCRUD obj = (Edl256.cmCRUD)_oEntContext;
            PropertyInfo PrimaryKeyProperty = null;
            PrimaryKeyProperty = Edl256.InpcHelper.GetCustomAttributePropertyInfo(obj, "PrimaryKey");
            if (PrimaryKeyProperty != null)
            {
                if (PrimaryKeyProperty.PropertyType.Name.ToString() == "Int32")
                {
                    int PrimaryKey = Convert.ToInt32(_AddRetVal);
                    Edl256.InpcHelper.SetProperty(obj, PrimaryKeyProperty.Name.ToString(), PrimaryKey);
                    UpdFilesAttachments(PrimaryKey);
                }
            }
        }
        #endregion

        #region AfterUpdItem
        public override void AfterUpdItem()
        {
            Edl256.cmCRUD obj = (Edl256.cmCRUD)_oEntContext;
            PropertyInfo PrimaryKeyProperty = null;
            PrimaryKeyProperty = Edl256.InpcHelper.GetCustomAttributePropertyInfo(obj, "PrimaryKey");
            if (PrimaryKeyProperty != null)
            {
                if (PrimaryKeyProperty.PropertyType.Name.ToString() == "Int32")
                {
                    int PrimaryKey = Edl256.InpcHelper.GetValuePropertyInt(obj, PrimaryKeyProperty.Name.ToString());
                    UpdFilesAttachments(PrimaryKey);
                }
            }
        }
        #endregion
    }
}


using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpf256.CustomControls
{
    public class ccCboHour : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.IsTabStop = false;
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 00, IdStr = "00", Name = " 00 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 01, IdStr = "01", Name = " 01 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 02, IdStr = "02", Name = " 02 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 03, IdStr = "03", Name = " 03 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 04, IdStr = "04", Name = " 04 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 05, IdStr = "05", Name = " 05 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 06, IdStr = "06", Name = " 06 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 07, IdStr = "07", Name = " 07 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 08, IdStr = "08", Name = " 08 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 09, IdStr = "09", Name = " 09 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 10, IdStr = "10", Name = " 10 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 11, IdStr = "11", Name = " 11 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 12, IdStr = "12", Name = " 12 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 13, IdStr = "13", Name = " 13 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 14, IdStr = "14", Name = " 14 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 15, IdStr = "15", Name = " 15 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 16, IdStr = "16", Name = " 16 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 17, IdStr = "17", Name = " 17 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 18, IdStr = "18", Name = " 18 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 19, IdStr = "19", Name = " 19 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 20, IdStr = "20", Name = " 20 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 21, IdStr = "21", Name = " 21 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 22, IdStr = "22", Name = " 22 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 23, IdStr = "23", Name = " 23 " });
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
    public class ccCboMinute : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.IsTabStop = false;
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 00, IdStr = "00", Name = " 00 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 01, IdStr = "01", Name = " 01 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 02, IdStr = "02", Name = " 02 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 03, IdStr = "03", Name = " 03 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 04, IdStr = "04", Name = " 04 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 05, IdStr = "05", Name = " 05 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 06, IdStr = "06", Name = " 06 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 07, IdStr = "07", Name = " 07 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 08, IdStr = "08", Name = " 08 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 09, IdStr = "09", Name = " 09 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 10, IdStr = "10", Name = " 10 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 11, IdStr = "11", Name = " 11 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 12, IdStr = "12", Name = " 12 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 13, IdStr = "13", Name = " 13 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 14, IdStr = "14", Name = " 14 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 15, IdStr = "15", Name = " 15 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 16, IdStr = "16", Name = " 16 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 17, IdStr = "17", Name = " 17 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 18, IdStr = "18", Name = " 18 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 19, IdStr = "19", Name = " 19 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 20, IdStr = "20", Name = " 20 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 21, IdStr = "21", Name = " 21 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 22, IdStr = "22", Name = " 22 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 23, IdStr = "23", Name = " 23 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 24, IdStr = "24", Name = " 24 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 25, IdStr = "25", Name = " 25 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 26, IdStr = "26", Name = " 26 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 27, IdStr = "27", Name = " 27 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 28, IdStr = "28", Name = " 28 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 29, IdStr = "29", Name = " 29 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 30, IdStr = "30", Name = " 30 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 31, IdStr = "31", Name = " 31 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 32, IdStr = "32", Name = " 32 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 33, IdStr = "33", Name = " 33 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 34, IdStr = "34", Name = " 34 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 35, IdStr = "35", Name = " 35 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 36, IdStr = "36", Name = " 36 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 37, IdStr = "37", Name = " 37 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 38, IdStr = "38", Name = " 38 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 39, IdStr = "39", Name = " 39 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 40, IdStr = "40", Name = " 40 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 41, IdStr = "41", Name = " 41 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 42, IdStr = "42", Name = " 42 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 43, IdStr = "43", Name = " 43 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 44, IdStr = "44", Name = " 44 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 45, IdStr = "45", Name = " 45 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 46, IdStr = "46", Name = " 46 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 47, IdStr = "47", Name = " 47 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 48, IdStr = "48", Name = " 48 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 49, IdStr = "49", Name = " 49 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 50, IdStr = "50", Name = " 50 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 51, IdStr = "51", Name = " 51 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 52, IdStr = "52", Name = " 52 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 53, IdStr = "53", Name = " 53 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 54, IdStr = "54", Name = " 54 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 55, IdStr = "55", Name = " 55 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 56, IdStr = "56", Name = " 56 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 57, IdStr = "57", Name = " 57 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 58, IdStr = "58", Name = " 58 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 59, IdStr = "59", Name = " 59 " });
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}

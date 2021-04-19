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
    #region ccCboPrinterCops
    public class ccCboPrinterCops : Wpf256.CustomControls.ccLblComboBox
    {
        public int Index = -1;

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(cboParameter);
        }
        #endregion

        #region UpdList
        public void UpdList(string MaxCopies, string DefCopies = null, string DifCopies = null, string PosCopies = null)
        {
            int maxCopies = BaseHelper.ConvertToInt32(MaxCopies);
            int defCopies = BaseHelper.ConvertToInt32(DefCopies);
            int difCopies = BaseHelper.ConvertToInt32(DifCopies);
            int posCopies = BaseHelper.ConvertToInt32(PosCopies);
            string[] CopList = Edl256.Helper.GetDocCopiesNames(maxCopies, difCopies, posCopies);
            Brl256.brPrinterTrays oBrl = new Brl256.brPrinterTrays();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    List<string> stringList = CopList[0].Split('/').ToList();
                    foreach (string str in stringList)
                    {
                        int i = Edl256.Helper.GetDocCopiesNumber(str);
                        bool active = (i != difCopies & i != posCopies) ? true : false;
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            Name = str,
                            Active = active
                        });
                    }
                    bool todaslascopias = false;
                    if (!String.IsNullOrEmpty(CopList[1].ToString()) && CopList[1].ToString().Contains("/"))
                    {
                        todaslascopias = true;
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            Name = CopList[1].ToString(),
                            Active = true
                        });
                    }
                    //Index = defCopies == 0 ? (todaslascopias ? val._oItems.Count - 1 : 0) : (defCopies > 0 ? defCopies - 1 : defCopies);
                    //SE DEFINE EN gen.AppDocs
                    Index = defCopies == 9 ? (todaslascopias ? val._oItems.Count - 1 : 0) : defCopies - 1;
                    val.SelectedValuePath = "Name";
                    val.DisplayMemberPath = "Name";
                    val.UpdList();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion
    }
    #endregion

    #region dgCboPrinterCops
    public class dgCboPrinterCops : Wpf256.CustomControls.dgComboBox
    {
        public int Index = -1;

        #region GetList
        public override void GetList()
        {
            Edl256.dgRowDocPrn obj = (Edl256.dgRowDocPrn)dgParent.Items[dgParent.SelectedIndex];
            if (obj != null)
            {
                UpdList(obj.MaxCopies, obj.DefCopies, obj.DifCopies, obj.PosCopies);
            }
        }
        #endregion

        #region UpdList
        public void UpdList(int maxCopies, int defCopies, int difCopies, int posCopies)
        {
            string[] CopList = Edl256.Helper.GetDocCopiesNames(maxCopies, difCopies, posCopies);
            Brl256.brPrinterTrays oBrl = new Brl256.brPrinterTrays();
            try
            {
                _oItems.Clear();
                List<string> stringList = CopList[0].Split('/').ToList();
                foreach (string str in stringList)
                {
                    int i = Edl256.Helper.GetDocCopiesNumber(str);
                    bool active = (i != difCopies & i != posCopies) ? true : false;
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        Name = str,
                        Active = active
                    });
                }
                bool todaslascopias = false;
                if (!String.IsNullOrEmpty(CopList[1].ToString()) && CopList[1].ToString().Contains("/"))
                {
                    todaslascopias = true;
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        Name = CopList[1].ToString(),
                        Active = true
                    });
                }
                Index = defCopies == 9 ? (todaslascopias ? _oItems.Count - 1 : 0) : defCopies - 1;
                SelectedValuePath = "Name";
                DisplayMemberPath = "Name";
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion
    }
    #endregion
}


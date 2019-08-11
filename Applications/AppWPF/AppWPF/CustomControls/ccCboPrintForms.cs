using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace AppWPF
{
    public class ccCboPrintForms : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlWPF.brPrintForms oBrl = new BrlWPF.brPrintForms();
            try
            {
                List<EdlWPF.enPrintForm> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.PrintFormID).ToList();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlWPF.enPrintForm oEntity in SortedList)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.PrintFormID,
                            Name = oEntity.Name.ToString(),
                        });
                    }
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

    #region dgCboPrintForm
    public class dgCboPrintForms : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlWPF.brPrintForms oBrl = new BrlWPF.brPrintForms();
            try
            {
                List<EdlWPF.enPrintForm> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.PrintFormID).ToList();
                foreach (EdlWPF.enPrintForm oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.PrintFormID,
                        Name = oEntity.Name.ToString(),
                        ValStr0 = oEntity.Name.ToString(),
                        ValStr1 = oEntity.PaperSize.ToString(),
                        ValStr2 = oEntity.PaperType.ToString(),
                        ValStr3 = oEntity.Orientation.ToString(),
                        ValStr4 = oEntity.BothSides.ToString(),
                        ValStr5 = Wpf256.BaseHelper.StrZero(oEntity.PagesPerSheet, 2),
                    });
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

        #region ValueChanged
        public override void ValueChanged()
        {
            EdlWPF.dgPrinterTrays obj = (EdlWPF.dgPrinterTrays)dgParent.Items[dgParent.SelectedIndex];
            obj.PrintFormID = Wpf256.BaseHelper.ConvertToInt32(oEntity.IdInt.ToString());
            obj.PrintFormName = oEntity.ValStr0;
            obj.PaperSize = oEntity.ValStr1;
            obj.PaperType = oEntity.ValStr2;
            obj.Orientation = oEntity.ValStr3;
            obj.BothSides = oEntity.ValStr4;
            obj.PagesPerSheet = Wpf256.BaseHelper.ConvertToInt32(oEntity.ValStr5);
        }
        #endregion
    }
    #endregion

    #region dgCboPrintFormName
    public class dgCboPrintFormName : Wpf256.CustomControls.dgComboMul
    {
        #region SetValueDisplayPath
        public override void SetValueDisplayPath()
        {
            SelectedValuePath = "IdStr";
            DisplayMemberPath = "Name";
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlWPF.brPrintForms oBrl = new BrlWPF.brPrintForms();
            try
            {
                List<EdlWPF.enPrintForm> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.PrintFormID).ToList();
                foreach (EdlWPF.enPrintForm oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.PrintFormID,
                        IdStr = oEntity.Name.ToString(),
                        Name = oEntity.Name.ToString(),
                        ValStr0 = oEntity.Name.ToString(),
                        ValStr1 = oEntity.PaperSize.ToString(),
                        ValStr2 = oEntity.PaperType.ToString(),
                        ValStr3 = oEntity.Orientation.ToString(),
                        ValStr4 = oEntity.BothSides.ToString(),
                        ValStr5 = Wpf256.BaseHelper.StrZero(oEntity.PagesPerSheet, 2),
                    });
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
}

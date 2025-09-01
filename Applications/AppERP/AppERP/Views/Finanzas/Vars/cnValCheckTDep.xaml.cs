using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppERP
{
    public partial class cnValCheckTDep : Wpf256.ucDocExp
    {
        bool Selected = false;
        public cnValCheckTDep()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                try
                {
                    EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                    dtgDetail.ItemsSource = obj.ChecTBook;
                    dtgDetail.CanUserAddRows = obj.DocTyp == "DP" ? false : true;
                }
                catch { }
            }
        }
        #endregion

        #region Set
        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgDetail.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
        }
        #endregion

        #region Cbo_RaiseValueChanged
        private void Cbo_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                if (objDoc.ChecTBook.Count > 0) objDoc.ChecTBook[objDoc.ChecTBook.Count - 1].Own = objDoc.OwnChecks;
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValue
        private void DtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                try
                {
                    if (objDoc.ChecTBook.Count > 0 & dtgDetail.SelectedIndex > -1)
                    {
                        dtgDetail.ValidErrorMsg = "";
                        if (!objDoc.ChecTBook[dtgDetail.SelectedIndex].IsLocked &&
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].TBankID == 0 &&
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].BankID != 0 &&
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].CityID != 0 &&
                            !String.IsNullOrEmpty(objDoc.ChecTBook[dtgDetail.SelectedIndex].CheckNum))
                        {
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].IsInvalid = false;
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].MsgInvalid = "";
                            BrlERP.Finanzas.brFincBase oBiz = new BrlERP.Finanzas.brFincBase();
                            EdlERP.Finanzas.dgChecTBook oChe = oBiz.GetChecT(objDoc.DocTyp, objDoc.ChecTBook[dtgDetail.SelectedIndex].BankID,
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CityID,
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CheckNum,
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CurrencyID,
                                Wpf256.bcApplication._UserLog);
                            if (objDoc.DocTyp == "OP" || objDoc.DocTyp == "PG" || objDoc.DocTyp == "DP")
                            {
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].TBankID = oChe.TBankID;
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CheckNum = oChe.CheckNum;
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CheckDate = oChe.CheckDate;
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].Amount = oChe.Amount;
                                if (!String.IsNullOrEmpty(oChe.MsgInvalid))
                                {
                                    objDoc.ChecTBook[dtgDetail.SelectedIndex].IsInvalid = true;
                                    objDoc.ChecTBook[dtgDetail.SelectedIndex].MsgInvalid = oChe.MsgInvalid;
                                }
                            }
                            else
                            {
                                if (!String.IsNullOrEmpty(oChe.CheckNum))
                                {
                                    objDoc.ChecTBook[dtgDetail.SelectedIndex].IsInvalid = true;
                                    objDoc.ChecTBook[dtgDetail.SelectedIndex].MsgInvalid = oChe.MsgInvalid;
                                    //dtgDetail.ValidErrorMsg = "ESTE CHEQUE YA FUE REGISTRADO EN EL COMPROBANTE " + oChe.MsgInvalid;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(ex);
                }
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValid
        private void DtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                if (dtgDetail.SelectedIndex <= objDoc.ChecTBook.Count - 1)
                {
                    try
                    {
                        if (!objDoc.ChecTBook[dtgDetail.SelectedIndex].IsLocked &&
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].TBankID == 0 &&
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].BankID != 0 &&
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].CityID != 0 &&
                            !String.IsNullOrEmpty(objDoc.ChecTBook[dtgDetail.SelectedIndex].CheckNum))
                        {
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].IsInvalid = false;
                            objDoc.ChecTBook[dtgDetail.SelectedIndex].MsgInvalid = "";
                            BrlERP.Finanzas.brFincBase oBiz = new BrlERP.Finanzas.brFincBase();
                            EdlERP.Finanzas.dgChecTBook oChe = oBiz.GetChecT(objDoc.DocTyp, objDoc.ChecTBook[dtgDetail.SelectedIndex].BankID,
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CityID,
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CheckNum,
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CurrencyID,
                                Wpf256.bcApplication._UserLog);
                            if (objDoc.DocTyp == "OP" || objDoc.DocTyp == "PG" || objDoc.DocTyp == "DP")
                            {
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].TBankID = oChe.TBankID;
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CheckNum = oChe.CheckNum;
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].CheckDate = oChe.CheckDate;
                                objDoc.ChecTBook[dtgDetail.SelectedIndex].Amount = oChe.Amount;
                                if (!String.IsNullOrEmpty(oChe.MsgInvalid))
                                {
                                    objDoc.ChecTBook[dtgDetail.SelectedIndex].IsInvalid = true;
                                    objDoc.ChecTBook[dtgDetail.SelectedIndex].MsgInvalid = oChe.MsgInvalid;
                                }
                            }
                            else
                            {
                                if (!String.IsNullOrEmpty(oChe.CheckNum))
                                {
                                    objDoc.ChecTBook[dtgDetail.SelectedIndex].IsInvalid = true;
                                    objDoc.ChecTBook[dtgDetail.SelectedIndex].MsgInvalid = oChe.MsgInvalid;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowException(ex);
                    }
                }
            }
        }
        #endregion

        #region dtgParent_MouseClick
        private void dtgParent_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, false);
        }

        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, true);
        }

        private void dtgParent_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;
                if (IndexCol == 3)
                {
                    Selected = !Selected;
                    foreach (EdlERP.Finanzas.dgChecTBook item in objDoc.ChecTBook)
                    {
                        item.Selected = Selected;
                    }
                }
                else
                {
                    foreach (EdlERP.Finanzas.dgChecTBook item in objDoc.ChecTBook)
                    {
                        switch (IndexCol)
                        {
                            case 3:
                                item.Selected = Enabled;
                                break;
                        }
                    }
                }
            }
            objDoc.SetTotal();
        }
        #endregion

        #region btnRemove_Click
        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA ELIMINAR LOS CHEQUES NO SELECCIONADOS") == MessageBoxResult.Yes)
            {
                EdlERP.Finanzas.cmDocDeposits objDoc = (EdlERP.Finanzas.cmDocDeposits)this.DataContext;
                objDoc.RemoveUnSelected();
            }
        }
        #endregion

        #region CheckBox_Events
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                objDoc.SetTotal();
            }
        }
        #endregion
    }
}

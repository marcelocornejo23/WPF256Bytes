using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppERP
{
    public partial class cnValCheckPReg : Wpf256.ucDocExp
    {
        public cnValCheckPReg()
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
                    dtgDetail.ItemsSource = obj.ChecPBook;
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

        #region dtgDetail_RowDelete
        private void dtgDetail_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
            obj.ChecPBook.RemoveAt(dtgDetail.SelectedIndex);
            obj.ItemsList();
        }
        #endregion

        #region dtgDetail_DataGridCellValue
        private void DtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                if (objDoc.ChecPBook.Count > 0 & dtgDetail.SelectedIndex > -1)
                {
                    try
                    {
                        dtgDetail.ValidErrorMsg = "";
                        if (!objDoc.ChecPBook[dtgDetail.SelectedIndex].IsLocked &&
                            objDoc.ChecPBook[dtgDetail.SelectedIndex].TBankID == 0 &&
                            objDoc.ChecPBook[dtgDetail.SelectedIndex].BankID != 0 &&
                            !String.IsNullOrEmpty(objDoc.ChecPBook[dtgDetail.SelectedIndex].CheckNum))
                        {
                            objDoc.ChecPBook[dtgDetail.SelectedIndex].IsInvalid = false;
                            objDoc.ChecPBook[dtgDetail.SelectedIndex].MsgInvalid = "";
                            BrlERP.Finanzas.brFincBase oBiz = new BrlERP.Finanzas.brFincBase();
                            EdlERP.Finanzas.dgChecPBook oChe = oBiz.GetChecP(objDoc.ChecPBook[dtgDetail.SelectedIndex].BankID,
                                objDoc.ChecPBook[dtgDetail.SelectedIndex].CheckNum,
                                Wpf256.bcApplication._UserLog);
                            if (!String.IsNullOrEmpty(oChe.CheckNum))
                            {
                                objDoc.ChecPBook[dtgDetail.SelectedIndex].IsInvalid = true;
                                objDoc.ChecPBook[dtgDetail.SelectedIndex].MsgInvalid = oChe.MsgInvalid;
                                //dtgDetail.ValidErrorMsg = "ESTE CHEQUE YA FUE REGISTRADO EN EL COMPROBANTE " + oChe.MsgInvalid;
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

        #region dtgDetail_DataGridCellValid
        private void DtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                if (dtgDetail.SelectedIndex <= objDoc.ChecPBook.Count - 1)
                {
                    try
                    {
                        if (!objDoc.ChecPBook[dtgDetail.SelectedIndex].IsLocked &&
                            objDoc.ChecPBook[dtgDetail.SelectedIndex].TBankID == 0 &&
                            objDoc.ChecPBook[dtgDetail.SelectedIndex].BankID != 0 &&
                            !String.IsNullOrEmpty(objDoc.ChecPBook[dtgDetail.SelectedIndex].CheckNum))
                        {
                            objDoc.ChecPBook[dtgDetail.SelectedIndex].IsInvalid = false;
                            objDoc.ChecPBook[dtgDetail.SelectedIndex].MsgInvalid = "";
                            BrlERP.Finanzas.brFincBase oBiz = new BrlERP.Finanzas.brFincBase();
                            EdlERP.Finanzas.dgChecPBook oChe = oBiz.GetChecP(objDoc.ChecPBook[dtgDetail.SelectedIndex].BankID,
                                objDoc.ChecPBook[dtgDetail.SelectedIndex].CheckNum,
                                Wpf256.bcApplication._UserLog);
                            if (!String.IsNullOrEmpty(oChe.CheckNum))
                            {
                                objDoc.ChecPBook[dtgDetail.SelectedIndex].IsInvalid = true;
                                objDoc.ChecPBook[dtgDetail.SelectedIndex].MsgInvalid = oChe.MsgInvalid;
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
    }
}

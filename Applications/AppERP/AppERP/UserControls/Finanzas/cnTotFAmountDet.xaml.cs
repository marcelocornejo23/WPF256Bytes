using System;
using System.Collections.Generic;
using System.Linq;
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
    public partial class cnTotFAmountDet : UserControl
    {
        EdlERP.Finanzas.cmDocFincBase objDoc;
        List<EdlERP.enInvAmount> oInvAmount = new List<EdlERP.enInvAmount>();

        public cnTotFAmountDet()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)ucp.DataContext;
                if (obj != null)
                {
                    objDoc = obj;
                    //oInvAmount = obj.InvAmount;
                    //dtgInvAmount.ItemsSource = oInvAmount;
                    //if (obj.InvAmount != null)
                    //{
                    //    if(Edl256.Helper.ConvertToBool(obj.AmountDocIsModified))
                    //    {
                    //        oInvAmount[oInvAmount.Count - 1].Amount = obj.AmountDoc;
                    //        oInvAmount[oInvAmount.Count - 1].IsModified = Edl256.Helper.ConvertToBool(obj.AmountDocIsModified);
                    //    }
                    //    double HeaderHeight = 0;
                    //    var headersPresenter = Wpf256.ControlsHelper.FindVisualChild<DataGridColumnHeadersPresenter>(dtgInvAmount);
                    //    if (headersPresenter != null) HeaderHeight = headersPresenter.ActualHeight;
                    //    DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgInvAmount, 0);
                    //    if (row != null) dtgInvAmount.Height = ((obj.InvAmount.Count - 1) * row.ActualHeight) + (HeaderHeight * 2);
                    //}
                }
            }
        }
        #endregion

        #region UnLoaded
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (objDoc != null)
            {
                if (Edl256.Helper.ConvertToBool(objDoc.InEdition))
                {
                    /// si el impuesto fue modificado en algun momento siempre conservara la marca de modificado
                    /// y a partir de alli no aplicara mas el calculo
                    List<EdlERP.enTaxBook> oTaxBook = oInvAmount.Where(x => x.TaxID != 0).Select(y => new EdlERP.enTaxBook
                    {
                        TaxID = y.TaxID,
                        TaxTypeID = y.TaxTypeID,
                        IvaTasaID = y.IvaTasaID,
                        AmountTax = y.Amount,
                        IsModified = objDoc.TaxBook.Where(z => z.TaxID == y.TaxID & z.IvaTasaID == y.IvaTasaID).First().AmountTax != y.Amount ||
                        objDoc.TaxBook.Where(z => z.TaxID == y.TaxID & z.IvaTasaID == y.IvaTasaID).First().IsModified == true ? true : false,
                    }).ToList();
                    for (int i = 0; i < oTaxBook.Count; i++)
                    {
                        for (int j = 0; j < objDoc.TaxBook.Count; j++)
                        {
                            if (oTaxBook[i].TaxID == objDoc.TaxBook[j].TaxID &
                                oTaxBook[i].TaxTypeID == objDoc.TaxBook[j].TaxTypeID &
                                oTaxBook[i].IvaTasaID == objDoc.TaxBook[j].IvaTasaID)
                            {
                                objDoc.TaxBook[j].AmountTax = oTaxBook[i].AmountTax;
                                objDoc.TaxBook[j].IsModified = oTaxBook[i].IsModified;
                                break;
                            }
                        }
                    }
                    //objDoc.AmountDoc = oInvAmount[oInvAmount.Count - 1].Amount;
                    //objDoc.AmountDocIsModified = oInvAmount[oInvAmount.Count - 1].IsModified;
                    objDoc.UpdEntry();
                }
            }
        }
        #endregion

        #region DataGridCellValue
        private void dtgInvAmount_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (objDoc != null)
            {
                if (dtgInvAmount.SelectedIndex==oInvAmount.Count-1)
                {
                    if(oInvAmount.Where(x => x.AlternationIndex != 4).Sum(y => y.Amount) != oInvAmount.Where(x => x.AlternationIndex == 4).First().Amount)
                    {
                        oInvAmount[oInvAmount.Count - 1].IsModified = true;
                        decimal AmountDif = oInvAmount.Where(x => x.AlternationIndex == 4).First().Amount - 
                            oInvAmount.Where(x => x.AlternationIndex != 4 & x.Description!="Ajuste").Sum(y => y.Amount);
                        for (int i = 0; i < oInvAmount.Count; i++)
                        {
                            if(oInvAmount[i].Description=="Ajuste")
                            {
                                oInvAmount[i].Amount = AmountDif;
                                oInvAmount[i].AlternationIndex = AmountDif != 0 ? 6 : 0;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    if (!oInvAmount.Where(x => x.AlternationIndex != 4).First().IsModified)
                    {
                        decimal total = 0;
                        for (int i = 0; i < oInvAmount.Count; i++)
                        {
                            if (oInvAmount[i].AlternationIndex != 4)
                                total = total + oInvAmount[i].Amount;
                            else
                                oInvAmount[i].Amount = total;
                        }
                    }
                }
                //objDoc.Amount = oInvAmount.Where(x => x.AlternationIndex == 4).First().Amount;
            }
        }
        #endregion
    }
}

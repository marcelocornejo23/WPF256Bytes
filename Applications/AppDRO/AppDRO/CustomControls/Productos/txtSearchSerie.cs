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
using System.Windows.Input;
using Wpf256.CustomControls;


namespace AppDRO
{
    public class ccTxtSearchSerie: Wpf256.CustomControls.ccLblTextSearch
    {
        public EdlDRO.enProduct oProduct;
        public override bool Search(string Search)
        {
            bool RetVal = false;
            oProduct = new EdlDRO.enProduct();
            BrlDRO.brProductsSer oBrl = new BrlDRO.brProductsSer();
            try
            {
                oProduct=oBrl.GetByLabel(Search ,Wpf256.bcApplication._UserLog);
                RetVal = oProduct.ProductID == 0 ? false : true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
            return RetVal;
        }
    }
}

using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace AppDRO
{
    public partial class cnRepsProducts : Wpf256.cnReps
    {
        public cnRepsProducts()
        {
            EdlDRO.rfProduct def = new EdlDRO.rfProduct();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfProduct();
            ReportTypes.Add(new Edl256.edReportType { Name = "PRODUCTOS" });
            ReportOrders = "DESCRIPCION,CODIGO,LABORATORIO,DROGA,TIPO DE PRODUCTO,TEMPERATURA";
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.rfProduct obj = (EdlDRO.rfProduct)_oEntContext;
                BrlDRO.brProducts oBiz = new BrlDRO.brProducts();
                List<EdlDRO.rpProduct> oCol = oBiz.RepData(obj.Filter, obj.LaboratoryID, obj.DrugID,
                    obj.PTypeID, obj.CTempID, obj.GroupID, Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.Name).ThenBy(x => x.Detail);
                switch (obj.Orders)
                {
                    case 1:
                        SortedList = oCol.OrderBy(x => x.ProductID);
                        break;
                    case 2:
                        SortedList = oCol.OrderBy(x => x.LaboratoryName).ThenBy(x => x.Name).ThenBy(x => x.Detail);
                        break;
                    case 3:
                        SortedList = oCol.OrderBy(x => x.DrugName).ThenBy(x => x.Name).ThenBy(x => x.Detail);
                        break;
                    case 4:
                        SortedList = oCol.OrderBy(x => x.PTypeName).ThenBy(x => x.Name).ThenBy(x => x.Detail);
                        break;
                    case 5:
                        SortedList = oCol.OrderBy(x => x.CTempName).ThenBy(x => x.Name).ThenBy(x => x.Detail);
                        break;
                }
                Reports.Productos.dsRepProductos.dtProductsDataTable dt = new Reports.Productos.dsRepProductos.dtProductsDataTable();
                foreach (EdlDRO.rpProduct oEnt in SortedList)
                {
                    string Grupo = "";
                    switch (obj.Orders)
                    {
                        case 2:
                            Grupo = oEnt.LaboratoryName;
                            break;
                        case 3:
                            Grupo = oEnt.DrugName;
                            break;
                        case 4:
                            Grupo = oEnt.PTypeName;
                            break;
                        case 5:
                            Grupo = oEnt.CTempName;
                            break;
                    }
                    string Temp = "";
                    switch(oEnt.CTempID)
                    {
                        case 2:
                            Temp = "FRIO";
                            break;
                        case 3:
                            Temp = "CONT";
                            break;
                    }
                    dt.AdddtProductsRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                        oEnt.Name, oEnt.Detail,
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                        oEnt.BarCode, oEnt.Troquel, oEnt.Certificate, oEnt.Gtin,
                        Temp, oEnt.LaboratoryName, oEnt.DrugName,
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.Serialized),
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.Labelled),
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.SNTInf),
                        Wpf256.BaseHelper.StrZero(oEnt.AlfaBetaID, 5), Grupo);
                }
                FormRep.BuildReport(new Reports.Productos.rpProducts(), dt, oCF);            
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpf256
{
    public class ReportHelper
    {
        #region Build
        public static void Build(CrystalDecisions.CrystalReports.Engine.ReportClass oCR,
             bool VerticalOrientation, DataSet ds, string ReportTitle, string Params = "")
        {
            oCR.SetDataSource((DataSet)ds);
            Building(oCR, VerticalOrientation, ReportTitle, Params);
        }

        public static void Build(CrystalDecisions.CrystalReports.Engine.ReportClass oCR,
             bool VerticalOrientation, DataTable dt, string ReportTitle, string Params = "")
        {
            oCR.SetDataSource((DataTable)dt);
            Building(oCR, VerticalOrientation, ReportTitle, Params);
        }

        private static void Building(CrystalDecisions.CrystalReports.Engine.ReportClass oCR,
             bool VerticalOrientation, string ReportTitle, string Params)
        {
            try
            {
                List<Reports.rpSetting> colSetting = new List<Reports.rpSetting>();
                Reports.rpSetting objSetting = new Reports.rpSetting();
                objSetting.ImgHeader = VerticalOrientation ? BaseHelper.StringToByteArray(System.Configuration.ConfigurationManager.AppSettings["imgReportVHeader"]) :
                    BaseHelper.StringToByteArray(System.Configuration.ConfigurationManager.AppSettings["imgReportHHeader"]);
                objSetting.ImgFooter = VerticalOrientation ? BaseHelper.StringToByteArray(System.Configuration.ConfigurationManager.AppSettings["imgReportVFooter"]) :
                    BaseHelper.StringToByteArray(System.Configuration.ConfigurationManager.AppSettings["imgReportHFooter"]);
                objSetting.CompanyName = System.Configuration.ConfigurationManager.AppSettings["companyname"];
                objSetting.AppName = System.Configuration.ConfigurationManager.AppSettings["appname"];
                objSetting.ReportTitle = "REPORTE " + ReportTitle;
                objSetting.ReportParams = Params;
                colSetting.Add(objSetting);
                foreach (CrystalDecisions.CrystalReports.Engine.Section sct in (oCR).ReportDefinition.Sections)
                {
                    if (sct.Kind == AreaSectionKind.PageHeader || sct.Kind == AreaSectionKind.PageFooter ||
                        sct.Kind == AreaSectionKind.GroupFooter || sct.Kind == AreaSectionKind.GroupHeader ||
                        sct.Kind == AreaSectionKind.ReportFooter)
                    {
                        foreach (ReportObject robj in sct.ReportObjects)
                        {
                            if (robj.Kind == ReportObjectKind.SubreportObject)
                            {
                                if (robj.Name.Contains("SubReportHeader") || robj.Name.Contains("SubReportFooter"))
                                {
                                    SubreportObject osjbRptObj = (SubreportObject)robj;
                                    ReportDocument SubRptDoc = osjbRptObj.OpenSubreport(osjbRptObj.SubreportName);
                                    SubRptDoc.SetDataSource(colSetting);
                                }
                            }
                            if (robj.Kind == ReportObjectKind.TextObject & (robj.Height == bcApplication.ReportHeaderColumnHeight || robj.Height == bcApplication.ReportTotalColumnHeight))
                            {
                                TextObject txt = (TextObject)robj;
                                if (txt.Border.BackgroundColor == bcApplication.ReportHeaderColumnBackColor)
                                {
                                    txt.Border.BackgroundColor = BaseHelper.ConvertMediaBrushToDrawingColor(bcApplication.ReportHeaderBackground);
                                    txt.Color = BaseHelper.ConvertMediaBrushToDrawingColor(bcApplication.ReportHeaderForeground);
                                }
                            }
                            if (robj.Kind == ReportObjectKind.FieldObject & (robj.Height == bcApplication.ReportHeaderColumnHeight || robj.Height == bcApplication.ReportTotalColumnHeight))
                            {
                                FieldObject txt = (FieldObject)robj;
                                if (txt.Border.BackgroundColor == bcApplication.ReportHeaderColumnBackColor)
                                {
                                    txt.Border.BackgroundColor = BaseHelper.ConvertMediaBrushToDrawingColor(bcApplication.ReportHeaderBackground);
                                    txt.Color = BaseHelper.ConvertMediaBrushToDrawingColor(bcApplication.ReportHeaderForeground);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
        }
        #endregion
    }
}

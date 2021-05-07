using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brStdDoc
    {
        #region GetList
        public List<EdlERP.enStdDoc> GetList(string DocTyp)
        {
            List<EdlERP.enStdDoc> oEntities = new List<EdlERP.enStdDoc>();
            switch (DocTyp)
            {
                case "PV":
                    oEntities.Add(new EdlERP.enStdDoc { StdID = "", Name = "PENDIENTE" });
                    break;
            }
            oEntities.Add(new EdlERP.enStdDoc { StdID = "R", Name = "RETENIDO" });
            oEntities.Add(new EdlERP.enStdDoc { StdID = "P", Name = "EN PROCESO" });
            oEntities.Add(new EdlERP.enStdDoc { StdID = "C", Name = "CANCELADO" });
            oEntities.Add(new EdlERP.enStdDoc { StdID = "F", Name = "FINALIZADO" });
            oEntities.Add(new EdlERP.enStdDoc { StdID = "A", Name = "ANULADO" });
            switch (DocTyp)
            {
                case "RV":
                    oEntities.Add(new EdlERP.enStdDoc { StdID = "X", Name = "FACTURADO"});
                    break;
                default:
                    oEntities.Add(new EdlERP.enStdDoc { StdID = "X", Name = "CUMPLIDO" });
                    break;
            }
            return oEntities;
        }
        #endregion
    }
}

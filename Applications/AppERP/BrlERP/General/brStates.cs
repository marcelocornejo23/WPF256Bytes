using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brStates
    {
        #region GetList
        public List<EdlERP.enState> GetList(string DocType)
        {
            List<EdlERP.enState> oEntities = new List<EdlERP.enState>();
            switch (DocType)
            {
                case "AC":
                    oEntities.Add(new EdlERP.enState { State = " ", Name = "PENDIENTE"});
                    oEntities.Add(new EdlERP.enState { State = "G", Name = "GESTION" });
                    oEntities.Add(new EdlERP.enState { State = "C", Name = "CONVOCATORIA" });
                    oEntities.Add(new EdlERP.enState { State = "P", Name = "PERDIDA"});
                    break;
                case "FV":
                    oEntities.Add(new EdlERP.enState { State = "C", Name = "CANCELADO" });
                    break;
                default:
                    oEntities.Add(new EdlERP.enState { State = " ", Name = ""});
                    oEntities.Add(new EdlERP.enState { State = "A", Name = "ANULADO"});
                    break;
            }
            return oEntities;
        }
        #endregion
    }
}
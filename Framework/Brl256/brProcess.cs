using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Brl256
{
    public class brProcess
    {
        #region GetProcFolder
        public string GetProcFolder(string ProcName)
        {
            string RetVal = "";
            try
            {
                Dal256.daProcess oDal = new Dal256.daProcess();
                RetVal = oDal.GetProcFolder(ProcName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
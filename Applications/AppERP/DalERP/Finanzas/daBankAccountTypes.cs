using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daBankAccountTypes : Bdl256.bdINPC
    {
        public daBankAccountTypes()
        {
            spGetList = "[fin].[uspGetBankAccountTypes]";
            spGetData = "[fin].[uspGetCrudBankAccountTypes]";
            spAddData = "[fin].[uspAddCrudBankAccountTypes]";
            spUpdData = "[fin].[uspUpdCrudBankAccountTypes]";
            spDelData = "[fin].[uspDelCrudBankAccountTypes]";
        }
    }
}


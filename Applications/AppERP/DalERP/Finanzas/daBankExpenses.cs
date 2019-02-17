using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daBankExpenses : Bdl256.bdINPC
    {
        public daBankExpenses()
        {
            spGetList = "[fin].[uspGetBankExpenses]";
            spGetData = "[fin].[uspGetCrudBankExpenses]";
            spAddData = "[fin].[uspAddCrudBankExpenses]";
            spUpdData = "[fin].[uspUpdCrudBankExpenses]";
            spDelData = "[fin].[uspDelCrudBankExpenses]";
        }
    }
}


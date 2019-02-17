using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daDeliveryPerson : Bdl256.bdINPC
    {
        public daDeliveryPerson()
        {
            spGetList = "[log].[uspGetDeliveryPerson]";
            spGetData = "[log].[uspGetCrudDeliveryPerson]";
            spAddData = "[log].[uspAddCrudDeliveryPerson]";
            spUpdData = "[log].[uspUpdCrudDeliveryPerson]";
            spDelData = "[log].[uspDelCrudDeliveryPerson]";
            spActData = "[log].[uspActCrudDeliveryPerson]";
        }
    }
}


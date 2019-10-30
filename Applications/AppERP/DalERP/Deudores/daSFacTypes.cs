using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Deudores
{
    public class daFacTypes : Bdl256.bdINPC
    {
        public daFacTypes()
        {
            spGetList = "[sal].[uspGetFacTypes]";
            spGetData = "[sal].[uspGetCrudFacTypes]";
            spAddData = "[sal].[uspAddCrudFacTypes]";
            spUpdData = "[sal].[uspUpdCrudFacTypes]";
            spActData = "[sal].[uspActCrudFacTypes]";
            spDelData = "[sal].[uspDelCrudFacTypes]";
        }
    }

    public class daFacTypesMod : Bdl256.bdENPC
    {
        public daFacTypesMod()
        {
            spGetList = "[sal].[uspGetFacTypesMod]";
        }
    }

    public class daFacCommercials : Bdl256.bdINPC
    {
        public daFacCommercials()
        {
            spGetData = "[sal].[uspGetCrudFacCommercials]";
            spUpdData = "[sal].[uspUpdCrudFacCommercials]";
        }
    }
    public class daFacAccounting : Bdl256.bdINPC
    {
        public daFacAccounting()
        {
            spGetData = "[sal].[uspGetCrudFacAccounting]";
            spUpdData = "[sal].[uspUpdCrudFacAccounting]";
        }
    }
    public class daFacDocuments : Bdl256.bdINPC
    {
        public daFacDocuments()
        {
            spGetData = "[sal].[uspGetCrudFacDocuments]";
            spUpdData = "[sal].[uspUpdCrudFacDocuments]";
        }
    }
    public class daFacCommissions : Bdl256.bdINPC
    {
        public daFacCommissions()
        {
            spGetData = "[sal].[uspGetCrudFacCommissions]";
            spUpdData = "[sal].[uspUpdCrudFacCommissions]";
        }
    }
    public class daFacTypesEnt : Bdl256.bdENPC
    {
        public daFacTypesEnt()
        {
            spGetList = "[sal].[uspGetFacTypesEnt]";
        }
    }
}


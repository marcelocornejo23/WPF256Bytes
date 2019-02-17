using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;

namespace AppLog
{
    public class ComputersHelper
    {
        #region GetComputerLocation
        public static string GetComputerLocation(string ComputerName)
        {
            string RetVal = "";
            try
            {
                var rootDSE = new DirectoryEntry("LDAP://RootDSE");
                var defaultNamingContext = rootDSE.Properties["defaultNamingContext"].Value.ToString();
                var domainRootADsPath = String.Format("LDAP://{0}", defaultNamingContext);
                var searchRoot = new DirectoryEntry(domainRootADsPath);
                var filter = "(&(objectCategory=computer)(name=" + ComputerName + "))";
                var directorySearch = new DirectorySearcher(searchRoot, filter);
                var directorySearchResult = directorySearch.FindOne();
                if (null != directorySearchResult)
                {
                    if (directorySearchResult.Properties["Location"].Count > 0)
                    {
                        RetVal = directorySearchResult.Properties["Location"][0].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetComputerDescription
        public static string GetComputerDescription(string ComputerName)
        {
            string RetVal = "";
            try
            {
                var rootDSE = new DirectoryEntry("LDAP://RootDSE");
                var defaultNamingContext = rootDSE.Properties["defaultNamingContext"].Value.ToString();
                var domainRootADsPath = String.Format("LDAP://{0}", defaultNamingContext);
                var searchRoot = new DirectoryEntry(domainRootADsPath);
                var filter = "(&(objectCategory=computer)(name=" + ComputerName + "))";
                var directorySearch = new DirectorySearcher(searchRoot, filter);
                var directorySearchResult = directorySearch.FindOne();
                if (null != directorySearchResult)
                {
                    if (directorySearchResult.Properties["Description"].Count > 0)
                    {
                        RetVal = directorySearchResult.Properties["Description"][0].ToString();
                    }
                }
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

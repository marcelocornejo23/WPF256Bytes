using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;

namespace AppLog
{
    public class UserGroupOUHelper
    {
        #region GetGroups
        public static List<GroupPrincipal> GetGroups()
        {
            List<GroupPrincipal> result = new List<GroupPrincipal>();
            PrincipalContext DomainName = new PrincipalContext(ContextType.Domain);
            GroupPrincipal groups = new GroupPrincipal(DomainName);
            if (groups != null)
            {
                PrincipalSearcher srch = new PrincipalSearcher(groups);
                foreach (var p in srch.FindAll())
                {
                    if (p.Description != null && p.Description.Length == 1)
                    {
                        result.Add((GroupPrincipal)p);
                    }
                }
            }
            return result;
        }
        public static List<GroupPrincipal> GetGroups(string UserName)
        {
            List<GroupPrincipal> result = new List<GroupPrincipal>();
            PrincipalContext DomainName = new PrincipalContext(ContextType.Domain);
            UserPrincipal user = UserPrincipal.FindByIdentity(DomainName, UserName);
            if (user != null)
            {
                PrincipalSearchResult<Principal> groups = user.GetGroups(); //.GetAuthorizationGroups();
                foreach (Principal p in groups)
                {
                    if (p.Description != null && p.Description.Length == 1)
                    {
                        result.Add((GroupPrincipal)p);
                    }
                }
            }
            return result;
        }
        #endregion

        #region GetOU
        public static List<string> GetOU()
        {
            List<string> RetVal = new List<string>();
            try
            {
                DirectoryEntry startingPoint = new DirectoryEntry("LDAP://DC=rosfar,DC=com,DC=ar");
                DirectorySearcher searcher = new DirectorySearcher(startingPoint);
                searcher.Filter = "(objectCategory=organizationalUnit)";
                SearchResultCollection searcherCollection = searcher.FindAll();
                foreach (SearchResult res in searcherCollection)
                {
                    RetVal.Add(res.Properties["OU"][0].ToString());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetUserOU
        public static string GetUserOU(string UserName, string DomainName)
        {
            string RetVal = "";
            try
            {
                var ctx = new PrincipalContext(ContextType.Domain, DomainName);
                UserPrincipal user = UserPrincipal.FindByIdentity(ctx, UserName);
                DirectoryEntry deUser = user.GetUnderlyingObject() as DirectoryEntry;
                DirectoryEntry deUserContainer = deUser.Parent;
                //OU = deUserContainer.Properties["distinguishedName"].Value.ToString();
                RetVal = deUserContainer.Properties["OU"].Value.ToString();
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlROS.Camoyte
{
    public class brAutorizaciones
    {
        #region ApiLogin
        private async Task<string> ApiLogin() 
        {
            string RetVal = "";
            try
            {
                string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
                string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
                string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<BrlROS.Camoyte.LoginResponse>(ApiUserName, ApiPassword);
                if (loginResponse != null)
                {
                    RetVal="Login OK. CodDrog: {codDrog}";
                }
                else
                {
                    RetVal = "FALLO EL LOGIN EN LA API";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;  
        }
        #endregion

        #region ObtenerAutorizaciones
        public async Task<string> GetAutorizaciones()
        {
            string RetVal = "";
            try
            {
                RetVal= await ApiLogin();
            }
            catch (Exception ex)
            {
                throw(ex);
            }
            return RetVal;
        }
        #endregion
    }
}


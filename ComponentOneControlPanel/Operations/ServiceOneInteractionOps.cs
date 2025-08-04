using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Controls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// performs interaction with service1 api
    /// </summary>
    internal class ServiceOneInteractionOps
    {
        internal static bool RegisterUser(
            string eMail,
            string userName,
            string fName,
            string lName,
            string phone,
            string pssWord,
            string companyName,
            out string code,
            out int custID,
            out string serviceMsg
        )
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate
            {
                return true;
            };
            code = "0";
            serviceMsg = "";
            custID = 0;
            if (
                !GetClientToken(
                    out string clientToken,
                    out string serviceUrl,
                    out string clientID,
                    out string clientSecret
                )
            )
                return false;
            var service1Url = "";
            var scope = "SupportOne";
            GetService1Url(out service1Url, out clientID, out clientSecret, out scope);
            var regUserUrl = string.Format("{0}/api/customer/register/v3", service1Url);
            dynamic custInfo = new ExpandoObject();
            custInfo.EmailAddress = eMail;
            custInfo.FirstName = fName;
            custInfo.LastName = lName;
            custInfo.Password = pssWord;
            custInfo.CompanyName = companyName;
            custInfo.CustomerTypeId = 46;
            custInfo.SourceId = 22346;
            var jsonData = JsonConvert.SerializeObject(custInfo);
            var client = new C1WebClient();
            if (!string.IsNullOrEmpty(Properties.Settings.Default.ProxyUri))
            {
                var prxy = new WebProxy(Properties.Settings.Default.ProxyUri, true)
                {
                    Credentials = new NetworkCredential(
                        Properties.Settings.Default.ProxyUser,
                        Properties.Settings.Default.ProxyPassword
                    ),
                };
                client.Proxy = prxy;
            }
            client.Headers.Add("Authorization", "Bearer " + clientToken);
            client.Headers.Add("content-type", "application/json");
            client.Encoding = Encoding.UTF8;
            try
            {
                var response = client.UploadString(regUserUrl, jsonData);
                var output = JsonConvert.DeserializeObject(response);
                var outputAsObject = (dynamic)output;
                var _code = outputAsObject.Code;
                code = _code.ToString();
                custID =
                    code == "0"
                        ? int.Parse((outputAsObject.Value as JObject)["CustomerId"].ToString())
                        : 0;
                serviceMsg = outputAsObject.Message;
                if (code != "0")
                    return false;
            }
            catch (Exception ex)
            {
                serviceMsg = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// gets the customer id attached to the user
        /// </summary>
        /// <param name="passWord"></param>
        /// <param name="userName"></param>
        /// <param name="code"></param>
        /// <param name="custID"></param>
        /// <param name="custFName"></param>
        /// <param name="custLName"></param>
        /// <param name="custCName"></param>
        /// <param name="serviceMsg"></param>
        /// <returns></returns>
        internal static bool GetCustomerID(
            string passWord,
            string userName,
            out string code,
            out int custID,
            out string custFName,
            out string custLName,
            out string custCName,
            out string serviceMsg
        )
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate
            {
                return true;
            };

            code = "0";
            custID = 0;
            custFName = string.Empty;
            custLName = string.Empty;
            custCName = string.Empty;
            serviceMsg = string.Empty;

            if (
                !GetClientToken(
                    out string clientToken,
                    out string serviceUrl,
                    out string clientID,
                    out string clientSecret
                )
            )
                return false;

            var loginUrl = string.Format("{0}/api/customer/login/v2", serviceUrl);

            dynamic loginRequest = new ExpandoObject();
            loginRequest.UserDetails = userName;
            loginRequest.Password = passWord;

            var jsonData = JsonConvert.SerializeObject(loginRequest);

            var client = new C1WebClient();

            if (!string.IsNullOrEmpty(Properties.Settings.Default.ProxyUri))
            {
                var prxy = new WebProxy(Properties.Settings.Default.ProxyUri, true)
                {
                    Credentials = new NetworkCredential(
                        Properties.Settings.Default.ProxyUser,
                        Properties.Settings.Default.ProxyPassword
                    ),
                };
                client.Proxy = prxy;
            }

            client.Headers.Add("authorization", "bearer " + clientToken);
            client.Headers.Add("content-type", "application/json");
            client.Encoding = Encoding.UTF8;
            try
            {
                var response = client.UploadString(loginUrl, jsonData);
                var output = JsonConvert.DeserializeObject(response);
                var outputAsObject = (dynamic)output;
                code = outputAsObject.Code;
                if (code != "0")
                {
                    serviceMsg = outputAsObject.Message;
                    return false;
                }
                var v = outputAsObject.Value.Response;
                custID = outputAsObject.Value.CustomerId;
                custFName = outputAsObject.Value.FirstName;
                custLName = outputAsObject.Value.LastName;
                custCName = outputAsObject.Value.CompanyName;
                serviceMsg = outputAsObject.Message;
            }
            catch (Exception ex)
            {
                serviceMsg = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// updates the machine info to server
        /// </summary>
        /// <param name="mcInfo"></param>
        internal static void UpdateMachineInfo(S1MachineInfo mcInfo)
        {
#if !EN
            return;
#endif
            ServicePointManager.ServerCertificateValidationCallback = delegate
            {
                return true;
            };

            if (
                !GetClientToken(
                    out string clientToken,
                    out string serviceUrl,
                    out string clientID,
                    out string clientSecret
                )
            )
                return;

            var updateMachineUrl = string.Format("{0}/api/UpdateUserMachineEnc", serviceUrl);

            var jsonData = CryptOps.Encrypt(JsonConvert.SerializeObject(mcInfo));

            var info = new JObject { { "Info", jsonData } };

            var client = new WebClient();

            if (!string.IsNullOrEmpty(Properties.Settings.Default.ProxyUri))
            {
                var prxy = new WebProxy(Properties.Settings.Default.ProxyUri, true)
                {
                    Credentials = new NetworkCredential(
                        Properties.Settings.Default.ProxyUser,
                        Properties.Settings.Default.ProxyPassword
                    ),
                };
                client.Proxy = prxy;
            }
            client.Headers.Add("authorization", "bearer " + clientToken);
            client.Headers.Add("content-type", "application/json");
            try
            {
                client.UploadString(updateMachineUrl, JsonConvert.SerializeObject(info));
            }
            catch { }
        }

        /// <summary>
        /// gets the service1 url details
        /// </summary>
        /// <param name="serviceUrl"></param>
        /// <param name="clientID"></param>
        /// <param name="clientSecret"></param>
        /// <param name="scope"></param>
        static void GetService1Url(
            out string serviceUrl,
            out string clientID,
            out string clientSecret,
            out string scope
        )
        {
            scope = "SupportOne";
            serviceUrl = "https://s1stage.componentone.com";
            clientID = "0601ccf3-0f2e-4d2c-89f0-edd123af4a24";
            clientSecret = "DieSu4Csg4pIDb+XVQO3Dxje3eIsjrwXLPHPxLaqyM0=";
        }

        /// <summary>
        /// gets the client token
        /// </summary>
        /// <param name="clientToken"></param>
        /// <returns></returns>
        static bool GetClientToken(
            out string clientToken,
            out string serviceUrl,
            out string clientID,
            out string clientSecret
        )
        {
            clientToken = serviceUrl = clientID = clientSecret = string.Empty;

            GetService1Url(out serviceUrl, out clientID, out clientSecret, out string scope);
            var tokenUrl = string.Format("{0}/identity/connect/token", serviceUrl);
            ServicePointManager.ServerCertificateValidationCallback = delegate
            {
                return true;
            };
            var parameters = new NameValueCollection();
            parameters.Add("client_id", clientID);
            parameters.Add("client_secret", clientSecret);
            parameters.Add("grant_type", "client_credentials");
            parameters.Add("scope", scope);
            parameters.Add("Content-Length", "3495");
            var client = new WebClient();

            if (!string.IsNullOrEmpty(Properties.Settings.Default.ProxyUri))
            {
                var prxy = new WebProxy(Properties.Settings.Default.ProxyUri, true)
                {
                    Credentials = new NetworkCredential(
                        Properties.Settings.Default.ProxyUser,
                        Properties.Settings.Default.ProxyPassword
                    ),
                };
                client.Proxy = prxy;
            }
            try
            {
                var result = client.UploadValues(tokenUrl, parameters);
                var response = System.Text.Encoding.Default.GetString(result);

                if (response.Contains("access_token"))
                {
                    dynamic responseObj = JsonConvert.DeserializeObject(response);
                    clientToken = responseObj.access_token.Value;
                    return true;
                }
            }
            catch { }

            return false;
        }
    }
}

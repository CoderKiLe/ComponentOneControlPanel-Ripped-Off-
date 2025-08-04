using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Controls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    internal class WebOps
    {
        internal event EventHandler DownloadCompleted;
        internal event EventHandler DownloadProgressChanged;

        string _progressMessage;

        internal void GetMainData()
        {
            using (var client = new C1WebClient())
            {
                var isStagging = (bool)App.Current.Properties["Stagging"];
                _progressMessage = App.Current.Resources["readDataServerStr"].ToString();

                var downloadLink = isStagging
                    ? App.Current.Resources["StaggingJsonLink"].ToString()
                    : (
                        !string.IsNullOrEmpty(Properties.Settings.Default.ProductJsonLink)
                            ? Properties.Settings.Default.ProductJsonLink
                            : App.Current.Resources["ProdJsonLink"].ToString()
                    );

                client.DownloadProgressChanged += Client_DownloadProgressChanged;
                client.DownloadDataCompleted += (sndr, ev) =>
                    Client_DownloadDataCompleted(sndr, ev, true, "ProdJson");
                client.DownloadDataAsync(new Uri(downloadLink));
            }
        }

        internal void DownloadFile(string downloadLink, string file, string messageResource)
        {
            using (var client = new C1WebClient())
            {
                _progressMessage = messageResource;
                client.DownloadProgressChanged += Client_DownloadProgressChanged;
                client.DownloadDataCompleted += (sndr, ev) =>
                    Client_DownloadDataCompleted(sndr, ev, false, file);
                client.DownloadDataAsync(new Uri(downloadLink));
            }
        }

        private void Client_DownloadDataCompleted(
            object sender,
            DownloadDataCompletedEventArgs e,
            bool isJson,
            string jsonName
        )
        {
            var downloadData = new DownloadedDataArg
            {
                DownloadedData = e.Error == null ? e.Result : null,
                DownloadError = e.Error == null ? false : true,
                DownloadErrorMessage = e.Error?.Message,
                IsJson = isJson,
                FileName = jsonName,
            };
            DownloadCompleted?.Invoke(this, downloadData);
        }

        private void Client_DownloadProgressChanged(
            object sender,
            DownloadProgressChangedEventArgs e
        )
        {
            DownloadProgressChanged?.Invoke(
                this,
                new MessageArg
                {
                    Message = string.Format(_progressMessage, e.ProgressPercentage.ToString()),
                }
            );
        }

        /// <summary>
        /// configures proxy if needed
        /// </summary>
        /// <param name="client"></param>
        void ConfigureProxy(C1WebClient client)
        {
            if (Properties.Settings.Default.IsProxy)
            {
                var proxy = new WebProxy(Properties.Settings.Default.ProxyUri, true)
                {
                    Credentials = new NetworkCredential(
                        Properties.Settings.Default.ProxyUser,
                        Properties.Settings.Default.ProxyPassword
                    ),
                };
                client.Proxy = proxy;
            }
        }

        internal void GetServiceDetails()
        {
            try
            {
                using (var client = new C1WebClient())
                {
                    ConfigureProxy(client);
                    var serviceDetails = JsonConvert.DeserializeObject<JObject>(
                        client.DownloadString(
                            App.Current.Resources["ServiceConnectionTypeLink"].ToString()
                        )
                    );
                    App.Current.Properties["ServiceConnectionType"] = int.Parse(
                        serviceDetails["ServiceConnectionType"].ToString()
                    );
                    App.Current.Properties["Service1Url"] = serviceDetails["Service1Url"]
                        .ToString();
                }
            }
            catch
            {
                App.Current.Properties["ServiceConnectionType"] = int.Parse(
                    App.Current.Resources["defaultServiceType"].ToString()
                );
                App.Current.Properties["Service1Url"] = App
                    .Current.Resources["defaultServiceUrl"]
                    .ToString();
            }
        }

        /// <summary>
        /// checking if the running app is the latest one or needs to be updated
        /// </summary>
        /// <param name="currentHash"></param>
        /// <param name="currentVersion"></param>
        /// <param name="latestVersionDownloadUrl"></param>
        /// <returns></returns>
        internal bool CheckIfUpdatable(
            string currentHash,
            string currentVersion,
            out string latestVersionDownloadUrl,
            out string controlPaneldataHash,
            out string updatesdataHash,
            out string newVersion
        )
        {
            latestVersionDownloadUrl =
                controlPaneldataHash =
                updatesdataHash =
                newVersion =
                    string.Empty;
            bool isUpdatable = false;
            try
            {
                using (var client = new C1WebClient())
                {
                    ConfigureProxy(client);
                    ///the check link can be overriden by a value in the settings
                    var checkLink = !string.IsNullOrEmpty(
                        Properties.Settings.Default.CheckUpdateLink
                    )
                        ? Properties.Settings.Default.CheckUpdateLink
                        : App.Current.Resources["chkUpdtLnk"].ToString();

                    client.Headers.Add("User-Agent", "Mozilla/5.0");
                    var dataString = client.DownloadString(checkLink);

                    var latestVersionDetails = JsonConvert.DeserializeObject<LatestVersionDetails>(
                        client.DownloadString(checkLink)
                    );
                    controlPaneldataHash = latestVersionDetails.ControlPanelJsonSha;
                    updatesdataHash = latestVersionDetails.UpdatesJsonSha;
                    if (IsUpdateAvailable(currentHash, currentVersion, latestVersionDetails))
                    {
                        latestVersionDownloadUrl = latestVersionDetails.LatestUrl;
#if DEBUG
                        isUpdatable = false;
#endif
                        isUpdatable = true;

                        newVersion = latestVersionDetails.LatestVersion;
                    }
                }
            }
            catch { }
            GetServiceDetails();
            return isUpdatable;
        }

        /// <summary>
        /// checks if update is avialble
        /// </summary>
        /// <param name="currentHash"></param>
        /// <param name="currentVersion"></param>
        /// <param name="latestVersionDetails"></param>
        /// <returns></returns>
        bool IsUpdateAvailable(
            string currentHash,
            string currentVersion,
            LatestVersionDetails latestVersionDetails
        )
        {
            if (
                new Version(currentVersion) < new Version(latestVersionDetails.LatestVersion)
                && latestVersionDetails.LatestSHA != currentHash
            )
            {
                return true;
            }
            //if (new Version(currentVersion) > new Version(latestVersionDetails.LatestVersion)) return false;
            //if (latestVersionDetails.LatestSHA == currentHash) return false;

            return false;
        }

        /// <summary>
        /// checks if an url can be fetched
        /// applies proxy if the settings are in the app.config
        /// </summary>
        /// <param name="link"></param>
        /// <returns></returns>
        internal bool CheckIfLinksLive(string link)
        {
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(link);
                req.Method = "HEAD";
                req.Timeout = 30000;
                if (Properties.Settings.Default.IsProxy)
                {
                    var prxy = new WebProxy(Properties.Settings.Default.ProxyUri, true)
                    {
                        Credentials = new NetworkCredential(
                            Properties.Settings.Default.ProxyUser,
                            Properties.Settings.Default.ProxyPassword
                        ),
                    };
                    req.Proxy = prxy;
                }
                using (HttpWebResponse resp = (HttpWebResponse)(req.GetResponse()))
                {
                    return resp.ContentLength > 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}

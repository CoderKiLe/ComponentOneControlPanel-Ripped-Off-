using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Controls
{
    /// <summary>
    /// customizing webclient as per needs
    /// fetching timeout from the app.config file
    /// </summary>
    internal class C1WebClient : WebClient
    {
        private int DefaultTimeout = Properties.Settings.Default.InternetTimeOut;
        protected override WebRequest GetWebRequest(Uri uri)
        {
            WebRequest webRequest = base.GetWebRequest(uri);
            if (webRequest != null)
            {
                webRequest.Timeout = DefaultTimeout;

            }
            return webRequest;
        }
        
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public delegate void DownloadProgressHandler(long bytesRead, long totalBytes, object userData);

    public class Downloader
    {
        private const int c_BufferSize = 1024;
        private ManualResetEvent _stopEvent = new ManualResetEvent(false);
        public bool DownloadCancelled { get; set; }

        public void Download(
            string url,
            DownloadProgressHandler progressHandler,
            object userData,
            out byte[] data
        )
        {
            _stopEvent = new ManualResetEvent(false);
            DownloadCancelled = false;
            WebRequest request = null;
            WebResponse response = null;
            Stream responseStream = null;
            bool result = true;
            MemoryStream dataStream = null;
            data = null;
            if (
                Uri.TryCreate(
                    Properties.Settings.Default.OriginalDownloadLink,
                    UriKind.Absolute,
                    out Uri fstUrl
                )
                && Uri.TryCreate(
                    Properties.Settings.Default.ReplaceDownloadLink,
                    UriKind.Absolute,
                    out Uri scndUri
                )
            )
            {
                url = url.Replace(
                    Properties.Settings.Default.OriginalDownloadLink,
                    Properties.Settings.Default.ReplaceDownloadLink
                );
            }
            try
            {
                try
                {
                    //
                    request = WebRequest.Create(new Uri(url));
                    if (!string.IsNullOrEmpty(Properties.Settings.Default.ProxyUri))
                    {
                        var prxy = new WebProxy(Properties.Settings.Default.ProxyUri, true)
                        {
                            Credentials = new NetworkCredential(
                                Properties.Settings.Default.ProxyUser,
                                Properties.Settings.Default.ProxyPassword
                            ),
                        };
                        request.Proxy = prxy;
                    }
                    request.Timeout = 30000;
                    if (request is HttpWebRequest)
                        ((HttpWebRequest)request).UserAgent =
                            "Mozilla/4.0 (compatible; MS Web Services Client Protocol 2.0.50727.5477)";
                    //
                    IAsyncResult ar = request.BeginGetResponse(null, null);
                    int wh = WaitHandle.WaitAny(
                        new WaitHandle[] { _stopEvent, ar.AsyncWaitHandle }
                    );
                    if (wh == 1)
                    {
                        //
                        response = request.EndGetResponse(ar);

                        //
                        long dataSize;
                        string strContentLength = response.Headers["Content-Length"];
                        if (
                            strContentLength == null
                            || !long.TryParse(strContentLength, out dataSize)
                        )
                            dataSize = -1;

                        //
                        responseStream = response.GetResponseStream();
                        responseStream.ReadTimeout = 300000;
                        //  read data
                        byte[] buffer = new byte[c_BufferSize];
                        while (true)
                        {
                            ar = responseStream.BeginRead(buffer, 0, buffer.Length, null, null);

                            wh = WaitHandle.WaitAny(
                                new WaitHandle[] { _stopEvent, ar.AsyncWaitHandle }
                            );
                            if (wh == 1)
                            {
                                int bytesRead = responseStream.EndRead(ar);

                                if (bytesRead > 0)
                                {
                                    if (dataStream == null)
                                        dataStream = new MemoryStream();
                                    dataStream.Write(buffer, 0, bytesRead);

                                    // If a registered progress-callback, inform it of our
                                    // download progress so far.
                                    if (progressHandler != null)
                                        progressHandler(dataStream.Length, dataSize, userData);
                                }
                                else
                                    break;
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("Done");
                                result = false;
                                break;
                            }
                        }
                    }
                    else
                    {
                        result = false;
                    }

                    if (result && dataStream != null)
                        data = dataStream.ToArray();
                }
                catch (Exception e)
                {
                    result = false;
                }
            }
            finally
            {
                if (request != null)
                {
                    request.Abort();
                    request = null;
                }
                if (response != null)
                {
                    response.Close();
                    response = null;
                }
                if (responseStream != null)
                {
                    responseStream.Close();
                    responseStream = null;
                }
            }
        }

        public void Stop()
        {
            DownloadCancelled = true;
            _stopEvent.Set();
        }
    }
}

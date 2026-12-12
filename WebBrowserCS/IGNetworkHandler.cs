using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace WebBrowserCS
{
    public class IGNetworkHandler
    {
        string defaultPath = "file:///" + AppDomain.CurrentDomain.BaseDirectory + "html/";
        string defaultBrowserpath = Properties.Settings.Default.BrowserPrefix;
        string actHome;
        string defaultOLPage = Properties.Settings.Default.OLHome;
        Options options = new Options();
        DeveloperOptions devoptions;

        public delegate void OnOLStateChanged(bool online);
        public event OnOLStateChanged OlStateChanged;

        public IGNetworkHandler(BrowserCS browserCS = null)
        {
            if (browserCS != null) devoptions = new DeveloperOptions(browserCS);
            else devoptions = new DeveloperOptions();
            actHome = defaultPath + "home.html";
            checkOnlinePage();
        }

        public string Check_mode(string url)
        {
            url = url.ToLower();
            if (url.StartsWith("http://")) url = url.Substring(7);
            else if (url.StartsWith("https://")) url = url.Substring(8);

            if (url.StartsWith(defaultBrowserpath))
            {
                url = url.Substring(defaultBrowserpath.Length);
                url = url.TrimEnd('/');
                switch (url)
                {
                    case "offlinehome": return defaultPath + "home.html";
                    case "onlinehome": return defaultOLPage;
                    case "settings":
                    case "options": options.Show(); options.BringToFront(); return "about:blank";
                    case "devoptions": devoptions.Show(); devoptions.BringToFront(); return "about:blank";
                    default: return actHome;
                }
            }
            return "false";
        }

        private async void checkOnlinePage()
        {
            bool result = await RemoteFileExists(defaultOLPage);
            if (result) actHome = defaultOLPage;
            OlStateChanged?.Invoke(result);
        }

        ///BAD IT MAKES ALL TABS FREEZE
        /// Checks the file exists or not.
        ///
        /// The URL of the remote file.
        /// True : If the file exits, False if file not exists
        private async Task<bool> RemoteFileExists(string url)
        {
            bool result = false;
            try
            {
                //Creating the HttpWebRequest
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                //Setting the Request method HEAD, you can also use GET too.
                request.Method = "HEAD";
                //Getting the Web Response.
                HttpWebResponse response;
                response = await request.GetResponseAsync() as HttpWebResponse;
                //Returns TRUE if the Status code == 200

                result = (response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Moved || response.StatusCode == HttpStatusCode.Redirect);
                response.Close();
                return result;
            }
            catch
            {
                //Any exception will return false.
                return result;
            }
        }
    }
}

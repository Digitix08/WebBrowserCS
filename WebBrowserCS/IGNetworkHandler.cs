using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace WebBrowserCS
{
    public class IGNetworkHandler
    {
        string defaultPath = "file:///" + AppDomain.CurrentDomain.BaseDirectory + "html/";
        string defaultBrowserpath = Properties.Settings.Default.BrowserPrefix;
        string actHome;
        string defaultsearch = Convert.ToString(Properties.Settings.Default.DefaultSearch);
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
            switch (defaultsearch)
            {
                case "4": defaultsearch = Properties.Settings.Default.Search1; break;
                case "3": defaultsearch = Properties.Settings.Default.Search2; break;
                case "2": defaultsearch = Properties.Settings.Default.Search3; break;
                case "1": defaultsearch = Properties.Settings.Default.Search4; break;
                case "0": defaultsearch = Properties.Settings.Default.Search5; break;
                default: break;
            }
            checkOnlinePage();
        }

        public string Check_mode(string url, bool RefusePopups = false)
        {
            if (url.StartsWith("http://")) url = url.Substring(7);
            else if (url.StartsWith("https://")) url = url.Substring(8);

            if (!url.StartsWith(defaultBrowserpath))
                return "false";
            try
            {
                Uri uri = new Uri(url);
                url = uri.Host;
                string query = uri.Query;
                NameValueCollection queryArgs = new NameValueCollection();
                if (!string.IsNullOrEmpty(query)) queryArgs = HttpUtility.ParseQueryString(query);
                string searchString = "";
                if (queryArgs["q"] != null) searchString = queryArgs["q"];
                switch (url)
                {
                    /*case "home":
                        {
                            if (!string.IsNullOrEmpty(Properties.Settings.Default.HomePage))
                            {
                                string HomeUrl = Properties.Settings.Default.HomePage;
                                string OrigHomeUrl = Properties.Settings.Default.HomePage;
                                if (HomeUrl.StartsWith("http://")) HomeUrl = HomeUrl.Substring(7);
                                else if (HomeUrl.StartsWith("https://")) HomeUrl = HomeUrl.Substring(8);
                                if (HomeUrl.StartsWith(defaultBrowserpath))
                                    try
                                    {
                                        HomeUrl = new Uri(HomeUrl).Host;
                                        if (HomeUrl != "home") return Properties.Settings.Default.HomePage;
                                    } catch { }
                                string ParsedHome = Check_mode(OrigHomeUrl, true);
                                if (ParsedHome != "false") return ParsedHome;
                                return OrigHomeUrl;
                            }
                            return actHome;
                        }*/
                    case "offlinehome": return defaultPath + "home.html";
                    case "onlinehome": return defaultOLPage;
                    case "settings":
                    case "options": if (!RefusePopups) { options.Show(); options.BringToFront(); } return "about:blank";
                    case "devoptions": if (!RefusePopups) { devoptions.Show(); devoptions.BringToFront(); } return "about:blank";
                    case "defaultsearch": return defaultsearch + searchString;
                    case string s when s.Contains("search") && int.TryParse(s.Substring(6), out int n):
                        switch (n)
                        {
                            case 1: return Properties.Settings.Default.Search1 + searchString;
                            case 2: return Properties.Settings.Default.Search2 + searchString;
                            case 3: return Properties.Settings.Default.Search3 + searchString;
                            case 4: return Properties.Settings.Default.Search4 + searchString;
                            case 5: return Properties.Settings.Default.Search5 + searchString;
                            default: return defaultsearch + searchString;
                        }
                    default: return actHome;
                }
            }
            catch { return "false"; }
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

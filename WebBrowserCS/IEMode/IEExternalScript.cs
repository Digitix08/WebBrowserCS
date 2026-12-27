using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.Extensions;

namespace WebBrowserCS.IEMode
{
    [ComVisible(true)]
    public class IEExternalScript
    {
        SCRErrorIE ScrError = new SCRErrorIE();
        SCRErrorIEControl ScrErrorCtrl = new SCRErrorIEControl();
        bool IsInTab = false;
        IEWebview IETab;
        IEWindow IEWindow;
        BrowserCS TabbedWindow;
        ExtensionLoader ExtLoad;

        public UserControl createElement(IEWebview sender, BrowserCS parent)
        {
            if (sender is IEWebview)
            {
                IsInTab = true;
                ScrError.Dispose();
                IETab = sender;
                TabbedWindow = parent;
                ExtLoad = new ExtensionLoader(parent);
                return ScrErrorCtrl;
            }
            return null;
        }

        public SCRErrorIE createStandaloneElement(IEWindow sender)
        {
            if (sender is IEWindow)
            {
                ScrErrorCtrl.Dispose();
                IEWindow = sender;
                return ScrError;
            }
            return null;
        }

        public void log(string s)
        {
            if (IsInTab) ScrErrorCtrl.Log(s);
            else ScrError.Log(s);
        }

        public void info(string s)
        {
            if (IsInTab) ScrErrorCtrl.Info(s);
            else ScrError.Info(s);
        }
        public void warn(string s)
        {
            if (IsInTab) ScrErrorCtrl.Warn(s);
            else ScrError.Warn(s);
        }
        public void error(string s)
        {
            if (IsInTab) ScrErrorCtrl.Error(s);
            else ScrError.Error(s);
        }
        public void debug(string s)
        {
            if (IsInTab) ScrErrorCtrl.Deblog(s);
            else ScrError.Deblog(s);
        }
        public void clear()
        {
            if (IsInTab) ScrErrorCtrl.Clrlog();
            else ScrError.Clrlog();
        }

        public string GetBrowserVer()
        {
            return "WebBrowserCS v" + Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        public string GetSearchEngines(string callerURL)
        {
            if (callerURL != null)
            {
                JArray searchEngines = new JArray();
                if (CheckEmpty(Properties.Settings.Default.Search1)) searchEngines.Add(Properties.Settings.Default.Search1);
                if (CheckEmpty(Properties.Settings.Default.Search2)) searchEngines.Add(Properties.Settings.Default.Search2);
                if (CheckEmpty(Properties.Settings.Default.Search3)) searchEngines.Add(Properties.Settings.Default.Search3);
                if (CheckEmpty(Properties.Settings.Default.Search4)) searchEngines.Add(Properties.Settings.Default.Search4);
                if (CheckEmpty(Properties.Settings.Default.Search5)) searchEngines.Add(Properties.Settings.Default.Search5);
                return JsonConvert.SerializeObject(new { SearchEngines = searchEngines });
            }
            else return null;
        }

        private bool CheckEmpty(string text)
        {
            return text != null && text.Length > 0 && text != "undefined";
        }

        public string GetAvailableTabs(string callerURL)
        {
            if (callerURL != null && IsInTab)
            {
                JArray tabs = new JArray();
                string[][] NewTabs = TabbedWindow.AvailTabs.ToArray();
                for (int i = 0; i < NewTabs.Length; i++) {
                    JObject tab = new JObject
                    {
                        ["name"] = NewTabs[i][0],
                        ["command"] = NewTabs[i][1]
                    };
                    if (NewTabs[i].Length > 2) {
                        tab["callsign"] = NewTabs[i][2];
                    }
                    tabs.Add(tab);
                }
                return JsonConvert.SerializeObject(new { AvailableTabs = tabs });
            }
            else return null;
        }

        public void NewIETab(string callerURL, string URLToGo = null)
        {
            if (callerURL != null) TabbedWindow.NewTab(URLToGo, "IETab");
        }

        public void NewChromiumTab(string callerURL, string URLToGo = null)
        {
            if (callerURL != null) TabbedWindow.NewTab(URLToGo, "ChromiumTab");
        }

        public void NewUserTab(string callerURL, string tabID, string URLToGo = null)
        {
            var Tabs = TabbedWindow.newTabToolStripMenuItem;
            for(int i=0; i< Tabs.DropDownItems.Count; i++){
                ToolStripItem Tab = Tabs.DropDownItems[i];
                if (Tab.Tag!=null && !string.IsNullOrEmpty(Tab.Tag.ToString())){
                    string Tag = Tab.Tag.ToString();
                    if (Tag.EndsWith(tabID)){
                        ExtLoad.LaunchExtension(Tag, tabID, true, URLToGo);
                    }
                }
            } 
        }

        public void SendData(object sender, bool JsDisable)
        {
            if (sender is UserControl)
            {
                if (IsInTab) ScrErrorCtrl.SendData(JsDisable);
            }
        }

        public void LogError(object sender, string page, string row, string column, string error, string text)
        {
            if (sender is UserControl)
            {
                if (IsInTab) ScrErrorCtrl.LogError(page, row, column, error, text);
            }
            else if (sender is Form)
            {
                ScrError.LogError(page, row, column, error, text);
            }
        }

        public void LogNaviChange(object sender, string page)
        {
            if (sender is UserControl)
            {
                if (IsInTab) ScrErrorCtrl.LogNaviChange(page);
            }
            else if (sender is Form)
            {
                ScrError.LogNaviChange(page);
            }
        }
    }
}

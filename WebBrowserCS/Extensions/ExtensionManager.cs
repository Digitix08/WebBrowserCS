using IGExtensionCS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.CtrlObj;

namespace WebBrowserCS.Extensions
{
    public class ExtensionManager
    {
        public CommonBrowser Common;
        public ExtensionLoader ExtV1Load;
        public ExtensionLoaderNew ExtV2Load;
        public EXTLogger ExtLog;
        public List<IExtension> ExtV2Tabs = new List<IExtension>();
        public List<IExtension> ExtV2Windows = new List<IExtension>();
        public List<IExtension> ExtV2Others = new List<IExtension>();
        public List<DummyTab> ExtV1Tabs = new List<DummyTab>();
        public List<DummyWindow> ExtV1Windows = new List<DummyWindow>();

        public delegate void OnTabV1Launched(string id, DummyTab metadata, Control extension);
        public event OnTabV1Launched TabV1Launched;
        public delegate void OnTabV2Launched(string id, IntPtr handle, IExtension extension);
        public event OnTabV2Launched TabV2Launched;
        public delegate void OnExtV1Ready(List<DummyTab> tabs, List<DummyWindow>windows);
        public event OnExtV1Ready ExtV1Ready;
        public delegate void OnExtV2Ready(List<IExtension> tabs, List<IExtension> windows, List<IExtension>others);
        public event OnExtV2Ready ExtV2Ready;

        public ExtensionManager(CommonBrowser common)
        {
            Common = common;
            ExtV1Load = new ExtensionLoader(this);
            ExtV2Load = new ExtensionLoaderNew(this);
            ExtLog = new EXTLogger();
        }

        public void LoadExtV1()
        {
            ExtV1Tabs.Clear();
            ExtV1Windows.Clear();
            ExtV1Load.LoadExtensions();
            ExtV1Ready?.Invoke(ExtV1Tabs, ExtV1Windows);
        }
        
        public void LoadExtV2()
        {
            ExtV2Tabs.Clear();
            ExtV2Windows.Clear();
            ExtV2Others.Clear();
            ExtV2Load.LoadExtensions();
            ExtV2Ready?.Invoke(ExtV2Tabs, ExtV2Windows, ExtV2Others);
        }

        public void ShowExtLog()
        {
            ExtLog.Show();
            ExtLog.BringToFront();
        }

        private string CalculateGUID(string seed)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(seed));
                return new Guid(hash.Take(16).ToArray()).ToString();
            }
        }

        public void ProcessTab(string Name, string[] args)
        {
            if (args[0] != null && args[1] != null)
            {
                DummyTab OldTab = new DummyTab()
                {
                    Name = Name,
                    DllName = args[0],
                    ClassName = args[1],
                    Id = CalculateGUID(Name + ":" + args[0] + "." + args[1])
                };
                ExtV1Tabs.Add(OldTab);
            }
        }

        public void ProcessTab(IExtension extension)
        {
            if (extension != null) ExtV2Tabs.Add(extension);
        }

        public void LaunchExtension(string Id, bool IsTab = false, string Vars = "")
        {
            DummyTab tabOld = ExtV1Tabs.Find(x => x.Id == Id);
            DummyWindow windowOld = ExtV1Windows.Find(x => x.Id == Id);
            if (tabOld != null || windowOld != null)
            {
                ExtV1Load.LaunchExtension(tabOld, windowOld, Id, IsTab, Vars);
                return;
            }
            IExtension tabNew = ExtV2Tabs.Find(x => x.Id == Id);
            IExtension windowNew = ExtV2Windows.Find(x => x.Id == Id);
            if (tabNew != null || windowNew != null)
            {
                ExtV2Load.LaunchExtension(tabNew, windowNew, Id, IsTab, Vars);
                return;
            }
            ExtLog.error("Invalid extension call executed!" + Environment.NewLine + "ID: " + Id);
        }

        public void LoadTab(string id, DummyTab metadata, UserControl tab)
        {
            TabV1Launched?.Invoke(id, metadata, tab);
        }

        public void LoadTab(string id, IntPtr handle, IExtension controller)
        {
            TabV2Launched?.Invoke(id, handle, controller);
        }

        public void ProcessWindow(string Name, string[] args)
        {
            if (args[0] != null && args[1] != null)
            {
                DummyTab OldTab = new DummyTab()
                {
                    Name = Name,
                    DllName = args[0],
                    ClassName = args[1],
                    Id = CalculateGUID(Name + ":" + args[0] + "." + args[1])
                };
                ExtV1Tabs.Add(OldTab);
            }
        }
        public void ProcessWindow(IExtension extension)
        {
            if (extension != null) ExtV2Windows.Add(extension);
        }

        public void ProcessOther(IExtension extension)
        {
            if (extension != null) ExtV2Others.Add(extension);
        }

        public void AddHistory(HistoryEntry entry, IExtension extens)
        {
            Control TheExt = new Control() { Name = extens.Name, Tag = extens.Id };
            string url = entry.Url;
            string time = entry.Time;
            string title = url;
            DateTime dateTime;
            if (!String.IsNullOrEmpty(entry.Title)) title = entry.Title;

            if (!DateTime.TryParse(time, out dateTime))
            {
                dateTime = DateTime.Now;
            }

            Common.AppendHistory(url, dateTime, TheExt);
        }
    }
}

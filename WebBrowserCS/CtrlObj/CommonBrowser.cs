using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.Extensions;

namespace WebBrowserCS.CtrlObj
{
    public class CommonBrowser
    {
        public IGNetworkHandler IGNet;
        public ExtensionManager ExtMng;
        public MainHistory History;

        public delegate void OnNavigate(string url);
        public event OnNavigate NavigateTo;
        public event OnNavigate NavigateNewTo;
        public delegate Form OnFormRequested();
        public event OnFormRequested FormRequested;
        public CommonBrowser()
        {
            ExtMng = new ExtensionManager(this);
            IGNet = new IGNetworkHandler(this);
            History = new MainHistory(this);
        }

        public Form GetForm()
        {
            return FormRequested?.Invoke();
        }

        public void Navigate_New(string url)
        {
            NavigateNewTo?.Invoke(url);
        }

        public void Navigate(string url)
        {
            NavigateTo?.Invoke(url);
        }

        public void AppendHistory(string url, DateTime time, Control caller)
        {
            History.Add(url, caller, time);
        }

        public void ShowHistory()
        {
            History.Show();
            History.BringToFront();
        }
    }
}

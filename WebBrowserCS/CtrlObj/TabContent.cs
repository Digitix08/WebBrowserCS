using IGExtensionCS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.controls;

namespace WebBrowserCS.CtrlObj
{
    class TabContent
    {
        public Panel Panel;
        public Tab Tab;
    }
    class ExtensionTab
    {
        public Control HostCtrl;
        public IExtension Extension;
    }
}

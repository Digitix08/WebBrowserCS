using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IGExtensionCS;

namespace WebBrowserCS.Extensions
{
    class ExtLoadHost : IHostContext
    {
        ExtensionLoaderNew loader;

        public void SetLoader(ExtensionLoaderNew theLoader) { loader = theLoader; }

        public void OpenTab(string title, object content) { }

        public void CloseTab(object tab) { }

        public void Log(string message) { loader.LogExtension(message); }

        public void RegisterCommand(ExtensionCommand command) { }

        public string ProcessURI(string uri, bool RefusePopups) { return loader.ProcessURI(uri, RefusePopups); }

        public IEnumerable<HistoryEntry> GetHistory() { return null; }
    }

    public class ExtensionLoaderNew
    {
        ExtLoadHost TheHost;
        ExtensionManager Host;
        string ExtFile = "AvailableExtensions.txt";
        string[] ExtDelimit = new string[] { "_;_" };
        private readonly string nl = Environment.NewLine;
        public ExtensionLoaderNew(ExtensionManager caller)
        {
            Host = caller;
        }

        public void LoadExtensions()
        {
            TheHost = new ExtLoadHost();
            TheHost.SetLoader(this);

            if (File.Exists(ExtFile)) using (StreamReader extens = new StreamReader(ExtFile))
                {
                    string line = extens.ReadLine();
                    while (line != null)
                    {
                        if (!String.IsNullOrWhiteSpace(line) && line[0] != '#')
                        {
                            //we care about args[1]
                            //string Name = line.Substring(0, line.IndexOf("_;_"));
                            //to identify later
                            // (Host);
                            //

                            line = line.Substring(line.IndexOf("_;_") + 3, line.Length - line.IndexOf("_;_") - 3);
                            string[] args = line.Split(ExtDelimit, StringSplitOptions.None);
                            Assembly DLL;
                            string path = Host.ResolveDLL(args[0]);
                            if (path != null)
                            {
                                Host.ResolvePath(Path.GetDirectoryName(path));
                                try
                                {
                                    DLL = Assembly.LoadFile(path);
                                    foreach (Type type in DLL.GetTypes())
                                    {
                                        if (typeof(IExtension).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                                        {
                                            var ext = (IExtension)Activator.CreateInstance(type);
                                            Host.ExtV2Locations.Add(new ExtensionLoc() { Id = ext.Id, Path = path });
                                            ext.OnLoaded();

                                            //detect features
                                            if (ext is ITab)
                                            {
                                                Host.ProcessTab(ext); //to be filled
                                            }

                                            if (ext is IWindow winExt)
                                            {
                                                Host.ProcessWindow(ext);
                                            }

                                            if (!(ext is ITab) && !(ext is IWindow))
                                            {
                                                Host.ProcessOther(ext);
                                                ext.Initialize(TheHost);
                                            }

                                            if (ext is ICommands cmdExt)
                                            {
                                                //foreach (var cmd in cmdExt.GetCommands()) ;
                                                //Host.RegisterCommand(cmd);
                                            }

                                            if (ext is ILoadable loadExt)
                                            {
                                                // this extension can load other extensions
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    if (ex is System.BadImageFormatException) { LogExtError("Invalid extension runtime version; 32 bit extensions need the anycpu build!" + nl + "The build you are using is not compatible with this extension." + nl + "Details:" + nl + "IGExtension v2" + nl + "Details:" + nl + path + nl + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                                    else if (ex is System.ArgumentNullException) { LogExtError("Invalid extension call mode: The extension you are trying to load is not V2." + nl + "Details:" + nl + "IGExtension v2" + nl + "Details:" + nl + path + nl + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                                    else { LogExtError(ex.ToString(), ex.StackTrace, ex.Source, ex.HResult.ToString()); }
                                }
                            }
                            else { ErrorExtension("The file " + args[0] + " does not exist"); }
                        }
                        line = extens.ReadLine();
                    }
                }
        }

        public void LaunchExtension(IExtension window, IExtension tab, string Id, bool IsTab, string vars = "")
        {
            if (!(window is IWindow) && !(tab is ITab))
            {
                ErrorExtension("Invalid extension: The extension you are trying to start cannot be started." + nl + "ID: " + Id);
                return;
            }
            if (IsTab && !(tab is ITab))
            {
                ErrorExtension("Invalid extension call mode: The extension you are using does not support tabs." + nl + "ID: " + Id);
                return;
            }
            if (!IsTab && !(window is IWindow))
            {
                ErrorExtension("Invalid extension call mode: The extension you are using does not support windows." + nl + "ID: " + Id);
                return;
            }
            ExtensionLoc extLoc = Host.ExtV2Locations.Find(x => x.Id == Id);
            string originalDir = Directory.GetCurrentDirectory();
            if (extLoc.Path != null && File.Exists(extLoc.Path))
            {
                string extDir = Path.GetDirectoryName(extLoc.Path);
                if (!string.IsNullOrEmpty(extDir)) { Directory.SetCurrentDirectory(extDir); }//yea lets just BLATANTLY LIE
                if (IsTab)
                {
                    try
                    {
                        tab = (IExtension)Activator.CreateInstance(tab.GetType());//fixes some pretty nasty bugs
                        tab.Initialize(TheHost);
                        ITab TheTab = (ITab)tab;
                        TheTab.OnTabOpened();
                        if (!(tab is IExtensionContent)) { MessageBox.Show("extension doen not declare content!"); return; }
                        IExtensionContent handle = (IExtensionContent)tab;
                        IntPtr hwnd = handle.CreateContentHandle();
                        Host.LoadTab(Id, hwnd, tab);
                    }
                    catch (Exception ex)
                    {
                        if (ex is System.BadImageFormatException) { LogExtError("Invalid extension runtime version; 32 bit extensions need the anycpu build!" + nl + "The build you are using is not compatible with this extension." + nl + "Details:" + nl + "IGExtension v2" + nl + "Name: " + tab.Name + nl + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                        else if (ex is System.ArgumentNullException) { LogExtError("Invalid extension call mode: The extension you are using does not support tabs." + nl + "Details:" + nl + "IGExtension v2" + nl + "Name: " + tab.Name + nl + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                        else { LogExtError(ex.ToString(), ex.StackTrace, ex.Source, ex.HResult.ToString()); }
                    }
                    finally
                    {
                        Directory.SetCurrentDirectory(originalDir);
                    }
                }
                else
                {
                    try
                    {
                        window = (IExtension)Activator.CreateInstance(window.GetType());//fixes some pretty nasty bugs
                        window.Initialize(TheHost);
                        IWindow TheWindow = (IWindow)window;
                        if (window is IHistory TheHist)
                            TheHist.HistoryNewEntry += HistoryEntry => { Host.AddHistory(HistoryEntry, window); };
                        TheWindow.OnWindowOpened();
                    }
                    catch (Exception ex)
                    {
                        if (ex is System.BadImageFormatException) { LogExtError("Invalid extension runtime version; 32 bit extensions need the anycpu build!" + nl + "The build you are using is not compatible with this extension." + nl + "Details:" + nl + "IGExtension v2" + nl + "Name: " + tab.Name + nl + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                        else if (ex is System.ArgumentNullException) { LogExtError("Invalid extension call mode: The extension you are using does not support windows." + nl + "Details:" + nl + "IGExtension v2" + nl + "Name: " + tab.Name + nl + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                        else { LogExtError(ex.ToString(), ex.StackTrace, ex.Source, ex.HResult.ToString()); }
                    }
                    finally
                    {
                        Directory.SetCurrentDirectory(originalDir);
                    }
                }
            }
            else ErrorExtension("The extension with id " + Id + " does not exist");
        }

        public void LogExtension(string message)
        {
            Host.ExtLog.log(message);
        }
        public void ErrorExtension(string message)
        {
            Host.ExtLog.error(message);
        }
        public void LogExtError(string message, string stacktrace, string source, string hresult)
        {
            string msg = "Exception in Extension!" + nl
                + "Message: " + message + nl
                + "HRESULT: " + hresult + nl
                + "Stack Trace:" + nl
                + stacktrace + nl;
            ErrorExtension(msg);
        }
        public string ProcessURI(string uri, bool RefusePopups)
        {
            return Host.Common.IGNet.Check_mode(uri, RefusePopups);
        }
    }
}
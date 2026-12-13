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

        public string ProcessURI(string uri) { return loader.ProcessURI(uri); }

        public IEnumerable<HistoryEntry> GetHistory() { return null; }
    }

    public class ExtensionLoaderNew
    {
        ExtLoadHost TheHost;
        internal List<IExtension> extensions = new List<IExtension>();
        BrowserCS Host;
        string ExtFile = "AvailableExtensions.txt";
        string[] ExtDelimit = new string[] { "_;_" };
        public ExtensionLoaderNew(BrowserCS caller)
        {
            Host = caller;
        }

        public void LoadExtensions()
        {
            TheHost = new ExtLoadHost();
            TheHost.SetLoader(this);

            if (File.Exists(ExtFile))
            {
                StreamReader extens = new StreamReader(ExtFile);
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
                        string path = Directory.GetCurrentDirectory() + "\\" + args[0];
                        Assembly DLL;

                        if (File.Exists(path)) { try
                            {
                                DLL = Assembly.LoadFile(path);
                                foreach (Type type in DLL.GetTypes())
                                {
                                    if (typeof(IExtension).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                                    {
                                        var ext = (IExtension)Activator.CreateInstance(type);
                                        extensions.Add(ext);
                                        ext.OnLoaded();

                                        //detect features
                                        if (ext is ITab)
                                        {
                                            Host.ProcessTab(ext.Name, ext.Id, args, true); //to be filled
                                        }

                                        if (ext is IWindow winExt)
                                        {
                                            Host.ProcessWindow(ext.Name, ext.Id, args, true);
                                        }

                                        if (!(ext is ITab) && !(ext is IWindow))
                                        {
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
                                if (ex is System.BadImageFormatException || ex is System.Reflection.TargetInvocationException) { LogExtError("The build you are using is not compatible with this extension." + Environment.NewLine + "Details:" + Environment.NewLine + "IGExtension v2" + Environment.NewLine + "Details:" + Environment.NewLine + path + Environment.NewLine + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                                else { LogExtError(ex.Message, ex.StackTrace, ex.Source, ex.HResult.ToString()); }
                            }
                        }
                        else { ErrorExtension("The file " + path + " does not exist"); }
                    }
                    line = extens.ReadLine();
                }
                extens.Close();
            }
        }
        public void LaunchExtension(string tag, bool isTab, string vars = "")
        {
            if (extensions.Any(x => x.Id == tag.ToString()))
            {
                IExtension TheExt = extensions.FirstOrDefault(x => x.Id == tag.ToString());
                if (TheExt != null)
                {
                    TheExt = (IExtension)Activator.CreateInstance(TheExt.GetType());//fixes some pretty nasty bugs
                }
                if (TheExt is ITab TheTab && isTab)
                {
                    try
                    {
                        TheExt.Initialize(TheHost);
                        TheTab.OnTabOpened();
                        if (!(TheExt is IExtensionContent)) MessageBox.Show("extension doen not declare content!");
                        IExtensionContent handle = (IExtensionContent)TheExt;
                        IntPtr hwnd = handle.CreateContentHandle();
                        Host.LoadTab(hwnd, TheExt);
                    }
                    catch (Exception ex)
                    {
                        if (ex is System.BadImageFormatException || ex is System.Reflection.TargetInvocationException) { MessageBox.Show("The build you are using is not compatible with this extension." + Environment.NewLine + "Details:" + Environment.NewLine + "IGExtension v2" + Environment.NewLine + "Name: " + TheExt.Name, "Invalid extension runtime version. 32 bit extensions need the anycpu build!"); }
                        else if (ex is System.ArgumentNullException) { MessageBox.Show("The extension you are using does not support tabs." + Environment.NewLine + "Details:" + Environment.NewLine + "IGExtension v2" + Environment.NewLine + "Name: " + TheExt.Name, "Invalid extension call mode"); }
                        else { LogExtError(ex.Message, ex.StackTrace, ex.Source, ex.HResult.ToString()); }
                    }
                }
                else if (!(TheExt is ITab) && isTab)
                {
                    ErrorExtension("The extension you are using does not support tabs." + Environment.NewLine + "Details: " + Environment.NewLine + "IGExtension v2" + Environment.NewLine + "Name: " + TheExt.Name);
                }
                else if(TheExt is IWindow TheWindow)
                {
                    try
                    {
                        TheExt.Initialize(TheHost);
                        if(TheExt is IHistory TheHist)
                            TheHist.HistoryNewEntry += HistoryEntry => { AddHistory(HistoryEntry, TheExt); };
                        TheWindow.OnWindowOpened();
                    }
                    catch (Exception ex)
                    {
                        if (ex is System.BadImageFormatException || ex is System.Reflection.TargetInvocationException) { LogExtError("The build you are using is not compatible with this extension." + Environment.NewLine + "Details:" + Environment.NewLine + "IGExtension v2" + Environment.NewLine + "Name: " + TheExt.Name + Environment.NewLine + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                        if (ex is System.ArgumentNullException) { LogExtError("The extension you are using does not support tabs." + Environment.NewLine + "Details:" + Environment.NewLine + "IGExtension v2" + Environment.NewLine + "Name: " + TheExt.Name + Environment.NewLine + "More Info: " + ex.Message, ex.StackTrace, ex.StackTrace, ex.HResult.ToString()); }
                    }
                }
            }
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
            string msg = "Exception in Extension!" + Environment.NewLine
                + "Message: " + message + Environment.NewLine
                + "HRESULT: " + hresult + Environment.NewLine
                + "Stack Trace:" + Environment.NewLine
                + stacktrace + Environment.NewLine;
            ErrorExtension(msg);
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

            Host.AppendHistory(url, dateTime, TheExt);
        }
        public string ProcessURI(string uri)
        {
            string result = Host.igNet.Check_mode(uri);
            if (result != "false") return result;
            else return uri;
        }
    }
}

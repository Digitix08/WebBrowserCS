using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserCS.Extensions
{
    public class ExtensionLoader
    {
        ExtensionManager Host;
        string ExtFile = "AvailableExtensions.txt";
        string[] ExtDelimit = new string[] { "_;_" };
        public ExtensionLoader(ExtensionManager caller)
        {
            Host = caller;
        }

        /***************** EXT V1 LOADER *********************
        This class is only to be used to load OLD (1.2.x) extensions!
        Note: for the forever asking, args is structured as
        Name IS NOT in args!
        args[0] is dllName
        args[1] is callsign
        args[2] is "isTab" flag
        Note2: By LYING to the extensions, you can now load extensions
        from extensions/extname or from literally any place in the
        extensions folder
        *****************************************************/
        public void LoadExtensions()
        {
            if (File.Exists(ExtFile)) using (StreamReader extens = new StreamReader(ExtFile))
                {
                    string line = extens.ReadLine();
                    while (line != null)
                    {
                        if (line[0] != '#')
                        {
                            string Name = line.Substring(0, line.IndexOf("_;_"));
                            bool isTab = false;

                            line = line.Substring(line.IndexOf("_;_") + 3, line.Length - line.IndexOf("_;_") - 3);
                            string[] args = line.Split(ExtDelimit, StringSplitOptions.None);
                            if (args.Length >= 3) { if (args[2] == "isTab") { isTab = true; } }
                            string Tag = line;
                            string root = Directory.GetCurrentDirectory();
                            string path = null;
                            if (File.Exists(Path.Combine(root, args[0])))
                                path = Path.Combine(root, args[0]);
                            else if (File.Exists(Path.Combine(root, "extensions", args[0])))
                                path = Path.Combine(root, "extensions", args[0]);
                            else
                            {
                                string extensions = Path.Combine(root, "Extensions");
                                string pathExt;
                                foreach (string folder in Directory.GetDirectories(extensions))
                                {
                                    pathExt = Path.Combine(folder, args[0]);

                                    if (File.Exists(pathExt))
                                    {
                                        path = pathExt;
                                        break;
                                    }
                                }
                            }
                            if (path != null)
                            {
                                Host.ResolvePath(Path.GetDirectoryName(path));
                                args[0] = path;
                                if (isTab)
                                {
                                    Host.ProcessTab(Name, args);
                                }
                                else
                                {
                                    Host.ProcessWindow(Name, args);
                                }
                            }
                            else ErrorExtension("The file " + args[0] + " does not exist");
                        }
                        line = extens.ReadLine();
                    }
                }
        }

        public void LaunchExtension(DummyTab tab, DummyWindow window, string Id, bool IsTab = false, string vars = "")
        {
            string loc;
            string exe;
            string name;

            if (window == null && tab == null)
            {
                ErrorExtension("Invalid extension: The extension you are trying to start does not exist." + Environment.NewLine + "ID: " + Id);
                return;
            }
            if (tab == null && IsTab)
            {
                ErrorExtension("Invalid extension call mode: The extension you are using does not support tabs." + Environment.NewLine + "ID: " + Id);
                return;
            }
            if (window == null && !IsTab)
            {
                ErrorExtension("Invalid extension call mode: The extension you are using does not support windows." + Environment.NewLine + "ID: " + Id);
                return;
            }
            if (IsTab)
            {
                name = tab.Name;
                loc = tab.DllName;
                exe = tab.ClassName;
            }
            else
            {
                name = window.Name;
                loc = window.DllName;
                exe = window.ClassName;
            }

            Assembly DLL;
            Type theType;
            var c = new object();
            MethodInfo method;
            string originalDir = Directory.GetCurrentDirectory();

            if (File.Exists(loc))
            {
                string extDir = Path.GetDirectoryName(loc);
                if (!string.IsNullOrEmpty(extDir)) { Directory.SetCurrentDirectory(extDir); }//yea lets just BLATANTLY LIE
                if (IsTab)
                {
                    try
                    {
                        DLL = Assembly.LoadFrom(loc);
                        theType = DLL.GetType(exe + ".IGTab");
                        c = Activator.CreateInstance(theType);
                        method = theType.GetMethod("init");
                        var tabRaw = method.Invoke(c, new object[] { @vars });
                        if (tabRaw is UserControl tabCtrl)
                        {
                            Host.LoadTab(Id, tab, tabCtrl);
                        }
                        else ErrorExtension("The call did not return the adequate contents for a tab");
                    }
                    catch (Exception ex)
                    {
                        if (ex is System.BadImageFormatException) { ErrorExtension("Invalid extension runtime version: The build you are using is not compatible with this extension." + Environment.NewLine + "Details:" + Environment.NewLine + loc + Environment.NewLine + "Name: " + name); }
                        else if (ex is System.ArgumentNullException) { ErrorExtension("Invalid extension call mode: The extension you are using does not support tabs." + Environment.NewLine + "Details:" + Environment.NewLine + loc + Environment.NewLine + "Name: " + name); }
                        else LogExtError(ex.ToString(), ex.StackTrace, ex.Source, ex.HResult.ToString());
                    }
                    finally
                    {
                        Directory.SetCurrentDirectory(originalDir);
                    }
                }
                else try
                    {
                        DLL = Assembly.LoadFile(loc);
                        theType = DLL.GetType(exe + ".IGExtension");
                        c = Activator.CreateInstance(theType);
                        method = theType.GetMethod("init");
                        method.Invoke(c, new object[] { @vars });
                    }
                    catch (Exception ex)
                    {
                        if (ex is System.BadImageFormatException) { MessageBox.Show("The build you are using is not compatible with this extension." + Environment.NewLine + "Details:" + Environment.NewLine + loc + Environment.NewLine + "Name: " + name, "Invalid extension runtime version"); }
                        else LogExtError(ex.ToString(), ex.StackTrace, ex.Source, ex.HResult.ToString());
                    }
                    finally
                    {
                        Directory.SetCurrentDirectory(originalDir);
                    }
            }
            else ErrorExtension("The file " + loc + " does not exist");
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
            string nl = Environment.NewLine;
            string msg = "Exception in Extension!" + nl
                + "Message: " + message + nl
                + "On: " + source + nl
                + "HRESULT: " + hresult + nl
                + "Stack Trace:" + nl
                + stacktrace + nl;
            ErrorExtension(msg);
        }
    }
}

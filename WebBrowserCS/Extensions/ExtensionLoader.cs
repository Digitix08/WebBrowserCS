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
        BrowserCS Host;
        string ExtFile = "AvailableExtensions.txt";
        string[] ExtDelimit = new string[] { "_;_" };
        public ExtensionLoader(BrowserCS caller)
        {
            Host = caller;
        }

        public void LoadExtensions()
        {
            if (File.Exists(ExtFile))
            {
                StreamReader extens = new StreamReader(ExtFile);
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

                        string path = Directory.GetCurrentDirectory() + "\\" + args[0];

                        if (File.Exists(path))
                        {
                            if (isTab)
                            {
                                Host.ProcessTab(Name, Tag, args);
                            }
                            else
                            {
                                Host.ProcessWindow(Name, Tag, args);
                            }
                        }
                        else ErrorExtension("The file " + path + " does not exist");
                    }
                    line = extens.ReadLine();
                }
                extens.Close();
            }
        }

        public void LaunchExtension(string tag, string name, bool isTab, string vars = "")
        {
            string[] args = tag.Split(ExtDelimit, StringSplitOptions.None);
            string loc = Directory.GetCurrentDirectory() + "\\" + args[0];
            string exe = args[1];

            Assembly DLL;
            Type theType;
            var c = new object();
            MethodInfo method;
            if (File.Exists(loc))
            {
                if (isTab) try
                    {
                        DLL = Assembly.LoadFile(loc);
                        theType = DLL.GetType(exe + ".IGTab");
                        c = Activator.CreateInstance(theType);
                        method = theType.GetMethod("init");
                        var tabRaw = method.Invoke(c, new object[] { @vars });
                        if (tabRaw is UserControl tab)
                        {
                            Host.LoadTabOld(tab, args, name);
                        }
                        else ErrorExtension("The call did not return the adequate contents for a tab");
                    }
                    catch (Exception ex)
                    {
                        if (ex is System.BadImageFormatException || ex is System.Reflection.TargetInvocationException) { ErrorExtension("Invalid extension runtime version: The build you are using is not compatible with this extension." + Environment.NewLine + "Details:" + Environment.NewLine + loc + Environment.NewLine + "Name: " + name); }
                        if (ex is System.ArgumentNullException) { ErrorExtension("Invalid extension call mode: The extension you are using does not support tabs." + Environment.NewLine + "Details:" + Environment.NewLine + loc + Environment.NewLine + "Name: " + name); }
                        else LogExtError(ex.Message, ex.StackTrace, ex.Source, ex.HResult.ToString());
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
                        if (ex is System.BadImageFormatException || ex is System.Reflection.TargetInvocationException) { MessageBox.Show("The build you are using is not compatible with this extension." + Environment.NewLine + "Details:" + Environment.NewLine + loc + Environment.NewLine + "Name: " + name, "Invalid extension runtime version"); }
                    }
            }
            else ErrorExtension("The file " + loc + "does not exist");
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
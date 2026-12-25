using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.ChromiumMode;
using WebBrowserCS.IEMode;

namespace WebBrowserCS
{
    public partial class FileEdit : Form
    {
        string filePath, fileDir; int row = 0;
        PrintDocument doc = new PrintDocument();
        PrintPreviewDialog diag = new PrintPreviewDialog() { UseAntiAlias = true };
        long currentPos = 0;
        public FileEdit(string fpath = null)
        {
            InitializeComponent();
            if (fpath != null) filePath = fpath;
        }

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox aboutBox = new AboutBox();
            aboutBox.Show();
        }

        private void OpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog
            {
                Title = "Open file...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Text files (*.txt)|*.txt|Html files (*.htm, *.html)|*.htm; *.html",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (fd.ShowDialog() == DialogResult.OK)
            {
                MainText.Clear();
                string line;
                this.Text = fd.FileName;
                status.Text = "Loading...";
                fileDir = fd.FileName;
                StreamReader filecontent = new StreamReader(fd.FileName);
                line = filecontent.ReadLine();
                while (line != null)
                {
                    MainText.AppendText(line);
                    MainText.AppendText(Environment.NewLine);
                    line = filecontent.ReadLine();
                }
                status.Text = "Done";
                filecontent.Close();
            }
        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileDir == null) SaveAs();
            else
            {
                File.WriteAllText(fileDir, MainText.Text);
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e) => SaveAs();

        private void SaveAs()
        {
            SaveFileDialog sd = new SaveFileDialog
            {
                Title = "Save file...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Text files (*.txt)|*.txt|Html files (*.htm, *.html)|*.htm; *.html",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (sd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sd.FileName, MainText.Text);
                fileDir = sd.FileName;
                this.Text = fileDir;
            }
        }

        private void FileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FileEdit fileEdit = new FileEdit();
            fileEdit.Show();
        }

        private void FileEdit_Load(object sender, EventArgs e)
        {
            doc.PrintPage += Doc_PrintPage;
            diag.Document = doc;
            Setcolor();
            if (filePath != null)
            {
                row = 0;
                MainText.Clear();
                try
                {
                    string line;
                    status.Text = "Loading...";
                    this.Text = filePath;
                    fileDir = filePath;
                    StreamReader filecontent = new StreamReader(filePath);
                    line = filecontent.ReadLine();
                    while (line != null)
                    {
                        MainText.AppendText(line);
                        MainText.AppendText(Environment.NewLine);
                        line = filecontent.ReadLine();
                        toolStripStatusLabel3.Text = System.Convert.ToString(row);
                        row++;
                    }
                    filecontent.Close();
                    status.Text = "Done";
                }
                catch (System.IO.FileNotFoundException) { MessageBox.Show("The file \"" + filePath + "\" does not exist. Creating new file", "File not found"); filePath = null; fileDir = null; }
                catch (System.IO.DirectoryNotFoundException) { MessageBox.Show("The path \"" + filePath + "\" does not exist. Creating new file", "Path not found"); filePath = null; fileDir = null; }
                catch (System.NotSupportedException)
                {
                    string textFromFile = (new WebClient()).DownloadString(filePath);
                    string textWithNewLine = textFromFile;
                    if (!textWithNewLine.Contains(Environment.NewLine))
                    {
                        textWithNewLine = textFromFile.Replace("\n", Environment.NewLine);
                        status.Text = "Converted to ";
                        if (Environment.NewLine.Contains("\r")) status.Text += "CR";
                        status.Text += "LF";
                    }
                    MainText.Text = textWithNewLine;
                    this.Text = filePath;
                }

                finally
                {
                    MainText.SelectionStart = 0; MainText.ScrollToCaret();
                    string fileDispName = Path.GetFileName(filePath);
                    if (fileDispName != null)
                        if (fileDispName.Contains("\\"))
                        {
                            fileDispName = fileDispName.Substring(fileDispName.LastIndexOf("\\") + 1, fileDispName.Length - fileDispName.LastIndexOf("\\") - 1);
                        }
                    this.Text = fileDispName;
                    MainText.SelectionStart = 0; MainText.ScrollToCaret();
                }
            }
            MainText.Font = new Font(MainText.Font.FontFamily, Properties.Settings.Default.FontSize);
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            int charsFilled;
            int linesFilled;
            e.Graphics.MeasureString(MainText.Text.Substring((int)currentPos), MainText.Font, e.MarginBounds.Size, StringFormat.GenericTypographic, out charsFilled, out linesFilled);
            e.Graphics.DrawString(MainText.Text.Substring((int)currentPos, charsFilled), MainText.Font, Brushes.Black, e.MarginBounds);
        }

        private void Setcolor()
        {
            this.BackColor = Properties.Settings.Default.Windowbgcolor;
            this.ForeColor = Properties.Settings.Default.Textcolor;
            fileToolStripMenuItem.BackColor = Properties.Settings.Default.Elembgcolor;
            ColorSet.SetColorIncludingChildren(this, typeof(Button), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(TextBox), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(StatusStrip), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(MenuStrip), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(ToolStrip), default, default);
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();
        private void CloseToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void TestChromiumVersionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChromeBrowser chromeBrowser = new ChromeBrowser();
            chromeBrowser.Show();
        }

        private void OptionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Options options = new Options();
            options.Show();
        }

        private void CustomizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Options settings = new Options();
            settings.tabControl1.SelectTab("Customization");
            settings.Show();
        }

        private void UndoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MainText.CanUndo) MainText.Undo();
        }

        private void SelectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MainText.CanSelect)MainText.SelectAll();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MainText.SelectedText != null)MainText.Cut();
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MainText.SelectedText != null) MainText.Copy();
        }

        private void IEWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IEWindow browser = new IEWindow();
            browser.Show();
        }

        private void ChromiumWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChromeBrowser browser = new ChromeBrowser();
            browser.Show();
        }

        private void TextEditWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileEdit textedit = new FileEdit();
            textedit.Show();
        }

        private void TabbedWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BrowserCS tabbed = new BrowserCS();
            tabbed.Show();
        }

        private void PrintPreviewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentPos = 0;
            diag.ShowDialog();
            diag.BringToFront();
        }

        private void PrintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDialog printer = new PrintDialog() { Document = doc };
            if (printer.ShowDialog() == DialogResult.OK) doc.Print();
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText()) MainText.Paste();
        }
    }
}

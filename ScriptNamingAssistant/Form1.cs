using ScriptNamingAssistant.Helpers;
using ScriptNamingAssistant.Loger;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ScriptNamingAssistant
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private const byte MaxFiles = 100;
        private const long MaxTotalSizeInBytes = 50 * 1024 * 1024; // 50 MB

        private void BtnSelectFolder_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txtTargetFolder.Text = fbd.SelectedPath;
            }
        }



        private bool _canProcess = false;
        private List<string> _selectedFiles = new List<string>();

        private void BtnSelectFiles_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "SQL files (*.sql)|*.sql",
                Title = "Select SQL Scripts"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _selectedFiles.Clear();

                var newFiles = ofd.FileNames.ToList();

                if (newFiles.Count > MaxFiles)
                {
                    MessageBox.Show($"You can't select more than {MaxFiles} files.", "File Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                long newFilesSize = newFiles.Sum(f => new FileInfo(f).Length);

                if (newFilesSize > MaxTotalSizeInBytes)
                {
                    MessageBox.Show($"The total size of selected files exceeds the limit of {MaxTotalSizeInBytes / (1024 * 1024)} MB.", "Size Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                foreach (var file in newFiles)
                    _selectedFiles.Add(file);

                fileCount.Text = $"Number of files: {_selectedFiles.Count}";
                _txtResult.Text = "Files selected. Ready to process.";
                _canProcess = _selectedFiles.Count > 0;
            }

        }



        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (_selectedFiles.Count == 0)
            {
                _txtResult.Text = "No files selected.";
                return;
            }

            if (!_canProcess)
            {
                _txtResult.Text = "No changes detected or already processed.";
                return;
            }

            try
            {
                var targetDir = txtTargetFolder.Text;
                var results = new List<string>();

                string date = DateTime.Now.ToString("yyyyMMdd");
                string persianDate = DateHelper.ToPersianDate(date);
                string hour = DateTime.Now.ToString("HHmm");

                foreach (var file in _selectedFiles)
                {
                    // Detect Encoding
                    //var encoding = EncodingHelper.DetectEncoding(file);


                    if (checkBoxCreationDate.Checked)
                    {
                        DateTime creationTime = File.GetCreationTime(file);
                        persianDate = DateHelper.ToPersianDate(creationTime.ToString("yyyyMMdd"));
                        hour = creationTime.ToString("HHmm");
                    }
                    else
                    {
                        var now = DateTime.Now;
                        persianDate = DateHelper.ToPersianDate(now.ToString("yyyyMMdd"));
                        hour = now.ToString("HHmm");
                    }


                    string mainContent = File.ReadAllText(file, Encoding.UTF8);
                    var noCommentContent = RemoveSqlComments(mainContent);

                    string operation = DetectOperation(noCommentContent);
                    string entity = DetectEntity(noCommentContent);
                    entity = CorrectNameCasing(entity, noCommentContent);


                    string newName;
                    if (IsAccessAddSP(noCommentContent))
                        newName = $"{persianDate}-{hour}-populateTable-Access-addRecord";
                    else if (operation == "alterTable" || operation == "populateTable")
                    {
                        var subOperation = DetectSubOperation(noCommentContent);
                        if (subOperation == "addColumn" || subOperation == "alterColumn" || subOperation == "dropColumn" || subOperation == "addConstraint")
                            newName = $"{persianDate}-{hour}-{operation}-{entity}-{subOperation}-{DetectType(noCommentContent)}";
                        else
                            newName = $"{persianDate}-{hour}-{operation}-{entity}-{subOperation}";
                    }
                    else
                        newName = $"{persianDate}-{hour}-{operation}-{entity}";


                    if (checkForLog(newName))
                    {
                        LogHelper.Log(new LogContent()
                        {
                            FilePath = file,
                            NewName = newName,
                        });
                    }


                    string newFilePath = targetDir != string.Empty
                        ? Path.Combine(targetDir, newName + ".sql")
                        : Path.Combine(Path.GetDirectoryName(file), newName + ".sql");

                    string directory = targetDir != string.Empty ? targetDir : Path.GetDirectoryName(file);
                    string uniqueFilePath = GetUniqueFilePath(directory, newName, ".sql");

                    //if (false)
                    //{
                    //    bool isUtf8 = encoding.WebName.Equals("utf-8", StringComparison.OrdinalIgnoreCase);

                    //    bool hasBom = encoding.GetPreamble()?.Length > 0;

                    //    if (!isUtf8 || hasBom)
                    //    {
                    //        File.WriteAllText(uniqueFilePath, mainContent, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                    //    }
                    //    else
                    //    {
                    //        File.Copy(file, uniqueFilePath, false);
                    //    }
                    //}
                    //else
                    //{
                    //    File.Copy(file, uniqueFilePath, false);
                    //}

                    File.Copy(file, uniqueFilePath, false);

                    results.Add(newName);
                }

                _txtResult.Text = "Processing completed.";
                fileCount.Text = "";
                _selectedFiles.Clear();
            }
            catch (Exception ex)
            {
                _txtResult.Text = $"Error: {ex.Message}";
            }
        }

        private string GetUniqueFilePath(string directory, string baseFileName, string extension)
        {
            string fullPath = Path.Combine(directory, baseFileName + extension);
            int count = 1;

            while (File.Exists(fullPath))
            {
                fullPath = Path.Combine(directory, $"{baseFileName}({count}){extension}");
                count++;
            }

            return fullPath;
        }



        private bool checkForLog(string name)
        {
            if (name.ToLower().Contains("unknown"))
                return true;
            else
                return false;
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            txtTargetFolder.Text = string.Empty;
            _selectedFiles = new List<string>();
            _txtResult.Text = "Selections cleared.";
            fileCount.Text = "";
            _canProcess = false;
        }

        private void txtTargetFolder_TextChanged(object sender, EventArgs e)
        {
            _canProcess = true;
        }


        private bool IsAccessAddSP(string cont)
        {
            if (cont.ToLower().Contains("exec dbo.addaccess"))
                return true;
            else
                return false;
        }


        private string DetectSubOperation(string content)
        {
            content = content.ToLower();

            content = Regex.Replace(content, @"\s+", " ");

            if (Regex.IsMatch(content, @"alter\s+table\s+[a-z0-9_\[\]\.]+\s+add\s+constraint\s", RegexOptions.IgnoreCase)) return "addConstraint";

            if (Regex.IsMatch(content, @"alter\s+table\s+[a-z0-9_\[\]\.]+\s+add\s+", RegexOptions.IgnoreCase)) return "addColumn";
            if (Regex.IsMatch(content, @"alter\s+table\s+[a-z0-9_\[\]\.]+\s+alter\s+column\s+", RegexOptions.IgnoreCase)) return "alterColumn";
            if (Regex.IsMatch(content, @"alter\s+table\s+[a-z0-9_\[\]\.]+\s+drop\s+column\s+", RegexOptions.IgnoreCase)) return "dropColumn";

            if (Regex.IsMatch(content, @"insert\s+into\s+[a-z0-9_\[\]\.]+", RegexOptions.IgnoreCase)) return "insertRecord";
            if (Regex.IsMatch(content, @"update\s+[a-z0-9_\[\]\.]+\s+set", RegexOptions.IgnoreCase)) return "updateRecord";
            if (Regex.IsMatch(content, @"delete\s+from\s+[a-z0-9_\[\]\.]+", RegexOptions.IgnoreCase)) return "deleteRecord";

            return "unknownSubOperation";
        }


        private string DetectType(string content)
        {
            var mainContent = content;
            content = content.ToLower();

            // حذف فاصله‌های اضافه و یک‌دست‌سازی متن
            string contentWhitoutSpace = Regex.Replace(content, @"\s+", " ");

            // همه matchها از ADD، DROP، ALTER، SELECT...sys.columns و ...
            var regexes = new[]
            {
                // حالت ADD CONSTRAINT NAME
                new Regex(@"add\s+constraint\s+(\[?\w+\]?)"),

                // حالت ALTER TABLE ... ADD columnName ...
                new Regex(@"add\s+(\[?\w+\]?)\s+[\w\(\)]+"),

                // حالت ALTER TABLE ... DROP COLUMN columnName
                new Regex(@"drop\s+column\s+(\[?\w+\]?)"),

                // حالت ALTER TABLE ... ALTER COLUMN columnName
                new Regex(@"alter\s+column\s+(\[?\w+\]?)"),

                // حالت SELECT از sys.columns
                new Regex(@"where\s+name\s*=\s*N?'?\[?(\w+)\]?'?")
            };

            foreach (var regex in regexes)
            {
                var match = regex.Match(contentWhitoutSpace);
                if (match.Success)
                {
                    var name = match.Groups[1].Value.Replace("[", "").Replace("]", "");
                    var result = CorrectNameCasing(name, mainContent);
                    return result;
                }
            }

            return "unknownType";
        }


        private string DetectOperation(string content)
        {
            content = content.ToLowerInvariant();

            if (Regex.IsMatch(content, @"\bcreate\s+or\s+alter\s+view\b")) return "createView";
            if (Regex.IsMatch(content, @"\bcreate\s+view\b")) return "createView";

            if (Regex.IsMatch(content, @"\bcreate\s+or\s+alter\s+(procedure|proc)\b")) return "createSp";
            if (Regex.IsMatch(content, @"\bcreate\s+(procedure|proc)\b")) return "createSp";
            if (Regex.IsMatch(content, @"\balter\s+(procedure|proc)\b")) return "alterSp";
            if (Regex.IsMatch(content, @"\bdrop\s+(procedure|proc)\b")) return "dropSp";

            if (Regex.IsMatch(content, @"\bcreate\s+table\b")) return "createTable";
            if (Regex.IsMatch(content, @"\balter\s+table\b")) return "alterTable";
            if (Regex.IsMatch(content, @"\bdrop\s+table\b")) return "dropTable";

            if (Regex.IsMatch(content, @"\binsert\s+into\s+((\[\w+\]|\w+)(\.(\[\w+\]|\w+))?)", RegexOptions.IgnoreCase))
                return "populateTable";

            if (Regex.IsMatch(content, @"\bupdate\s+((\[\w+\]|\w+)(\.(\[\w+\]|\w+))?)\s+set\b", RegexOptions.IgnoreCase))
                return "populateTable";

            if (Regex.IsMatch(content, @"\bdelete\s+from\s+((\[\w+\]|\w+)(\.(\[\w+\]|\w+))?)", RegexOptions.IgnoreCase))
                return "populateTable";


            return "unknownOperation";
        }



        //private string DetectEntity(string content)
        //{
        //    var lines = content.Split('\n');
        //    foreach (var line in lines)
        //    {
        //        var lower = line.ToLower();

        //        Match match;
        //        if ((match = Regex.Match(lower, @"\bcreate\s+table\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
        //            (match = Regex.Match(lower, @"\balter\s+table\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
        //            (match = Regex.Match(lower, @"\bdrop\s+table\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
        //            (match = Regex.Match(lower, @"\binsert\s+into\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
        //            (match = Regex.Match(lower, @"\bupdate\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
        //            (match = Regex.Match(lower, @"\bdelete\s+from\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
        //            (match = Regex.Match(lower, @"\bcreate\s+(or\s+alter\s+)?(procedure|proc)\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
        //            (match = Regex.Match(lower, @"\bcreate\s+(or\s+alter\s+)?view\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
        //            (match = Regex.Match(lower, @"\bdrop\s+(procedure|proc)\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success)
        //        {
        //            var name = match.Groups[match.Groups.Count - 1].Value;
        //            return CleanName(name);
        //        }
        //    }

        //    return "UnknownEntity";
        //}


        private string DetectEntity(string content)
        {
            var lowerContent = content.ToLower();

            var procMatch = Regex.Match(lowerContent, @"\b(create\s+(or\s+alter\s+)?|alter\s+)(procedure|proc)\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase);
            if (procMatch.Success)
            {
                return CleanName(procMatch.Groups[procMatch.Groups.Count - 1].Value);
            }

            var viewMatch = Regex.Match(lowerContent, @"\b(create\s+(or\s+alter\s+)?|alter\s+)view\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase);
            if (viewMatch.Success)
            {
                return CleanName(viewMatch.Groups[viewMatch.Groups.Count - 1].Value);
            }

            var lines = content.Split('\n');
            foreach (var line in lines)
            {
                var lower = line.ToLower();

                Match match;
                if ((match = Regex.Match(lower, @"\bcreate\s+table\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
                    (match = Regex.Match(lower, @"\balter\s+table\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
                    (match = Regex.Match(lower, @"\bdrop\s+table\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
                    (match = Regex.Match(lower, @"\binsert\s+into\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
                    (match = Regex.Match(lower, @"\bupdate\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success ||
                    (match = Regex.Match(lower, @"\bdelete\s+from\s+(\[?\w+\]?\.?\[?\w+\]?)", RegexOptions.IgnoreCase)).Success)
                {
                    var name = match.Groups[match.Groups.Count - 1].Value;
                    return CleanName(name);
                }
            }

            return "UnknownEntity";
        }



        private string CleanName(string raw)
        {
            if (raw.Contains('.'))
                raw = raw.Substring(raw.LastIndexOf('.') + 1);

            return raw.Replace("[", "").Replace("]", "").Trim();
        }


        private string RemoveSqlComments(string sql)
        {
            // Remove multi-line comments (/* ... */)
            string withoutMultiLineComments = Regex.Replace(sql, @"/\*.*?\*/", "", RegexOptions.Singleline);

            // Remove single-line comments (-- ...)
            string withoutSingleLineComments = Regex.Replace(withoutMultiLineComments, @"--.*?$", "", RegexOptions.Multiline);

            // Remove PRINT statements
            string withoutPrints = Regex.Replace(
                withoutSingleLineComments,
                @"(?i)\bPRINT\b\s+('([^']|'')*'|@?\w+)\s*;?",
                "",
                RegexOptions.IgnoreCase
            );

            return withoutPrints;
        }



        private string CorrectNameCasing(string Name, string content)
        {
            if (string.IsNullOrEmpty(Name))
                return Name;

            var matches = Regex.Matches(content, @"\b(" + Regex.Escape(Name) + @")\b", RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                if (match.Value.Equals(Name, StringComparison.OrdinalIgnoreCase))
                {
                    return match.Value;
                }
            }

            return Name; // fallback
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_Changed(object sender, EventArgs e)
        {
            _canProcess = true;
        }
     

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            var folderPath = txtTargetFolder.Text;

            if (!string.IsNullOrWhiteSpace(folderPath) && Directory.Exists(folderPath))
            {
                Process.Start("explorer.exe", folderPath);
            }
            else
            {
                MessageBox.Show("Folder does not exist or path is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

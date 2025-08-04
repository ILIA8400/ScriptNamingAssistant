namespace ScriptNamingAssistant
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>



        private TextBox _txtResult;
        private TextBox txtTargetFolder;
        private Button btnSelectFiles;
        private Button btnSelectFolder;
        private Label label1;
        private TextBox fileCount;
        private Button btnProccess;
        private Button btnCancel;
        private Button btnReport;
        private CheckBox checkBoxCreationDate;
        private Button btnOpenFolder;


        private void InitializeComponent()
        {
            _txtResult = new TextBox();
            txtTargetFolder = new TextBox();
            btnSelectFolder = new Button();
            btnSelectFiles = new Button();
            label1 = new Label();
            fileCount = new TextBox();
            btnProccess = new Button();
            btnCancel = new Button();
            checkBoxCreationDate = new CheckBox();
            btnOpenFolder = new Button();
            SuspendLayout();
            // 
            // _txtResult
            // 
            _txtResult.Location = new Point(33, 253);
            _txtResult.Name = "_txtResult";
            _txtResult.ReadOnly = true;
            _txtResult.Size = new Size(532, 23);
            _txtResult.TabIndex = 1;
            // 
            // txtTargetFolder
            // 
            txtTargetFolder.Location = new Point(165, 28);
            txtTargetFolder.Name = "txtTargetFolder";
            txtTargetFolder.PlaceholderText = "If no folder is selected, the file will be created in the current path.";
            txtTargetFolder.ReadOnly = true;
            txtTargetFolder.Size = new Size(347, 23);
            txtTargetFolder.TabIndex = 2;
            txtTargetFolder.TextChanged += txtTargetFolder_TextChanged;
            // 
            // btnSelectFolder
            // 
            btnSelectFolder.Location = new Point(33, 19);
            btnSelectFolder.Name = "btnSelectFolder";
            btnSelectFolder.Size = new Size(110, 40);
            btnSelectFolder.TabIndex = 3;
            btnSelectFolder.Text = "Select Folder";
            btnSelectFolder.Click += BtnSelectFolder_Click;
            // 
            // btnSelectFiles
            // 
            btnSelectFiles.Location = new Point(33, 79);
            btnSelectFiles.Name = "btnSelectFiles";
            btnSelectFiles.Size = new Size(110, 39);
            btnSelectFiles.TabIndex = 0;
            btnSelectFiles.Text = "Select SQL Files";
            btnSelectFiles.Click += BtnSelectFiles_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(33, 230);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 4;
            label1.Text = "Result :";
            // 
            // fileCount
            // 
            fileCount.Location = new Point(165, 88);
            fileCount.Name = "fileCount";
            fileCount.PlaceholderText = "No files selected.";
            fileCount.ReadOnly = true;
            fileCount.Size = new Size(400, 23);
            fileCount.TabIndex = 5;
            fileCount.TextChanged += textBox1_TextChanged;
            // 
            // btnProccess
            // 
            btnProccess.ForeColor = Color.DarkGreen;
            btnProccess.Location = new Point(33, 172);
            btnProccess.Margin = new Padding(3, 2, 3, 2);
            btnProccess.Name = "btnProccess";
            btnProccess.Size = new Size(108, 31);
            btnProccess.TabIndex = 6;
            btnProccess.Text = "Process Files";
            btnProccess.UseVisualStyleBackColor = true;
            btnProccess.Click += btnProcess_Click;
            // 
            // btnCancel
            // 
            btnCancel.ForeColor = Color.Red;
            btnCancel.Location = new Point(147, 172);
            btnCancel.Margin = new Padding(3, 2, 3, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(92, 31);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Clear";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnClearSelection_Click;
            // 
            // checkBoxCreationDate
            // 
            checkBoxCreationDate.AutoSize = true;
            checkBoxCreationDate.Checked = true;
            checkBoxCreationDate.CheckState = CheckState.Checked;
            checkBoxCreationDate.Location = new Point(33, 148);
            checkBoxCreationDate.Name = "checkBoxCreationDate";
            checkBoxCreationDate.Size = new Size(199, 19);
            checkBoxCreationDate.TabIndex = 10;
            checkBoxCreationDate.Text = "Use file creation time in filename";
            checkBoxCreationDate.UseVisualStyleBackColor = true;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Location = new Point(518, 28);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(47, 23);
            btnOpenFolder.TabIndex = 11;
            btnOpenFolder.Text = "Open";
            btnOpenFolder.UseVisualStyleBackColor = true;
            btnOpenFolder.Click += btnOpenFolder_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 305);
            Controls.Add(btnOpenFolder);
            Controls.Add(checkBoxCreationDate);
            Controls.Add(btnCancel);
            Controls.Add(btnProccess);
            Controls.Add(fileCount);
            Controls.Add(label1);
            Controls.Add(btnSelectFiles);
            Controls.Add(_txtResult);
            Controls.Add(txtTargetFolder);
            Controls.Add(btnSelectFolder);
            Name = "Form1";
            Text = "Script Name Generator";
            Load += Form1_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }




        #endregion

    }
}

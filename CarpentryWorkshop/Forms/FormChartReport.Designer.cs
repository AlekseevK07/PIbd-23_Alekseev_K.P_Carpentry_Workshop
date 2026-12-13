namespace WoodworkingWorkshop.Forms
{
    partial class FormChartReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dateTimePickerDate = new DateTimePicker();
            labelFileName = new Label();
            buttonSelectFile = new Button();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Location = new Point(69, 41);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(200, 23);
            dateTimePickerDate.TabIndex = 0;
            // 
            // labelFileName
            // 
            labelFileName.AutoSize = true;
            labelFileName.Location = new Point(71, 86);
            labelFileName.Name = "labelFileName";
            labelFileName.Size = new Size(97, 15);
            labelFileName.TabIndex = 1;
            labelFileName.Text = "Файл не выбран";
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(76, 117);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(75, 23);
            buttonSelectFile.TabIndex = 2;
            buttonSelectFile.Text = "...";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += buttonSelectFile_Click;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(81, 163);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(75, 23);
            buttonBuild.TabIndex = 3;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // FormChartReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonBuild);
            Controls.Add(buttonSelectFile);
            Controls.Add(labelFileName);
            Controls.Add(dateTimePickerDate);
            Name = "FormChartReport";
            Text = "FormChartReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePickerDate;
        private Label labelFileName;
        private Button buttonSelectFile;
        private Button buttonBuild;
    }
}
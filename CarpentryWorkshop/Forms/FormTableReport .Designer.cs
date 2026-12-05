namespace WoodworkingWorkshop.Forms
{
    partial class FormTableReport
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
            dateTimePickerStart = new DateTimePicker();
            dateTimePickerEnd = new DateTimePicker();
            textBoxFilePath = new TextBox();
            buttonSelectFile = new Button();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Location = new Point(116, 43);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(200, 23);
            dateTimePickerStart.TabIndex = 0;
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Location = new Point(116, 86);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(200, 23);
            dateTimePickerEnd.TabIndex = 1;
            // 
            // textBoxFilePath
            // 
            textBoxFilePath.Location = new Point(116, 132);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.Size = new Size(300, 23);
            textBoxFilePath.TabIndex = 2;
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(468, 132);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(75, 23);
            buttonSelectFile.TabIndex = 3;
            buttonSelectFile.Text = "...";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += buttonSelectFile_Click;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(120, 186);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(106, 23);
            buttonBuild.TabIndex = 4;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // FormTableReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonBuild);
            Controls.Add(buttonSelectFile);
            Controls.Add(textBoxFilePath);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(dateTimePickerStart);
            Name = "FormTableReport";
            Text = "FormTableReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePickerStart;
        private DateTimePicker dateTimePickerEnd;
        private TextBox textBoxFilePath;
        private Button buttonSelectFile;
        private Button buttonBuild;
    }
}
namespace WoodworkingWorkshop.Forms
{
    partial class FormDirectoryReport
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
            checkBoxMaterials = new CheckBox();
            checkBoxProducts = new CheckBox();
            checkBoxEmployees = new CheckBox();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // checkBoxMaterials
            // 
            checkBoxMaterials.AutoSize = true;
            checkBoxMaterials.Location = new Point(129, 67);
            checkBoxMaterials.Name = "checkBoxMaterials";
            checkBoxMaterials.Size = new Size(90, 19);
            checkBoxMaterials.TabIndex = 0;
            checkBoxMaterials.Text = "Материалы";
            checkBoxMaterials.UseVisualStyleBackColor = true;
            // 
            // checkBoxProducts
            // 
            checkBoxProducts.AutoSize = true;
            checkBoxProducts.Location = new Point(270, 67);
            checkBoxProducts.Name = "checkBoxProducts";
            checkBoxProducts.Size = new Size(72, 19);
            checkBoxProducts.TabIndex = 1;
            checkBoxProducts.Text = "Изделия";
            checkBoxProducts.UseVisualStyleBackColor = true;
            // 
            // checkBoxEmployees
            // 
            checkBoxEmployees.AutoSize = true;
            checkBoxEmployees.Location = new Point(392, 69);
            checkBoxEmployees.Name = "checkBoxEmployees";
            checkBoxEmployees.Size = new Size(85, 19);
            checkBoxEmployees.TabIndex = 2;
            checkBoxEmployees.Text = "Работники";
            checkBoxEmployees.UseVisualStyleBackColor = true;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(282, 173);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(75, 23);
            buttonBuild.TabIndex = 3;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonBuild);
            Controls.Add(checkBoxEmployees);
            Controls.Add(checkBoxProducts);
            Controls.Add(checkBoxMaterials);
            Name = "FormDirectoryReport";
            Text = "FormDirectoryReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxMaterials;
        private CheckBox checkBoxProducts;
        private CheckBox checkBoxEmployees;
        private Button buttonBuild;
    }
}
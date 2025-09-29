namespace ProjectSQLTABLE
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
        private void InitializeComponent()
        {
            label1 = new Label();
            btnprob = new Button();
            dtgvista = new DataGridView();
            cbVistas = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dtgvista).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(169, 20);
            label1.Name = "label1";
            label1.Size = new Size(214, 20);
            label1.TabIndex = 0;
            label1.Text = "VISTAS DE BD ADVENTWORKS";
            
            // 
            // btnprob
            // 
            btnprob.Location = new Point(756, 12);
            btnprob.Name = "btnprob";
            btnprob.Size = new Size(23, 12);
            btnprob.TabIndex = 1;
            btnprob.Text = "probar";
            btnprob.UseVisualStyleBackColor = true;
            btnprob.Click += btnprob_Click;
            // 
            // dtgvista
            // 
            dtgvista.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvista.Location = new Point(23, 132);
            dtgvista.Name = "dtgvista";
            dtgvista.RowHeadersWidth = 51;
            dtgvista.Size = new Size(742, 286);
            dtgvista.TabIndex = 2;
            // 
            // cbVistas
            // 
            cbVistas.FormattingEnabled = true;
            cbVistas.Location = new Point(80, 61);
            cbVistas.Name = "cbVistas";
            cbVistas.Size = new Size(151, 28);
            cbVistas.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cbVistas);
            Controls.Add(dtgvista);
            Controls.Add(btnprob);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dtgvista).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnprob;
        private DataGridView dtgvista;
        private ComboBox cbVistas;
    }
}

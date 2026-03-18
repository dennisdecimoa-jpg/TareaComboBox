namespace ConversionArea
{
    partial class frmconversion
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
            label2 = new Label();
            label3 = new Label();
            txtmoneda = new TextBox();
            txtresultado = new TextBox();
            cmbconversion = new ComboBox();
            btnconversion = new Button();
            btnsalir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label1.Location = new Point(61, 44);
            label1.Name = "label1";
            label1.Size = new Size(143, 25);
            label1.TabIndex = 0;
            label1.Text = "Ingrese monto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label2.Location = new Point(61, 100);
            label2.Name = "label2";
            label2.Size = new Size(183, 25);
            label2.TabIndex = 1;
            label2.Text = "Seleccione moneda";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label3.Location = new Point(61, 157);
            label3.Name = "label3";
            label3.Size = new Size(105, 25);
            label3.TabIndex = 2;
            label3.Text = "Resultado:";
            // 
            // txtmoneda
            // 
            txtmoneda.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtmoneda.Location = new Point(267, 35);
            txtmoneda.Name = "txtmoneda";
            txtmoneda.Size = new Size(189, 33);
            txtmoneda.TabIndex = 3;
            // 
            // txtresultado
            // 
            txtresultado.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtresultado.Location = new Point(267, 157);
            txtresultado.Name = "txtresultado";
            txtresultado.Size = new Size(189, 25);
            txtresultado.TabIndex = 4;
            txtresultado.TextChanged += txtresultado_TextChanged;
            // 
            // cmbconversion
            // 
            cmbconversion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbconversion.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbconversion.FormattingEnabled = true;
            cmbconversion.Location = new Point(267, 93);
            cmbconversion.Name = "cmbconversion";
            cmbconversion.Size = new Size(191, 33);
            cmbconversion.TabIndex = 5;
            // 
            // btnconversion
            // 
            btnconversion.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnconversion.Location = new Point(192, 214);
            btnconversion.Name = "btnconversion";
            btnconversion.Size = new Size(137, 44);
            btnconversion.TabIndex = 6;
            btnconversion.Text = "Convertir";
            btnconversion.UseVisualStyleBackColor = true;
            btnconversion.Click += btnconversion_Click;
            // 
            // btnsalir
            // 
            btnsalir.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnsalir.Location = new Point(361, 214);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(82, 44);
            btnsalir.TabIndex = 7;
            btnsalir.Text = "Salir";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += btnsalir_Click;
            // 
            // frmconversion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(503, 331);
            Controls.Add(btnsalir);
            Controls.Add(btnconversion);
            Controls.Add(cmbconversion);
            Controls.Add(txtresultado);
            Controls.Add(txtmoneda);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmconversion";
            Text = "Conversion";
            Load += frmconversion_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtmoneda;
        private TextBox txtresultado;
        private ComboBox cmbconversion;
        private Button btnconversion;
        private Button btnsalir;
    }
}

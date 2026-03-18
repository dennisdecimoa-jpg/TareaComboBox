namespace ConversionArea
{
    partial class frmArea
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtbase = new TextBox();
            txtaltura = new TextBox();
            txtresultado = new TextBox();
            cmbforma = new ComboBox();
            btncalcular = new Button();
            btnsalir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label1.Location = new Point(44, 45);
            label1.Name = "label1";
            label1.Size = new Size(123, 25);
            label1.TabIndex = 0;
            label1.Text = "Ingrese base";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label2.Location = new Point(32, 112);
            label2.Name = "label2";
            label2.Size = new Size(135, 25);
            label2.TabIndex = 1;
            label2.Text = "Ingrese altura";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label3.Location = new Point(101, 164);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 2;
            label3.Text = "forma";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label4.Location = new Point(56, 221);
            label4.Name = "label4";
            label4.Size = new Size(105, 25);
            label4.TabIndex = 3;
            label4.Text = "Resultado:";
            // 
            // txtbase
            // 
            txtbase.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtbase.Location = new Point(173, 37);
            txtbase.Name = "txtbase";
            txtbase.Size = new Size(213, 33);
            txtbase.TabIndex = 4;
            txtbase.TextChanged += txtbase_TextChanged;
            // 
            // txtaltura
            // 
            txtaltura.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtaltura.Location = new Point(173, 104);
            txtaltura.Name = "txtaltura";
            txtaltura.Size = new Size(213, 33);
            txtaltura.TabIndex = 5;
            // 
            // txtresultado
            // 
            txtresultado.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtresultado.Location = new Point(173, 213);
            txtresultado.Name = "txtresultado";
            txtresultado.Size = new Size(213, 33);
            txtresultado.TabIndex = 7;
            // 
            // cmbforma
            // 
            cmbforma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbforma.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            cmbforma.FormattingEnabled = true;
            cmbforma.Location = new Point(173, 161);
            cmbforma.Name = "cmbforma";
            cmbforma.Size = new Size(213, 33);
            cmbforma.TabIndex = 8;
            // 
            // btncalcular
            // 
            btncalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btncalcular.Location = new Point(230, 262);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(97, 38);
            btncalcular.TabIndex = 9;
            btncalcular.Text = "Calcular";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // btnsalir
            // 
            btnsalir.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnsalir.Location = new Point(353, 262);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(89, 38);
            btnsalir.TabIndex = 10;
            btnsalir.Text = "Salir";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += btnsalir_Click;
            // 
            // frmArea
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(548, 343);
            Controls.Add(btnsalir);
            Controls.Add(btncalcular);
            Controls.Add(cmbforma);
            Controls.Add(txtresultado);
            Controls.Add(txtaltura);
            Controls.Add(txtbase);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmArea";
            Text = "frmArea";
            Load += frmArea_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtbase;
        private TextBox txtaltura;
        private TextBox txtresultado;
        private ComboBox cmbforma;
        private Button btncalcular;
        private Button btnsalir;
    }
}
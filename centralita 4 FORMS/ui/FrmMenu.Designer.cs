namespace ui
{
    partial class FrmMenu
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
            BtnGenerarLlamada = new Button();
            BtnFacturacionTotal = new Button();
            BtnFacturacionLocal = new Button();
            BtnFacturacionProvincial = new Button();
            BtnSalir = new Button();
            SuspendLayout();
            // 
            // BtnGenerarLlamada
            // 
            BtnGenerarLlamada.Location = new Point(12, 12);
            BtnGenerarLlamada.Name = "BtnGenerarLlamada";
            BtnGenerarLlamada.Size = new Size(172, 23);
            BtnGenerarLlamada.TabIndex = 0;
            BtnGenerarLlamada.Text = "Generar LLamada";
            BtnGenerarLlamada.UseVisualStyleBackColor = true;
            BtnGenerarLlamada.Click += BtnGenerarLlamada_Click_1;
            // 
            // BtnFacturacionTotal
            // 
            BtnFacturacionTotal.Location = new Point(12, 69);
            BtnFacturacionTotal.Name = "BtnFacturacionTotal";
            BtnFacturacionTotal.Size = new Size(172, 23);
            BtnFacturacionTotal.TabIndex = 1;
            BtnFacturacionTotal.Text = "Facturacion Total";
            BtnFacturacionTotal.UseVisualStyleBackColor = true;
            BtnFacturacionTotal.Click += BtnFacturacionTotal_Click_1;
            // 
            // BtnFacturacionLocal
            // 
            BtnFacturacionLocal.Location = new Point(12, 127);
            BtnFacturacionLocal.Name = "BtnFacturacionLocal";
            BtnFacturacionLocal.Size = new Size(172, 23);
            BtnFacturacionLocal.TabIndex = 2;
            BtnFacturacionLocal.Text = "Facturacion Local";
            BtnFacturacionLocal.UseVisualStyleBackColor = true;
            BtnFacturacionLocal.Click += BtnFacturacionLocal_Click;
            // 
            // BtnFacturacionProvincial
            // 
            BtnFacturacionProvincial.Location = new Point(12, 180);
            BtnFacturacionProvincial.Name = "BtnFacturacionProvincial";
            BtnFacturacionProvincial.Size = new Size(172, 23);
            BtnFacturacionProvincial.TabIndex = 3;
            BtnFacturacionProvincial.Text = "Facturacion Provincial";
            BtnFacturacionProvincial.UseVisualStyleBackColor = true;
            BtnFacturacionProvincial.Click += BtnFacturacionProvincial_Click;
            // 
            // BtnSalir
            // 
            BtnSalir.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            BtnSalir.Location = new Point(12, 241);
            BtnSalir.Name = "BtnSalir";
            BtnSalir.Size = new Size(172, 23);
            BtnSalir.TabIndex = 4;
            BtnSalir.Text = "Salir";
            BtnSalir.UseVisualStyleBackColor = true;
            BtnSalir.Click += BtnSalir_Click;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnSalir);
            Controls.Add(BtnFacturacionProvincial);
            Controls.Add(BtnFacturacionLocal);
            Controls.Add(BtnFacturacionTotal);
            Controls.Add(BtnGenerarLlamada);
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += FrmMenu_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button BtnGenerarLlamada;
        private Button BtnFacturacionTotal;
        private Button BtnFacturacionLocal;
        private Button BtnFacturacionProvincial;
        private Button BtnSalir;
    }
}

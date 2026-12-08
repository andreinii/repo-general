namespace ui
{
    partial class FrmLlamador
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
            gbPanel = new GroupBox();
            btnNUMERAL = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btn0 = new Button();
            txtNroDestino = new TextBox();
            txtNroOrigen = new TextBox();
            cmbFranja = new ComboBox();
            btnLlamar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            gbPanel.SuspendLayout();
            SuspendLayout();
            // 
            // gbPanel
            // 
            gbPanel.Controls.Add(btnNUMERAL);
            gbPanel.Controls.Add(btn9);
            gbPanel.Controls.Add(btn8);
            gbPanel.Controls.Add(btn7);
            gbPanel.Controls.Add(btn6);
            gbPanel.Controls.Add(btn5);
            gbPanel.Controls.Add(btn4);
            gbPanel.Controls.Add(btn3);
            gbPanel.Controls.Add(btn2);
            gbPanel.Controls.Add(btn1);
            gbPanel.Controls.Add(btn0);
            gbPanel.Location = new Point(12, 133);
            gbPanel.Name = "gbPanel";
            gbPanel.Size = new Size(349, 313);
            gbPanel.TabIndex = 0;
            gbPanel.TabStop = false;
            gbPanel.Text = "Panel";
            gbPanel.Enter += groupBox1_Enter;
            // 
            // btnNUMERAL
            // 
            btnNUMERAL.Location = new Point(126, 230);
            btnNUMERAL.Name = "btnNUMERAL";
            btnNUMERAL.Size = new Size(97, 64);
            btnNUMERAL.TabIndex = 10;
            btnNUMERAL.Text = "#";
            btnNUMERAL.UseVisualStyleBackColor = true;
            btnNUMERAL.Click += btnNUMERAL_Click_1;
            // 
            // btn9
            // 
            btn9.Location = new Point(23, 230);
            btn9.Name = "btn9";
            btn9.Size = new Size(97, 64);
            btn9.TabIndex = 9;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btn9_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(238, 160);
            btn8.Name = "btn8";
            btn8.Size = new Size(97, 64);
            btn8.TabIndex = 8;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += btn8_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(126, 160);
            btn7.Name = "btn7";
            btn7.Size = new Size(97, 64);
            btn7.TabIndex = 7;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btn7_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(23, 160);
            btn6.Name = "btn6";
            btn6.Size = new Size(97, 64);
            btn6.TabIndex = 6;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btn6_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(238, 90);
            btn5.Name = "btn5";
            btn5.Size = new Size(97, 64);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn5_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(126, 90);
            btn4.Name = "btn4";
            btn4.Size = new Size(97, 64);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btn4_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(23, 90);
            btn3.Name = "btn3";
            btn3.Size = new Size(97, 64);
            btn3.TabIndex = 3;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn3_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(238, 22);
            btn2.Name = "btn2";
            btn2.Size = new Size(97, 64);
            btn2.TabIndex = 2;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn2_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(126, 20);
            btn1.Name = "btn1";
            btn1.Size = new Size(97, 64);
            btn1.TabIndex = 1;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(23, 20);
            btn0.Name = "btn0";
            btn0.Size = new Size(97, 64);
            btn0.TabIndex = 0;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += btn0_Click_1;
            // 
            // txtNroDestino
            // 
            txtNroDestino.BackColor = SystemColors.Control;
            txtNroDestino.Font = new Font("Segoe UI", 16F);
            txtNroDestino.Location = new Point(12, 12);
            txtNroDestino.Name = "txtNroDestino";
            txtNroDestino.ReadOnly = true;
            txtNroDestino.Size = new Size(137, 36);
            txtNroDestino.TabIndex = 0;
            txtNroDestino.TextChanged += txtNroDestino_TextChanged;
            // 
            // txtNroOrigen
            // 
            txtNroOrigen.BackColor = SystemColors.Control;
            txtNroOrigen.Font = new Font("Segoe UI", 16F);
            txtNroOrigen.Location = new Point(210, 12);
            txtNroOrigen.Name = "txtNroOrigen";
            txtNroOrigen.Size = new Size(151, 36);
            txtNroOrigen.TabIndex = 1;
            // 
            // cmbFranja
            // 
            cmbFranja.Enabled = false;
            cmbFranja.FormattingEnabled = true;
            cmbFranja.Location = new Point(114, 63);
            cmbFranja.Name = "cmbFranja";
            cmbFranja.Size = new Size(121, 23);
            cmbFranja.TabIndex = 2;
            // 
            // btnLlamar
            // 
            btnLlamar.Location = new Point(12, 104);
            btnLlamar.Name = "btnLlamar";
            btnLlamar.Size = new Size(75, 23);
            btnLlamar.TabIndex = 3;
            btnLlamar.Text = "LLAMAR";
            btnLlamar.UseVisualStyleBackColor = true;
            btnLlamar.Click += btnLlamar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(272, 104);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(138, 104);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // FrmLlamador
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 450);
            Controls.Add(btnSalir);
            Controls.Add(gbPanel);
            Controls.Add(btnLimpiar);
            Controls.Add(txtNroDestino);
            Controls.Add(btnLlamar);
            Controls.Add(txtNroOrigen);
            Controls.Add(cmbFranja);
            Name = "FrmLlamador";
            Text = "Form1";
            Load += FrmLlamador_Load;
            gbPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbPanel;
        private TextBox txtNroOrigen;
        private TextBox txtNroDestino;
        private ComboBox cmbFranja;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnLlamar;
        private Button btnNUMERAL;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btn0;
    }
}
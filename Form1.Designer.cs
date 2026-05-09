namespace ConversorMonedas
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
            cmbOrigen = new ComboBox();
            Label1 = new Label();
            Label2 = new Label();
            txtMonto = new TextBox();
            btnCalcular = new Button();
            grpConversiones = new GroupBox();
            SuspendLayout();
            // 
            // cmbOrigen
            // 
            cmbOrigen.FormattingEnabled = true;
            cmbOrigen.Items.AddRange(new object[] { "USD - Dolar Estadounidense", "MXN - Peso Mexicano", "CAD - Dolar Canadiense", "EUR - Euro", "JPY - Yen Japones" });
            cmbOrigen.Location = new Point(12, 32);
            cmbOrigen.Name = "cmbOrigen";
            cmbOrigen.Size = new Size(240, 28);
            cmbOrigen.TabIndex = 0;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(12, 9);
            Label1.Name = "Label1";
            Label1.Size = new Size(64, 20);
            Label1.TabIndex = 1;
            Label1.Text = "Moneda";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(267, 9);
            Label2.Name = "Label2";
            Label2.Size = new Size(53, 20);
            Label2.TabIndex = 2;
            Label2.Text = "Monto";
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(258, 33);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(125, 27);
            txtMonto.TabIndex = 3;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = SystemColors.ScrollBar;
            btnCalcular.ForeColor = SystemColors.ActiveCaptionText;
            btnCalcular.Location = new Point(258, 79);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(125, 29);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // grpConversiones
            // 
            grpConversiones.BackColor = SystemColors.ControlLight;
            grpConversiones.Location = new Point(12, 137);
            grpConversiones.Name = "grpConversiones";
            grpConversiones.Size = new Size(410, 348);
            grpConversiones.TabIndex = 7;
            grpConversiones.TabStop = false;
            grpConversiones.Text = "Conversiones";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 497);
            Controls.Add(grpConversiones);
            Controls.Add(btnCalcular);
            Controls.Add(txtMonto);
            Controls.Add(Label2);
            Controls.Add(Label1);
            Controls.Add(cmbOrigen);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbOrigen;
        private Label Label1;
        private Label Label2;
        private TextBox txtMonto;
        private Button btnCalcular;
        private GroupBox grpConversiones;
    }
}

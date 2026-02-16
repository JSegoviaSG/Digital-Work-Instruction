namespace Digital_Work_Instruction
{
    partial class FormInit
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CmbProducto = new System.Windows.Forms.ComboBox();
            this.CmbOperacion = new System.Windows.Forms.ComboBox();
            this.CmbInstructivo = new System.Windows.Forms.ComboBox();
            this.BtnAbrir = new System.Windows.Forms.Button();
            this.LblConfig = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Producto:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 76);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Operacion:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 130);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Instructivo:";
            // 
            // CmbProducto
            // 
            this.CmbProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbProducto.FormattingEnabled = true;
            this.CmbProducto.Location = new System.Drawing.Point(127, 17);
            this.CmbProducto.Margin = new System.Windows.Forms.Padding(4);
            this.CmbProducto.Name = "CmbProducto";
            this.CmbProducto.Size = new System.Drawing.Size(455, 26);
            this.CmbProducto.TabIndex = 3;
            this.CmbProducto.SelectedIndexChanged += new System.EventHandler(this.CmbProducto_SelectedIndexChanged);
            // 
            // CmbOperacion
            // 
            this.CmbOperacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbOperacion.FormattingEnabled = true;
            this.CmbOperacion.Location = new System.Drawing.Point(127, 71);
            this.CmbOperacion.Margin = new System.Windows.Forms.Padding(4);
            this.CmbOperacion.Name = "CmbOperacion";
            this.CmbOperacion.Size = new System.Drawing.Size(455, 26);
            this.CmbOperacion.TabIndex = 4;
            this.CmbOperacion.SelectedIndexChanged += new System.EventHandler(this.CmbOperacion_SelectedIndexChanged);
            // 
            // CmbInstructivo
            // 
            this.CmbInstructivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbInstructivo.FormattingEnabled = true;
            this.CmbInstructivo.Location = new System.Drawing.Point(127, 126);
            this.CmbInstructivo.Margin = new System.Windows.Forms.Padding(4);
            this.CmbInstructivo.Name = "CmbInstructivo";
            this.CmbInstructivo.Size = new System.Drawing.Size(455, 26);
            this.CmbInstructivo.TabIndex = 5;
            this.CmbInstructivo.SelectedIndexChanged += new System.EventHandler(this.CmbInstructivo_SelectedIndexChanged);
            // 
            // BtnAbrir
            // 
            this.BtnAbrir.Location = new System.Drawing.Point(483, 176);
            this.BtnAbrir.Margin = new System.Windows.Forms.Padding(4);
            this.BtnAbrir.Name = "BtnAbrir";
            this.BtnAbrir.Size = new System.Drawing.Size(100, 28);
            this.BtnAbrir.TabIndex = 6;
            this.BtnAbrir.Text = "Abrir";
            this.BtnAbrir.UseVisualStyleBackColor = true;
            this.BtnAbrir.Click += new System.EventHandler(this.BtnAbrir_Click);
            // 
            // LblConfig
            // 
            this.LblConfig.AutoSize = true;
            this.LblConfig.ForeColor = System.Drawing.Color.Red;
            this.LblConfig.Location = new System.Drawing.Point(31, 187);
            this.LblConfig.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblConfig.Name = "LblConfig";
            this.LblConfig.Size = new System.Drawing.Size(89, 16);
            this.LblConfig.TabIndex = 7;
            this.LblConfig.Text = "Configuracion";
            this.LblConfig.DoubleClick += new System.EventHandler(this.LblConfig_DoubleClick);
            // 
            // FormInit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(608, 220);
            this.Controls.Add(this.LblConfig);
            this.Controls.Add(this.BtnAbrir);
            this.Controls.Add(this.CmbInstructivo);
            this.Controls.Add(this.CmbOperacion);
            this.Controls.Add(this.CmbProducto);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FormInit";
            this.ShowIcon = false;
            this.Text = "DWI - Digital Work Instruction";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox CmbProducto;
        private System.Windows.Forms.ComboBox CmbOperacion;
        private System.Windows.Forms.ComboBox CmbInstructivo;
        private System.Windows.Forms.Button BtnAbrir;
        private System.Windows.Forms.Label LblConfig;
    }
}


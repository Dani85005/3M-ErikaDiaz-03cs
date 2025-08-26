namespace _3M_ErikaDiaz_03cs
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCel = new System.Windows.Forms.Label();
            this.lblKel = new System.Windows.Forms.Label();
            this.lblFar = new System.Windows.Forms.Label();
            this.txtFel = new System.Windows.Forms.TextBox();
            this.txtFar = new System.Windows.Forms.TextBox();
            this.txtKel = new System.Windows.Forms.TextBox();
            this.btnCal = new System.Windows.Forms.Button();
            this.btnLim = new System.Windows.Forms.Button();
            this.lblTemp = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCel
            // 
            this.lblCel.AutoSize = true;
            this.lblCel.BackColor = System.Drawing.Color.Transparent;
            this.lblCel.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblCel.Location = new System.Drawing.Point(203, 230);
            this.lblCel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblCel.Name = "lblCel";
            this.lblCel.Size = new System.Drawing.Size(101, 23);
            this.lblCel.TabIndex = 0;
            this.lblCel.Text = "CELSIUS";
            // 
            // lblKel
            // 
            this.lblKel.AutoSize = true;
            this.lblKel.BackColor = System.Drawing.Color.Transparent;
            this.lblKel.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblKel.Location = new System.Drawing.Point(203, 341);
            this.lblKel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblKel.Name = "lblKel";
            this.lblKel.Size = new System.Drawing.Size(95, 23);
            this.lblKel.TabIndex = 1;
            this.lblKel.Text = "KELVIN";
            this.lblKel.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblFar
            // 
            this.lblFar.AutoSize = true;
            this.lblFar.BackColor = System.Drawing.Color.Transparent;
            this.lblFar.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblFar.Location = new System.Drawing.Point(167, 288);
            this.lblFar.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblFar.Name = "lblFar";
            this.lblFar.Size = new System.Drawing.Size(139, 23);
            this.lblFar.TabIndex = 2;
            this.lblFar.Text = "FARENGEIT";
            this.lblFar.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtFel
            // 
            this.txtFel.Location = new System.Drawing.Point(314, 227);
            this.txtFel.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtFel.Name = "txtFel";
            this.txtFel.Size = new System.Drawing.Size(172, 30);
            this.txtFel.TabIndex = 3;
            // 
            // txtFar
            // 
            this.txtFar.Location = new System.Drawing.Point(314, 286);
            this.txtFar.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtFar.Name = "txtFar";
            this.txtFar.Size = new System.Drawing.Size(172, 30);
            this.txtFar.TabIndex = 4;
            // 
            // txtKel
            // 
            this.txtKel.Location = new System.Drawing.Point(314, 341);
            this.txtKel.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtKel.Name = "txtKel";
            this.txtKel.Size = new System.Drawing.Size(172, 30);
            this.txtKel.TabIndex = 5;
            // 
            // btnCal
            // 
            this.btnCal.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnCal.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCal.Location = new System.Drawing.Point(111, 430);
            this.btnCal.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnCal.Name = "btnCal";
            this.btnCal.Size = new System.Drawing.Size(187, 72);
            this.btnCal.TabIndex = 6;
            this.btnCal.Text = "CALCULAR";
            this.btnCal.UseVisualStyleBackColor = false;
            this.btnCal.Click += new System.EventHandler(this.btnCal_Click);
            // 
            // btnLim
            // 
            this.btnLim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnLim.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLim.Location = new System.Drawing.Point(375, 430);
            this.btnLim.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnLim.Name = "btnLim";
            this.btnLim.Size = new System.Drawing.Size(196, 72);
            this.btnLim.TabIndex = 7;
            this.btnLim.Text = "LIMPIAR";
            this.btnLim.UseVisualStyleBackColor = false;
            this.btnLim.Click += new System.EventHandler(this.btnLim_Click);
            // 
            // lblTemp
            // 
            this.lblTemp.AutoSize = true;
            this.lblTemp.BackColor = System.Drawing.Color.Transparent;
            this.lblTemp.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemp.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTemp.Location = new System.Drawing.Point(219, 65);
            this.lblTemp.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblTemp.Name = "lblTemp";
            this.lblTemp.Size = new System.Drawing.Size(267, 32);
            this.lblTemp.TabIndex = 8;
            this.lblTemp.Text = "TEMPERATURAS";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_3M_ErikaDiaz_03cs.Properties.Resources.Rrhh_25;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(668, 570);
            this.Controls.Add(this.lblTemp);
            this.Controls.Add(this.btnLim);
            this.Controls.Add(this.btnCal);
            this.Controls.Add(this.txtKel);
            this.Controls.Add(this.txtFar);
            this.Controls.Add(this.txtFel);
            this.Controls.Add(this.lblFar);
            this.Controls.Add(this.lblKel);
            this.Controls.Add(this.lblCel);
            this.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCel;
        private System.Windows.Forms.Label lblKel;
        private System.Windows.Forms.Label lblFar;
        private System.Windows.Forms.TextBox txtFel;
        private System.Windows.Forms.TextBox txtFar;
        private System.Windows.Forms.TextBox txtKel;
        private System.Windows.Forms.Button btnCal;
        private System.Windows.Forms.Button btnLim;
        private System.Windows.Forms.Label lblTemp;
    }
}


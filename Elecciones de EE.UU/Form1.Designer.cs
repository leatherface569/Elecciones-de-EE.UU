namespace Elecciones_de_EE.UU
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
            this.dgvA = new System.Windows.Forms.DataGridView();
            this.dgvB = new System.Windows.Forms.DataGridView();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnAgregarB = new System.Windows.Forms.Button();
            this.btnEliminarB = new System.Windows.Forms.Button();
            this.btnAgregarA = new System.Windows.Forms.Button();
            this.btnEliminarA = new System.Windows.Forms.Button();
            this.cmbEstados = new System.Windows.Forms.ComboBox();
            this.txtPuntos = new System.Windows.Forms.TextBox();
            this.btnProximo = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnReiniciar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvA
            // 
            this.dgvA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvA.Location = new System.Drawing.Point(99, 211);
            this.dgvA.Name = "dgvA";
            this.dgvA.Size = new System.Drawing.Size(240, 150);
            this.dgvA.TabIndex = 0;
            // 
            // dgvB
            // 
            this.dgvB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvB.Location = new System.Drawing.Point(851, 211);
            this.dgvB.Name = "dgvB";
            this.dgvB.Size = new System.Drawing.Size(240, 150);
            this.dgvB.TabIndex = 1;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(560, 280);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 2;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnAgregarB
            // 
            this.btnAgregarB.Location = new System.Drawing.Point(935, 400);
            this.btnAgregarB.Name = "btnAgregarB";
            this.btnAgregarB.Size = new System.Drawing.Size(75, 23);
            this.btnAgregarB.TabIndex = 3;
            this.btnAgregarB.Text = "Agregar";
            this.btnAgregarB.UseVisualStyleBackColor = true;
            this.btnAgregarB.Click += new System.EventHandler(this.btnAgregarB_Click);
            // 
            // btnEliminarB
            // 
            this.btnEliminarB.Location = new System.Drawing.Point(935, 472);
            this.btnEliminarB.Name = "btnEliminarB";
            this.btnEliminarB.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarB.TabIndex = 4;
            this.btnEliminarB.Text = "Eliminar";
            this.btnEliminarB.UseVisualStyleBackColor = true;
            this.btnEliminarB.Click += new System.EventHandler(this.btnEliminarB_Click);
            // 
            // btnAgregarA
            // 
            this.btnAgregarA.Location = new System.Drawing.Point(170, 400);
            this.btnAgregarA.Name = "btnAgregarA";
            this.btnAgregarA.Size = new System.Drawing.Size(75, 23);
            this.btnAgregarA.TabIndex = 5;
            this.btnAgregarA.Text = "Agregar";
            this.btnAgregarA.UseVisualStyleBackColor = true;
            this.btnAgregarA.Click += new System.EventHandler(this.btnAgregarA_Click);
            // 
            // btnEliminarA
            // 
            this.btnEliminarA.Location = new System.Drawing.Point(170, 472);
            this.btnEliminarA.Name = "btnEliminarA";
            this.btnEliminarA.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarA.TabIndex = 6;
            this.btnEliminarA.Text = "Eliminar";
            this.btnEliminarA.UseVisualStyleBackColor = true;
            this.btnEliminarA.Click += new System.EventHandler(this.btnEliminarA_Click);
            // 
            // cmbEstados
            // 
            this.cmbEstados.FormattingEnabled = true;
            this.cmbEstados.Location = new System.Drawing.Point(539, 164);
            this.cmbEstados.Name = "cmbEstados";
            this.cmbEstados.Size = new System.Drawing.Size(121, 21);
            this.cmbEstados.TabIndex = 9;
            // 
            // txtPuntos
            // 
            this.txtPuntos.Location = new System.Drawing.Point(539, 49);
            this.txtPuntos.Name = "txtPuntos";
            this.txtPuntos.Size = new System.Drawing.Size(100, 20);
            this.txtPuntos.TabIndex = 10;
            // 
            // btnProximo
            // 
            this.btnProximo.Location = new System.Drawing.Point(560, 359);
            this.btnProximo.Name = "btnProximo";
            this.btnProximo.Size = new System.Drawing.Size(75, 23);
            this.btnProximo.TabIndex = 11;
            this.btnProximo.Text = "Proximo";
            this.btnProximo.UseVisualStyleBackColor = true;
            this.btnProximo.Click += new System.EventHandler(this.btnProximo_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(507, 410);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(35, 13);
            this.lblResultado.TabIndex = 12;
            this.lblResultado.Text = "label1";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Elecciones_de_EE.UU.Properties.Resources.Hillary_Clinton_by_Gage_Skidmore_4__cropped_;
            this.pictureBox2.Location = new System.Drawing.Point(935, 37);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(112, 148);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Elecciones_de_EE.UU.Properties.Resources.Donald_Trump_official_portrait;
            this.pictureBox1.Location = new System.Drawing.Point(151, 29);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(125, 156);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Location = new System.Drawing.Point(560, 224);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(75, 23);
            this.btnReiniciar.TabIndex = 13;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1231, 637);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnProximo);
            this.Controls.Add(this.txtPuntos);
            this.Controls.Add(this.cmbEstados);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnEliminarA);
            this.Controls.Add(this.btnAgregarA);
            this.Controls.Add(this.btnEliminarB);
            this.Controls.Add(this.btnAgregarB);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.dgvB);
            this.Controls.Add(this.dgvA);
            this.Name = "Form1";
            this.Text = "EleccionEEUU";
            ((System.ComponentModel.ISupportInitialize)(this.dgvA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvA;
        private System.Windows.Forms.DataGridView dgvB;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnAgregarB;
        private System.Windows.Forms.Button btnEliminarB;
        private System.Windows.Forms.Button btnAgregarA;
        private System.Windows.Forms.Button btnEliminarA;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ComboBox cmbEstados;
        private System.Windows.Forms.TextBox txtPuntos;
        private System.Windows.Forms.Button btnProximo;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnReiniciar;
    }
}


namespace Gráfico
{
    partial class frmLucroPizzaria
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnGerarGrafico = new System.Windows.Forms.Button();
            this.lblLucroDia = new System.Windows.Forms.Label();
            this.chartLucro = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartLucro)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGerarGrafico
            // 
            this.btnGerarGrafico.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnGerarGrafico.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGerarGrafico.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGerarGrafico.Location = new System.Drawing.Point(264, 491);
            this.btnGerarGrafico.Name = "btnGerarGrafico";
            this.btnGerarGrafico.Size = new System.Drawing.Size(150, 60);
            this.btnGerarGrafico.TabIndex = 0;
            this.btnGerarGrafico.Text = "Gerar gráfico";
            this.btnGerarGrafico.UseVisualStyleBackColor = false;
            this.btnGerarGrafico.Click += new System.EventHandler(this.btnGerarGrafico_Click_1);
            // 
            // lblLucroDia
            // 
            this.lblLucroDia.AutoSize = true;
            this.lblLucroDia.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLucroDia.Location = new System.Drawing.Point(232, 21);
            this.lblLucroDia.Name = "lblLucroDia";
            this.lblLucroDia.Size = new System.Drawing.Size(137, 24);
            this.lblLucroDia.TabIndex = 1;
            this.lblLucroDia.Text = "Lucro por dia";
            this.lblLucroDia.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblLucroDia.Click += new System.EventHandler(this.lblLucroDia_Click);
            // 
            // chartLucro
            // 
            this.chartLucro.Location = new System.Drawing.Point(30, 59);
            this.chartLucro.Name = "chartLucro";
            this.chartLucro.Size = new System.Drawing.Size(654, 400);
            this.chartLucro.TabIndex = 2;
            this.chartLucro.Text = "chartLucro";
            // 
            // frmLucroPizzaria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(724, 575);
            this.Controls.Add(this.chartLucro);
            this.Controls.Add(this.lblLucroDia);
            this.Controls.Add(this.btnGerarGrafico);
            this.Name = "frmLucroPizzaria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lucro da Semana";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartLucro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGerarGrafico;
        private System.Windows.Forms.Label lblLucroDia;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLucro;
    }
}


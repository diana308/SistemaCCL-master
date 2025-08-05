
namespace wfCCLAPI_Test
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
            this.btnConsultaUsuarios = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDeleteLogic = new System.Windows.Forms.Button();
            this.btnConsultarUsu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnConsultaUsuarios
            // 
            this.btnConsultaUsuarios.Location = new System.Drawing.Point(124, 25);
            this.btnConsultaUsuarios.Name = "btnConsultaUsuarios";
            this.btnConsultaUsuarios.Size = new System.Drawing.Size(75, 23);
            this.btnConsultaUsuarios.TabIndex = 0;
            this.btnConsultaUsuarios.Text = "Consulta Usuarios";
            this.btnConsultaUsuarios.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(43, 25);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 1;
            this.btnSave.TabStop = false;
            this.btnSave.Text = "Guardar";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDeleteLogic
            // 
            this.btnDeleteLogic.Location = new System.Drawing.Point(205, 25);
            this.btnDeleteLogic.Name = "btnDeleteLogic";
            this.btnDeleteLogic.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteLogic.TabIndex = 2;
            this.btnDeleteLogic.Text = "DeleteLogic";
            this.btnDeleteLogic.UseVisualStyleBackColor = true;
            // 
            // btnConsultarUsu
            // 
            this.btnConsultarUsu.Location = new System.Drawing.Point(43, 97);
            this.btnConsultarUsu.Name = "btnConsultarUsu";
            this.btnConsultarUsu.Size = new System.Drawing.Size(75, 23);
            this.btnConsultarUsu.TabIndex = 3;
            this.btnConsultarUsu.Text = "Consultar Usu";
            this.btnConsultarUsu.UseVisualStyleBackColor = true;
            this.btnConsultarUsu.Click += new System.EventHandler(this.btnConsultarUsu_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnConsultarUsu);
            this.Controls.Add(this.btnDeleteLogic);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnConsultaUsuarios);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnConsultaUsuarios;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDeleteLogic;
        private System.Windows.Forms.Button btnConsultarUsu;
    }
}


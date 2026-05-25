namespace Ejercicio5_19881837
{
    partial class Form4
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
            this.label4 = new System.Windows.Forms.Label();
            this.txtIdLibro = new System.Windows.Forms.TextBox();
            this.btnIngresarL = new System.Windows.Forms.Button();
            this.btnLimpiarL = new System.Windows.Forms.Button();
            this.btnEliminarL = new System.Windows.Forms.Button();
            this.btnVolverL = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(267, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "LIBROS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(176, 95);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Id Libro";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(176, 141);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Titulo";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(176, 188);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 19);
            this.label4.TabIndex = 3;
            this.label4.Text = "Autor";
            // 
            // txtIdLibro
            // 
            this.txtIdLibro.Location = new System.Drawing.Point(312, 95);
            this.txtIdLibro.Margin = new System.Windows.Forms.Padding(4);
            this.txtIdLibro.Name = "txtIdLibro";
            this.txtIdLibro.Size = new System.Drawing.Size(148, 26);
            this.txtIdLibro.TabIndex = 4;
            // 
            // btnIngresarL
            // 
            this.btnIngresarL.Location = new System.Drawing.Point(28, 299);
            this.btnIngresarL.Margin = new System.Windows.Forms.Padding(4);
            this.btnIngresarL.Name = "btnIngresarL";
            this.btnIngresarL.Size = new System.Drawing.Size(89, 34);
            this.btnIngresarL.TabIndex = 7;
            this.btnIngresarL.Text = "Ingresar";
            this.btnIngresarL.UseVisualStyleBackColor = true;
            this.btnIngresarL.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnLimpiarL
            // 
            this.btnLimpiarL.Location = new System.Drawing.Point(132, 299);
            this.btnLimpiarL.Margin = new System.Windows.Forms.Padding(4);
            this.btnLimpiarL.Name = "btnLimpiarL";
            this.btnLimpiarL.Size = new System.Drawing.Size(89, 34);
            this.btnLimpiarL.TabIndex = 8;
            this.btnLimpiarL.Text = "Limpiar";
            this.btnLimpiarL.UseVisualStyleBackColor = true;
            this.btnLimpiarL.Click += new System.EventHandler(this.btnLimpiarL_Click);
            // 
            // btnEliminarL
            // 
            this.btnEliminarL.Location = new System.Drawing.Point(237, 299);
            this.btnEliminarL.Margin = new System.Windows.Forms.Padding(4);
            this.btnEliminarL.Name = "btnEliminarL";
            this.btnEliminarL.Size = new System.Drawing.Size(89, 34);
            this.btnEliminarL.TabIndex = 9;
            this.btnEliminarL.Text = "Eliminar";
            this.btnEliminarL.UseVisualStyleBackColor = true;
            this.btnEliminarL.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnVolverL
            // 
            this.btnVolverL.Location = new System.Drawing.Point(522, 299);
            this.btnVolverL.Margin = new System.Windows.Forms.Padding(4);
            this.btnVolverL.Name = "btnVolverL";
            this.btnVolverL.Size = new System.Drawing.Size(89, 34);
            this.btnVolverL.TabIndex = 10;
            this.btnVolverL.Text = "Volver";
            this.btnVolverL.UseVisualStyleBackColor = true;
            this.btnVolverL.Click += new System.EventHandler(this.btnVolverL_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(496, 91);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 11;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(312, 141);
            this.txtTitulo.Margin = new System.Windows.Forms.Padding(4);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(148, 26);
            this.txtTitulo.TabIndex = 12;
            // 
            // txtAutor
            // 
            this.txtAutor.Location = new System.Drawing.Point(312, 188);
            this.txtAutor.Margin = new System.Windows.Forms.Padding(4);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(148, 26);
            this.txtAutor.TabIndex = 13;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 357);
            this.Controls.Add(this.txtAutor);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnVolverL);
            this.Controls.Add(this.btnEliminarL);
            this.Controls.Add(this.btnLimpiarL);
            this.Controls.Add(this.btnIngresarL);
            this.Controls.Add(this.txtIdLibro);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form4";
            this.Text = "Form4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtIdLibro;
        private System.Windows.Forms.Button btnIngresarL;
        private System.Windows.Forms.Button btnLimpiarL;
        private System.Windows.Forms.Button btnEliminarL;
        private System.Windows.Forms.Button btnVolverL;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtAutor;
    }
}
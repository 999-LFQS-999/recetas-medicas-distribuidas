namespace EntidadRecaudadora
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtCIPaciente = new System.Windows.Forms.TextBox();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.btnPagar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblCI = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(25, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(450, 18);
            this.lblTitulo.Text = "2. Módulo Farmacia — Validación (GraphQL) y Venta (TCP)";

            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(25, 53);
            this.lblCodigo.Text = "Código Único Receta:";
            this.txtCodigo.Location = new System.Drawing.Point(175, 50);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(280, 20);
            this.txtCodigo.Text = "REC-001";

            this.lblCI.AutoSize = true;
            this.lblCI.Location = new System.Drawing.Point(25, 88);
            this.lblCI.Text = "CI del Paciente:";
            this.txtCIPaciente.Location = new System.Drawing.Point(175, 85);
            this.txtCIPaciente.Name = "txtCIPaciente";
            this.txtCIPaciente.Size = new System.Drawing.Size(280, 20);
            this.txtCIPaciente.Text = "1234567";

            this.btnVerificar.Location = new System.Drawing.Point(28, 125);
            this.btnVerificar.Name = "btnVerificar";
            this.btnVerificar.Size = new System.Drawing.Size(427, 34);
            this.btnVerificar.Text = "1. Consultar y Validar Receta (GraphQL)";
            this.btnVerificar.UseVisualStyleBackColor = true;
            this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);

            this.lblResultado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResultado.Location = new System.Drawing.Point(28, 170);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Padding = new System.Windows.Forms.Padding(6);
            this.lblResultado.Size = new System.Drawing.Size(427, 75);
            this.lblResultado.Text = "Ingrese Código y CI y presione Consultar (GraphQL)...";

            this.btnPagar.Enabled = false;
            this.btnPagar.Location = new System.Drawing.Point(28, 260);
            this.btnPagar.Name = "btnPagar";
            this.btnPagar.Size = new System.Drawing.Size(427, 38);
            this.btnPagar.Text = "2. Autorizar y Registrar Venta de Medicamento (Socket TCP)";
            this.btnPagar.UseVisualStyleBackColor = true;
            this.btnPagar.Click += new System.EventHandler(this.btnPagar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 320);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblCI);
            this.Controls.Add(this.txtCIPaciente);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnPagar);
            this.Name = "Form1";
            this.Text = "Farmacia Autorizada - GraphQL + Sockets TCP";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtCIPaciente;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnPagar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblCI;
    }
}

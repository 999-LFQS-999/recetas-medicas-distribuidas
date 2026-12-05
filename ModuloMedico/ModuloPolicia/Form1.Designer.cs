namespace ModuloPolicia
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
            this.txtCI = new System.Windows.Forms.TextBox();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtFecha = new System.Windows.Forms.TextBox();
            this.txtDiagnostico = new System.Windows.Forms.TextBox();
            this.txtMedicamentos = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblCI = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblDiagnostico = new System.Windows.Forms.Label();
            this.lblMedicamentos = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(25, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(410, 18);
            this.lblTitulo.Text = "1. Módulo Médico — Emisión de Receta (SOAP + REST)";

            this.lblCI.AutoSize = true;
            this.lblCI.Location = new System.Drawing.Point(25, 53);
            this.lblCI.Text = "CI Paciente (SEGIP):";
            this.txtCI.Location = new System.Drawing.Point(180, 50);
            this.txtCI.Name = "txtCI";
            this.txtCI.Size = new System.Drawing.Size(250, 20);
            this.txtCI.Text = "1234567";

            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(25, 88);
            this.lblCodigo.Text = "Código Único Receta:";
            this.txtCodigo.Location = new System.Drawing.Point(180, 85);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(250, 20);
            this.txtCodigo.Text = "REC-100";

            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(25, 123);
            this.lblNombre.Text = "Nombre Paciente:";
            this.txtNombre.Location = new System.Drawing.Point(180, 120);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(250, 20);
            this.txtNombre.Text = "Juan Perez";

            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(25, 158);
            this.lblFecha.Text = "Fecha (YYYY-MM-DD):";
            this.txtFecha.Location = new System.Drawing.Point(180, 155);
            this.txtFecha.Name = "txtFecha";
            this.txtFecha.Size = new System.Drawing.Size(250, 20);
            this.txtFecha.Text = "2026-11-30";

            this.lblDiagnostico.AutoSize = true;
            this.lblDiagnostico.Location = new System.Drawing.Point(25, 193);
            this.lblDiagnostico.Text = "Diagnóstico Médico:";
            this.txtDiagnostico.Location = new System.Drawing.Point(180, 190);
            this.txtDiagnostico.Name = "txtDiagnostico";
            this.txtDiagnostico.Size = new System.Drawing.Size(250, 20);
            this.txtDiagnostico.Text = "Infección respiratoria aguda";

            this.lblMedicamentos.AutoSize = true;
            this.lblMedicamentos.Location = new System.Drawing.Point(25, 228);
            this.lblMedicamentos.Text = "Medicamentos Prescritos:";
            this.txtMedicamentos.Location = new System.Drawing.Point(180, 225);
            this.txtMedicamentos.Multiline = true;
            this.txtMedicamentos.Name = "txtMedicamentos";
            this.txtMedicamentos.Size = new System.Drawing.Size(250, 50);
            this.txtMedicamentos.Text = "Amoxicilina 500mg c/8h, Paracetamol 500mg";

            this.btnRegistrar.Location = new System.Drawing.Point(28, 295);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(402, 38);
            this.btnRegistrar.Text = "1. Validar CI en SEGIP (SOAP) y Emitir Receta (REST)";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(465, 355);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblCI);
            this.Controls.Add(this.txtCI);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.txtFecha);
            this.Controls.Add(this.lblDiagnostico);
            this.Controls.Add(this.txtDiagnostico);
            this.Controls.Add(this.lblMedicamentos);
            this.Controls.Add(this.txtMedicamentos);
            this.Controls.Add(this.btnRegistrar);
            this.Name = "Form1";
            this.Text = "Ministerio de Salud - Módulo Médico (SOAP + REST)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtCI;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtFecha;
        private System.Windows.Forms.TextBox txtDiagnostico;
        private System.Windows.Forms.TextBox txtMedicamentos;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblCI;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblDiagnostico;
        private System.Windows.Forms.Label lblMedicamentos;
    }
}

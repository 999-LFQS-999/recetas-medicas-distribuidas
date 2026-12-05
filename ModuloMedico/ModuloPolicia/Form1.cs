using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using ModuloPolicia.SegipRef;

namespace ModuloPolicia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnRegistrar_Click(object sender, EventArgs e)
        {
            string ci = txtCI.Text.Trim();
            string codigo = txtCodigo.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string fecha = txtFecha.Text.Trim();
            string diagnostico = txtDiagnostico.Text.Trim();
            string medicamentos = txtMedicamentos.Text.Trim();

            if (string.IsNullOrEmpty(ci) || string.IsNullOrEmpty(codigo) || string.IsNullOrEmpty(nombre) ||
                string.IsNullOrEmpty(diagnostico) || string.IsNullOrEmpty(medicamentos))
            {
                MessageBox.Show("Por favor complete todos los datos del paciente y la receta médica.");
                return;
            }

            try
            {
                SegipServiceSoapClient segipClient = new SegipServiceSoapClient();
                bool ciValido = segipClient.verificarCI(ci);

                if (!ciValido)
                {
                    MessageBox.Show("SEGIP (SOAP): La Cédula de Identidad '" + ci + "' NO es válida. No se puede emitir la receta médica.", "Validación SEGIP Rechazada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (HttpClient client = new HttpClient())
                {
                    var nuevaReceta = new
                    {
                        codigo_unico = codigo,
                        ci_paciente = ci,
                        nombre_paciente = nombre,
                        fecha = string.IsNullOrEmpty(fecha) ? DateTime.Now.ToString("yyyy-MM-dd") : fecha,
                        diagnostico = diagnostico,
                        medicamentos = medicamentos,
                        estado = "emitida"
                    };

                    string json = JsonConvert.SerializeObject(nuevaReceta);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync("http://127.0.0.1:8000/api/receta", content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Paciente validado en SEGIP (SOAP) y Receta '" + codigo + "' emitida con éxito en Central Registro (REST).", "Receta Emitida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCodigo.Clear();
                        txtDiagnostico.Clear();
                        txtMedicamentos.Clear();
                    }
                    else
                    {
                        string respBody = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Error al registrar la receta en el servicio REST: " + response.StatusCode + "\n" + respBody);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }
    }
}

using System;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EntidadRecaudadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnVerificar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            string ci = txtCIPaciente.Text.Trim();

            if (string.IsNullOrEmpty(codigo) || string.IsNullOrEmpty(ci))
            {
                MessageBox.Show("Por favor ingrese el Código Único de la Receta y el CI del Paciente.");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string query = @"
                    query($cod: String!) {
                        consultarReceta(codigo_unico: $cod) {
                            codigo_unico
                            ci_paciente
                            nombre_paciente
                            fecha
                            diagnostico
                            medicamentos
                            estado
                        }
                    }";

                    var payload = new
                    {
                        query = query,
                        variables = new { cod = codigo }
                    };

                    string json = JsonConvert.SerializeObject(payload);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync("http://localhost:4000/graphql", content);
                    string resultJson = await response.Content.ReadAsStringAsync();

                    JObject parsed = JObject.Parse(resultJson);
                    var recetaData = parsed["data"]?["consultarReceta"];

                    if (recetaData == null || recetaData.Type == JTokenType.Null)
                    {
                        lblResultado.Text = "ERROR: La receta '" + codigo + "' NO existe en el Sistema Central.";
                        btnPagar.Enabled = false;
                        return;
                    }

                    string ciReceta = recetaData["ci_paciente"].ToString();
                    string nombre = recetaData["nombre_paciente"].ToString();
                    string fecha = recetaData["fecha"].ToString();
                    string diagnostico = recetaData["diagnostico"].ToString();
                    string medicamentos = recetaData["medicamentos"].ToString();
                    string estado = recetaData["estado"].ToString();

                    if (ciReceta != ci)
                    {
                        lblResultado.Text = "ERROR: La receta '" + codigo + "' existe, pero NO fue emitida para el paciente con CI " + ci + " (pertenece al CI " + ciReceta + ").";
                        btnPagar.Enabled = false;
                        return;
                    }

                    if (estado.ToLower() == "vendida")
                    {
                        lblResultado.Text = "ERROR: La receta '" + codigo + "' del paciente " + nombre + " YA FUE UTILIZADA previamente (Estado: VENDIDA).";
                        btnPagar.Enabled = false;
                        return;
                    }

                    if (estado.ToLower() == "vencida")
                    {
                        lblResultado.Text = "ERROR: La receta '" + codigo + "' está VENCIDA. No se autoriza la venta.";
                        btnPagar.Enabled = false;
                        return;
                    }

                    lblResultado.Text = "AUTORIZADO PARA VENTA | Paciente: " + nombre + " (CI: " + ciReceta + ")\n" +
                                        "Fecha: " + fecha + " | Diagnóstico: " + diagnostico + "\n" +
                                        "Medicamentos: " + medicamentos + " | Estado actual: " + estado.ToUpper();
                    btnPagar.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar GraphQL (puerto 4000): " + ex.Message);
            }
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();

            try
            {
                using (TcpClient tcpClient = new TcpClient("127.0.0.1", 5000))
                using (NetworkStream stream = tcpClient.GetStream())
                using (StreamWriter writer = new StreamWriter(stream) { AutoFlush = true })
                using (StreamReader reader = new StreamReader(stream))
                {
                    writer.WriteLine("VENDER:" + codigo);

                    string respuesta = reader.ReadLine();

                    if (respuesta != null && respuesta.StartsWith("OK"))
                    {
                        MessageBox.Show("¡Venta registrada por Socket TCP!\n" + respuesta, "Venta de Receta Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblResultado.Text = "Estado actualizado en tiempo real: VENDIDA (" + codigo + ")";
                        btnPagar.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("El Servidor TCP rechazó la venta:\n" + respuesta, "Error en Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con el Servidor de Sockets TCP (Puerto 5000): " + ex.Message);
            }
        }
    }
}

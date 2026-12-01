using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SE_EVA_CRD.Views
{
    public partial class FrmCrearCliente : Form
    {
        private static readonly string apiUrl = "https://api.groq.com/openai/v1/chat/completions";
        private List<Dictionary<string, string>> historial = new List<Dictionary<string, string>>();

        
        public FrmCrearCliente()
        {
            InitializeComponent();
        }

        private async Task<string> getGroqResponse(string prompt)
        {
            Dictionary<string, string> item = new Dictionary<string, string>
            {
                { "role", "user" },
                { "content", prompt }
            };

            historial.Add(item);

            var requestBody = new { model = "openai/gpt-oss-120b", max_tokens = 2048, messages = historial };

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(apiUrl, content);
                var responseString = await response.Content.ReadAsStringAsync();

                dynamic result = JsonConvert.DeserializeObject(responseString);
                string reply = result.choices[0].message.content.ToString();

                Dictionary<string, string> hist = new Dictionary<string, string>
                {
                    { "role", "user" },
                    { "content", reply }
                };

                historial.Add(hist);

                return reply;
            }
        }

        private string Datos()
        {
            StringBuilder prompt = new StringBuilder();

            prompt.AppendLine(@"Con tu motor de inferencia y con los datos del cliente, determine si esa persona es
                sujeta a credito, la salida debe ser: Credito Aprobado, Credito Condicionado, Credito Negado"
            );

            //string url = "Server = 3.128.144.165; Database = SE202603; UID = experto; PWD = 123";
            //SqlConnection conn = new SqlConnection(url);
            //SqlDataAdapter adpArticulo = new SqlDataAdapter("SELECT * FROM articulo", conn);

            //DataTable tbArticulo = new DataTable();
            //adpArticulo.Fill(tbArticulo);


            prompt.AppendLine("Datos del cliente: ");
            prompt.AppendLine("Monto Solicitado: " + Entmonto.Text);
            prompt.AppendLine("Plazo Solicitado: " + EntPlazo.Text);
            prompt.AppendLine("Destino Credito: " + EntDestino.Text);
            prompt.AppendLine("Edad: " + EntEdad.Text);
            prompt.AppendLine("Estado Civil: " + EntEstadoCivil.Text);
            prompt.AppendLine("Cantidad de dependientes: " + EntDependientes.Text);
            prompt.AppendLine("Tipo Empleo: " + EntTipoEmpleo.Text);
            prompt.AppendLine("Antiguedad: " + EntAntiguedad.Text);
            prompt.AppendLine("Ingresos Mensual: " + EntIngreso.Text);
            prompt.AppendLine("Gasto: " + EntGasto.Text);
            prompt.AppendLine("Otras Obligaciones: " + EntOtrasObligaciones.Text);
            prompt.AppendLine("Creditos Anteriores: " + EntCreditosAnteriores.Text);
            prompt.AppendLine("Creditos en Mora: " + EntCreditosEnMora.Text);

            return prompt.ToString();
        }

        private async void button1_Click(object sender, EventArgs e)
        {

            //if (.Text.Length > 0)
            //{
            //string pregunta = textBox1.Text;

            //richTextBox1.AppendText("Usuario " + pregunta + "\n");
                string pregunta = Datos();
                string respuesta = await getGroqResponse(pregunta);
                richTextBox1.AppendText(respuesta + "\n");
                //textBox1.Clear();

            //}
        }
    }
}

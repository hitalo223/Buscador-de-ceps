using Newtonsoft.Json;
using System.Runtime.ConstrainedExecution;

namespace WindFormAppConsumirAPICEp
{
    public partial class Form1 : Form
    {
        Cep objCep = new Cep();
        public Form1()
        {
            InitializeComponent();
        }

        private void BuscarCep(string cep)
        {
            HttpClient client = new HttpClient();
            string url = $"https://brasilapi.com.br/api/cep/v1/{cep}";

            var response = client.GetAsync(url).Result;
            if (!response.IsSuccessStatusCode.Equals(true))
            {

                MessageBox.Show("CEP não encontrado. Verifique o numero e tente novamente.", "erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            var jsonResponse = response.Content.ReadAsStringAsync().Result;
             objCep = JsonConvert.DeserializeObject<Cep>(jsonResponse) ?? new Cep();


           

        }

        private void PreencherDataGridView()
            {
                  if(Dgv1.Rows.Count > 0)
                  {
                Dgv1.Rows.Clear();

                  }

            Dgv1.Columns.Add("ColCEp", "Cep");
            Dgv1.Rows.Add(objCep.city);
            Dgv1.Rows.Add(objCep.street);
            Dgv1.Rows.Add(objCep.neighborhood);
            }

        private void Btn1_Click(object sender, EventArgs e)
        {
            string cep = TxtBoxCep.Text.Trim();
            if (String.IsNullOrEmpty(cep))
            {
                MessageBox.Show("Por favor, digite um CEP Valido.",
                    "Erro", MessageBoxButtons. OK, MessageBoxIcon.Error);
                return;

            }
            BuscarCep(cep);
            
            if (objCep != null)
            {
                PreencherDataGridView();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    
    }
}

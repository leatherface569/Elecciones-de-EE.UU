using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Elecciones_de_EE.UU
{
    public partial class Form1 : Form
    {
        Dictionary<string, int> Republicanos = new Dictionary<string, int>();
        Dictionary<string, int> Democratas = new Dictionary<string, int>();

        Dictionary<string, (string Abrev, int Votos)> estadosEEUU = new Dictionary<string, (string, int)>()
        {
            {"Alabama", ("AL", 9)},
            {"Alaska", ("AK", 3)},
            {"Arizona", ("AZ", 11)},
            {"Arkansas", ("AR", 6)},
            {"California", ("CA", 54)},
            {"Colorado", ("CO", 10)},
            {"Connecticut", ("CT", 7)},
            {"Delaware", ("DE", 3)},
            {"Florida", ("FL", 30)},
            {"Georgia", ("GA", 16)},
            {"Hawaii", ("HI", 4)},
            {"Idaho", ("ID", 4)},
            {"Illinois", ("IL", 19)},
            {"Indiana", ("IN", 11)},
            {"Iowa", ("IA", 6)},
            {"Kansas", ("KS", 6)},
            {"Kentucky", ("KY", 8)},
            {"Louisiana", ("LA", 8)},
            {"Maine", ("ME", 4)},
            {"Maryland", ("MD", 10)},
            {"Massachusetts", ("MA", 11)},
            {"Michigan", ("MI", 15)},
            {"Minnesota", ("MN", 10)},
            {"Mississippi", ("MS", 6)},
            {"Missouri", ("MO", 10)},
            {"Montana", ("MT", 4)},
            {"Nebraska", ("NE", 5)},
            {"Nevada", ("NV", 6)},
            {"New Hampshire", ("NH", 4)},
            {"New Jersey", ("NJ", 14)},
            {"New Mexico", ("NM", 5)},
            {"New York", ("NY", 28)},
            {"North Carolina", ("NC", 16)},
            {"North Dakota", ("ND", 3)},
            {"Ohio", ("OH", 17)},
            {"Oklahoma", ("OK", 7)},
            {"Oregon", ("OR", 8)},
            {"Pennsylvania", ("PA", 19)},
            {"Rhode Island", ("RI", 4)},
            {"South Carolina", ("SC", 9)},
            {"South Dakota", ("SD", 3)},
            {"Tennessee", ("TN", 11)},
            {"Texas", ("TX", 40)},
            {"Utah", ("UT", 6)},
            {"Vermont", ("VT", 3)},
            {"Virginia", ("VA", 13)},
            {"Washington", ("WA", 12)},
            {"West Virginia", ("WV", 4)},
            {"Wisconsin", ("WI", 10)},
            {"Wyoming", ("WY", 3)}
        };

        const int META = 270;

        public Form1()
        {
            InitializeComponent();
            dgvA.Columns.Add("Estado", "Estado");
            dgvA.Columns.Add("Votos", "Votos");

            dgvB.Columns.Add("Estado", "Estado");
            dgvB.Columns.Add("Votos", "Votos");

            CargarEstados();

            cmbEstados.SelectedIndexChanged += (s, e) =>
            {
                if (cmbEstados.SelectedItem != null)
                {
                    string texto = cmbEstados.SelectedItem.ToString();
                    string estado = texto.Split('(')[0].Trim();

                    if (estadosEEUU.ContainsKey(estado))
                    {
                        txtPuntos.Text = estadosEEUU[estado].Votos.ToString();
                    }
                }
            };
        }
        void CargarEstados()
        {
            foreach (var e in estadosEEUU)
            {
                cmbEstados.Items.Add($"{e.Key} ({e.Value.Abrev}) - {e.Value.Votos} votos");
            }
        }
        private void btnAgregarA_Click(object sender, EventArgs e)
        {
            AgregarEstado(Republicanos, dgvA, "A");
        }

        private void btnAgregarB_Click(object sender, EventArgs e)
        {
            AgregarEstado(Democratas, dgvB, "B");
        }

        void AgregarEstado(Dictionary<string, int> votos, DataGridView dgv, string candidato)
        {
            if (cmbEstados.SelectedItem == null || string.IsNullOrWhiteSpace(txtPuntos.Text))
            {
                MessageBox.Show("Seleccione un estado y escriba los puntos.");
                return;
            }

            string estado = cmbEstados.SelectedItem.ToString();
            int puntos;

            if (!int.TryParse(txtPuntos.Text, out puntos))
            {
                MessageBox.Show("Ingrese un número válido de puntos.");
                return;
            }

            if (votos.ContainsKey(estado))
            {
                MessageBox.Show("Este estado ya fue asignado al candidato " + candidato);
                return;
            }

            votos[estado] = puntos;
            ActualizarTabla(dgv, votos);

            cmbEstados.Items.Remove(estado);
            txtPuntos.Clear();

            CalcularGanador();
        }

        private void btnEliminarA_Click(object sender, EventArgs e)
        {
            EliminarEstado(Republicanos, dgvA);
        }

        private void btnEliminarB_Click(object sender, EventArgs e)
        {
            EliminarEstado(Democratas, dgvB);
        }

        void EliminarEstado(Dictionary<string, int> votos, DataGridView dgv)
        {
            if (dgv.CurrentRow != null)
            {
                string estado = dgv.CurrentRow.Cells[0].Value.ToString();
                votos.Remove(estado);
                ActualizarTabla(dgv, votos);

                if (!cmbEstados.Items.Contains(estado))
                    cmbEstados.Items.Add(estado);
            }
        }
        void ActualizarTabla(DataGridView dgv, Dictionary<string, int> votos)
        {
            dgv.Rows.Clear();
            foreach (var item in votos)
            {
                dgv.Rows.Add(item.Key, item.Value);
            }
        }
        void CalcularGanador()
        {
            int totalA = CalcularTotal(Republicanos);
            int totalB = CalcularTotal(Democratas);

            if (totalA >= META)
            {
                MessageBox.Show("🏆 ¡Tenemos ganador! El candidato A gana con " + totalA + " puntos.");
                lblResultado.Text = "Tenemos ganador: Candidato A con " + totalA + " puntos.";
            }
            else if (totalB >= META)
            {
                MessageBox.Show("🏆 ¡Tenemos ganador! El candidato B gana con " + totalB + " puntos.");
                lblResultado.Text = "Tenemos ganador: Candidato B con " + totalB + " puntos.";
            }
            else
            {
                lblResultado.Text = "Aún no hay ganador.";
            }
        }
        int CalcularTotal(Dictionary<string, int> votos)
        {
            int total = 0;
            foreach (var item in votos.Values)
            {
                total += item;
            }
            return total;
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            int totalA = CalcularTotal(Republicanos);
            int totalB = CalcularTotal(Democratas);

            int faltaA = META - totalA;
            int faltaB = META - totalB;

            if (faltaA < faltaB)
                MessageBox.Show("Candidato A está más cerca, le faltan " + faltaA + " puntos.");
            else if (faltaB < faltaA)
                MessageBox.Show("Candidato B está más cerca, le faltan " + faltaB + " puntos.");
            else
                MessageBox.Show("Ambos están empatados, les faltan " + faltaA + " puntos.");
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            CalcularGanador();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            {
                Republicanos.Clear();
                Democratas.Clear();

                dgvA.Rows.Clear();
                dgvB.Rows.Clear();

                cmbEstados.Items.Clear();
                txtPuntos.Clear();
                lblResultado.Text = "Aún no hay ganador.";

                CargarEstados();

                MessageBox.Show("La elección se ha reiniciado. ¡Empieza una nueva ronda!");
            }
        }
   }
}

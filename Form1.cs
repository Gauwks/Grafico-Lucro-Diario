using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Gráfico
{
    public partial class frmLucroPizzaria : Form
    {
        public frmLucroPizzaria()
        {
            InitializeComponent();
            ConfigurarGrafico();
        }
        private void ConfigurarGrafico()
        {
            chartLucro.Series.Clear();
            chartLucro.ChartAreas.Clear();
            chartLucro.ChartAreas.Add(new ChartArea("Area1"));
            chartLucro.Legends.Clear();
            chartLucro.Legends.Add(new Legend("Legenda"));
            chartLucro.ChartAreas[0].AxisX.Title = "Dia da Semana";
            chartLucro.ChartAreas[0].AxisY.Title = "Lucro (R$)";
            lblLucroDia.Text = "Lucro Diário da Pizzaria";
        }

        private void btnGerarGrafico_Click(object sender, EventArgs e)
        {
            var lucroSemanal = new List<(string dia, double lucro)>
            {
                ("Quarta", 350.00),
                ("Quinta", 420.50),
                ("Sexta", 820.75),
                ("Sábado", 980.90),
                ("Domingo", 760.40)
            };

            GerarGraficoLucro(lucroSemanal);
        }

        private void GerarGraficoLucro(List<(string dia, double lucro)> dados)
        {
            chartLucro.Series.Clear();
            var serie = new Series("Lucro Diário");
            serie.ChartType = SeriesChartType.Column;
            serie.ChartArea = "Area1";
            serie.IsValueShownAsLabel = true;

            foreach (var item in dados)
            {
                int indice = serie.Points.AddY(item.lucro);
                serie.Points[indice].AxisLabel = item.dia;
            }

            chartLucro.Titles.Clear();
            chartLucro.Titles.Add("Lucro Diário da Pizzaria (Quarta a Domingo)");
            chartLucro.Series.Add(serie);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGerarGrafico_Click_1(object sender, EventArgs e)
        {
            var dados = new List<(string dia, double lucro)>
            {
                ("Quarta", 850),
                ("Quinta", 920),
                ("Sexta", 1350),
                ("Sábado", 1800),
                ("Domingo", 1600)
            };

            double total = dados.Sum(d => d.lucro);

            chartLucro.Series.Clear();
            chartLucro.Titles.Clear();
            chartLucro.ChartAreas.Clear();
         

            ChartArea area = new ChartArea("Area1");
            chartLucro.ChartAreas.Add(area);

            Series serie = new Series("Lucro Diário");
            serie.ChartType = SeriesChartType.Pie;
            serie.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            serie.Label = "#VALX\nR$#VALY{N0} ou \n#PERCENT";

            Color[] cores =
            {
                Color.OrangeRed,
                Color.Goldenrod,
                Color.MediumSeaGreen,
                Color.CornflowerBlue,
                Color.MediumPurple
            };


               int indice = 0;


            foreach (var item in dados)
            {
                int ponto = serie.Points.AddY(item.lucro);
                serie.Points[ponto].AxisLabel = item.dia;
                serie.Points[ponto].LegendText = item.dia;
                serie.Points[ponto].Color = cores[indice];


                double percentual = (item.lucro / total) * 100;

                indice++;
            }

            chartLucro.Series.Add(serie);

        }

        private void lblLucroDia_Click(object sender, EventArgs e)
        {

        }

        private void lstPorcentagens_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

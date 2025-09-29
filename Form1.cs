namespace ProjectSQLTABLE
{
    using System.Data;
    using System.Windows.Forms;
    using Microsoft.Data.SqlClient;

    public partial class Form1 : Form
    {
        private List<string> vistasDisponibles = new List<string>
        {
            "vw_CategoriasCantidad",
            "vw_MasVendido",
            "vw_ClientesPorTerritorio",
            "vw_EmpleadosPorDepartamento",
            "vw_ProductosPorCategoria",
            "vw_VentasPorAnio",
            "vw_InventarioPorUbicacion",
            "vw_ProductosSinSubcategoria"


        };


        public Form1()
        {
            string connectionString = "Server=LaptCharli\\SQLEXPRESS;Database=AdventureWorks2019;Integrated Security=True;TrustServerCertificate=True;";

            InitializeComponent();
            CargarComboBox();
            cbVistas.SelectedIndexChanged += cbVistas_SelectedIndexChanged;
            CargarVista(vistasDisponibles[0]);
        }

        private void CargarComboBox()
        {
            cbVistas.DataSource = vistasDisponibles;
        }

        private void cbVistas_SelectedIndexChanged(object sender, EventArgs e)
        {
            string vistaSeleccionada = cbVistas.SelectedItem.ToString();
            CargarVista(vistaSeleccionada);
        }


        

        private void CargarVista()
        {
            string connectionString = "Server=LaptCharli\\SQLEXPRESS;Database=AdventureWorks2019;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM vw_CategoriasCantidad";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dtgvista.DataSource = dt;
            }
        }


        private void CargarVista(string nombreVista)
        {
            string connectionString = "Server=LaptCharli\\SQLEXPRESS;Database=AdventureWorks2019;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string query = $"SELECT * FROM {nombreVista}";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dtgvista.DataSource = dt;
                    dtgvista.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dtgvista.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la vista: " + ex.Message);
                }
            }
        }

        private void ProbarConexion()
        {
            string connectionString = "Server=LaptCharli\\SQLEXPRESS;Database=AdventureWorks2019;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MessageBox.Show(" Conexión exitosa");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(" Error de conexión: " + ex.Message);
                }
            }
        }

        private void btnprob_Click(object sender, EventArgs e)
        {
            ProbarConexion();

        }

        
    }
}

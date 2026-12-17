using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace tp_rinaldi
{
    public partial class liste : Form
    {
        private static SqlConnection cnx;
        private const string chaineConnexion =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=gestionstock;Integrated Security=True";


        public liste()
        {
            InitializeComponent();
        }

        private void liste_Load(object sender, EventArgs e)
        {
            categorie_load();
        }

        private SqlConnection Connexion()
        {
            try
            {
                if (cnx == null)
                    cnx = new SqlConnection(chaineConnexion);

                if (cnx.State == ConnectionState.Broken)
                    cnx.Close();

                if (cnx.State == ConnectionState.Closed)
                    cnx.Open();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Connexion impossible à gestionstock :\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return cnx;
        }

        private void categorie_load()
        {
            var combo = C_RCategorie;
            var texte = L_RCategorie;

            const string sql = "SELECT code_categorie, libelle FROM CATEGORIE ORDER BY libelle";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, Connexion()))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);

                    DataRow tous = dt.NewRow();
                    tous["code_categorie"] = "*";
                    tous["libelle"] = "*";
                    dt.Rows.InsertAt(tous, 0);

                    combo.DataSource = dt;
                    combo.DisplayMember = "libelle";
                    combo.ValueMember = "code_categorie";
                    combo.SelectedIndex = 0;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur de chargement des catégories :\n" + ex.Message);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            cnx?.Close();
            base.OnFormClosed(e);
        }
    }
}
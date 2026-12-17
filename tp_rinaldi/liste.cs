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

        private bool ordre = true;
        private bool load = true;

        public liste()
        {
            InitializeComponent();
        }

        private void liste_Load(object sender, EventArgs e)
        {
            Connexion();
            categorie_load();
            fabricant_load();
            depot_load();
            libele_load();
            grid_load();
            load = false;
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

            const string sql = "SELECT code_categorie, libelle FROM CATEGORIE ORDER BY libelle ";
            

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, cnx))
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

        private void fabricant_load()
        {
            var combo = C_RFabricant;

            const string sql = "SELECT ref_fabricant, marque FROM FABRICANT ORDER BY marque";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);

                    DataRow tous = dt.NewRow();
                    tous["ref_fabricant"] = "*";
                    tous["marque"] = "*";
                    dt.Rows.InsertAt(tous, 0);

                    combo.DataSource = dt;
                    combo.DisplayMember = "marque";
                    combo.ValueMember = "ref_fabricant";
                    combo.SelectedIndex = 0;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur de chargement des catégories :\n" + ex.Message);
            }
        }
        private void depot_load()
        {
            var combo = C_RDepot;

            const string sql = "SELECT num_depot, nom FROM DEPOT ORDER BY nom";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);

                    DataRow tous = dt.NewRow();
                    tous["num_depot"] = -1;
                    tous["nom"] = "*";
                    dt.Rows.InsertAt(tous, 0);

                    combo.DataSource = dt;
                    combo.DisplayMember = "nom";
                    combo.ValueMember = "num_depot";
                    combo.SelectedIndex = 0;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur de chargement des catégories :\n" + ex.Message);
            }
        }

        private void libele_load()
        {
            var combo = C_RLibele;

            const string sql = "SELECT ref_article, libelle FROM ARTICLE ORDER BY libelle";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);

                    DataRow tous = dt.NewRow();
                    tous["ref_article"] = "*";
                    tous["libelle"] = "*";
                    dt.Rows.InsertAt(tous, 0);

                    combo.DataSource = dt;
                    combo.DisplayMember = "libelle";
                    combo.ValueMember = "ref_article";
                    combo.SelectedIndex = 0;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur de chargement des catégories :\n" + ex.Message);
            }
        }

        private void grid_load()
        {
            var grid = G_Liste;

            // filtre
            string cat = C_RCategorie.SelectedValue?.ToString() ?? "*";
            string fab = C_RFabricant.SelectedValue?.ToString() ?? "*";
            string dep = C_RDepot.SelectedValue?.ToString() ?? "-1";
            string lib = C_RLibele.Text.Trim();

            string sql =
                "SELECT TOP 20 a.ref_article AS [Référence], " +
                "a.libelle AS [Libellé], " +
                "a.libelle_categorie AS [Catégorie], " +
                "a.nom_entreprise AS [Fabricant], " +
                "a.libelle_unite AS [Unité] " +
                "FROM V_ARTICLE_DETAIL a WHERE 1 = 1 ";

            SqlCommand cmd = new SqlCommand();

            if (cat != "*")
            {
                sql += "AND a.code_categorie = @cat ";
                cmd.Parameters.AddWithValue("@cat", cat);
            }
            if (fab != "*")
            {
                sql += "AND a.ref_fabricant = @fab ";
                cmd.Parameters.AddWithValue("@fab", fab);
            }
            if (dep != "-1")
            {
                sql += "AND a.ref_article IN (SELECT ref_article FROM V_ARTICLE_DEPOT WHERE num_depot = @dep) ";
                cmd.Parameters.AddWithValue("@dep", int.Parse(dep));
            }
            if (lib != "" && lib != "*")
            {
                sql += "AND a.libelle LIKE @lib ";
                cmd.Parameters.AddWithValue("@lib", lib.Replace('*', '%'));
            }


            sql += ordre ? "ORDER BY a.ref_article DESC" : "ORDER BY a.ref_article ASC";

            try
            {
                // Mémorise la position du scroll
                int scroll = grid.FirstDisplayedScrollingRowIndex;

                cmd.CommandText = sql;

                cmd.Connection = cnx;

                using (cmd)
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);

                    grid.DataSource = dt;
                    grid.ReadOnly = true;
                    grid.AllowUserToAddRows = false;
                    grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    grid.RowHeadersVisible = false;
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

                // Restaure la position du scroll
                if (scroll >= 0 && scroll < grid.RowCount)
                    grid.FirstDisplayedScrollingRowIndex = scroll;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur de chargement des articles :\n" + ex.Message);
            }
        }


        // checkbox ordre croissant decroissant
        private void C_Decroissant_CheckStateChanged(object sender, EventArgs e)
        {
            ordre = ordre ? false : true;
            grid_load();
        }

        // combobox change
        private void C_RCategorie_SelectedValueChanged(object sender, EventArgs e)
        {
            if (load) return;
            grid_load();
        }

        private void C_RFabricant_SelectedValueChanged(object sender, EventArgs e)
        {
            if (load) return;
            grid_load();
        }

        private void C_RDepot_SelectedValueChanged(object sender, EventArgs e)
        {
            if (load) return;
            grid_load();
        }

        private void C_RLibele_SelectedValueChanged(object sender, EventArgs e)
        {
            if (load) return;
            grid_load();
        }

        // fin combobox change

        // bouton ajouter un article
        private void B_AddArticle_Click(object sender, EventArgs e)
        {
            ordre = ordre ? false : true;
            grid_load();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            cnx?.Close();
            base.OnFormClosed(e);
        }
    }
}
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace tp_rinaldi
{
    public partial class liste : Form
    {
        // connnexion a la bdd
        public static SqlConnection cnx;
        
        // login a la bdd
        public const string chaineConnexion =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=gestionstock;Integrated Security=True";

        // variable si on a deja tout charger
        private bool load = true;

        // variable de test pour aller directement sur la bonne vue
        private string devlog = "a";



        // fonction de base de C#
        public liste()
        {
            InitializeComponent();
        }

        // Fonction au chargement de l'interface graphique 
        private void liste_Load(object sender, EventArgs e)
        {
            // appelle la fonction pour charger les info dans les combo
            // voir la fonction combo_load pour comprendre les paramètre
            combo_load(C_RCategorie, "CATEGORIE", "code_categorie", "libelle", "*");
            combo_load(C_RFabricant, "FABRICANT", "ref_fabricant", "marque", "*");
            combo_load(C_RDepot, "DEPOT", "num_depot", "nom", -1);
            combo_load(C_RLibele, "ARTICLE", "ref_article", "libelle", "*");

            // appelle la fonction pour charger les info dans le grid
            grid_load();

            if (devlog == "a")
            {
                this.Hide();

                using (article f = new article(this))   // this = la fenêtre liste actuelle
                {
                    f.nv_article = true;
                    f.ShowDialog();
                }

                this.Show();
            } else
            {
                return;
            }

        }

        // connexion a la bdd
        public SqlConnection Connexion()
        {
            try
            {
                if (cnx == null)
                    // si la variable cnx est null on fais une nouvelle connexion
                    cnx = new SqlConnection(chaineConnexion);
                if (cnx.State != ConnectionState.Open)
                {
                    // si il n'est pas null et pas ouvert
                    cnx.Close(); // sa ne fais rien si il est fermer mais nécessaire si la connexion est casser
                    cnx.Open(); // ouvre la connexion
                }
            }
            // en cas d'erreur en capture l'erreur sql dans ex
            catch (SqlException ex)
            {
                // on affiche un message popup avec le msg d'erreur
                MessageBox.Show("Connexion impossible à gestionstock :\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // en renvoie la connexion dans la variable cnx
            return cnx;
        }

        // remplie les combo selon les paramètre :
        // combo est le nom de la combo concerné
        // table est la table de la bdd a SELECT    
        // valeur est le nom de la colone qui permet d'avoir le nom de l'id
        // texte est le nom de la colone qu'on affiche dans le comboboc
        // valeurTous est le champ pour definir la valeur pour tous les selectionner pour eviter les problème de type
        public void combo_load(ComboBox combo, string table, string valeur, string texte, object valeurTous)
        {
            // requête SQL générique, avec des alias fixes pour avoir deux colonnes distinctes
            string sql = $"SELECT DISTINCT {valeur} AS valeur, {texte} AS texte FROM {table} ORDER BY {texte}";
            try
            {
                // se connecte à la bdd et prépare la requête
                using (SqlCommand commande = new SqlCommand(sql, Connexion()))
                // exécute la commande
                using (SqlDataReader data_brute = commande.ExecuteReader())
                {
                    // charge les données récupérées
                    DataTable data_charger = new DataTable();
                    data_charger.Load(data_brute);

                    // crée la ligne qui permet de tout sélectionner
                    DataRow tous = data_charger.NewRow();
                    tous["valeur"] = valeurTous;
                    tous["texte"] = "*";
                    // ajoute cette ligne à l'index 0
                    data_charger.Rows.InsertAt(tous, 0);

                    // met toutes les données dans le combobox
                    combo.DisplayMember = "texte";
                    combo.ValueMember = "valeur";
                    combo.DataSource = data_charger;
                    combo.SelectedIndex = 0;
                }
            }
            // en cas d'erreur (SQL ou autre), on affiche un popup avec le message
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur de chargement de {table} :\n" + ex.Message);
            }
        }


        // charge le griddata
        private void grid_load()
        {
            // recupère les infos dans la combobox
            // On evite les erreurs on mettant une valeurs par default selon sont type accepter
            string categorie = C_RCategorie.SelectedValue?.ToString() ?? "*";
            string fabricant = C_RFabricant.SelectedValue?.ToString() ?? "*";
            string depot = C_RDepot.SelectedValue?.ToString() ?? "-1";
            string libelle = C_RLibele.SelectedValue?.ToString() ?? "*";

            // fais la requete sql
            // top 20 pour afficher les 20 première donnée
            // le where rend plus simple pour ajouter les paramètre de filtre mais ne sert a rien vu que 1 est tjrs egale a 1
            string sql =
                "SELECT TOP 20 ref_article AS [Référence], libelle AS [Libellé], " +
                "libelle_categorie AS [Catégorie], nom_entreprise AS [Fabricant], " +
                "libelle_unite AS [Unité] " +
                "FROM V_ARTICLE_DETAIL WHERE 1 = 1 ";

            SqlCommand cmd = new SqlCommand();

            // fais les verification des selection des combobox pour ajouter les filtre a la fin donc dans le where
            if (categorie != "*")
            {
                sql += "AND code_categorie = @cat ";
                cmd.Parameters.AddWithValue("@cat", categorie);
            }
            if (fabricant != "*")
            {
                sql += "AND ref_fabricant = @fab ";
                cmd.Parameters.AddWithValue("@fab", fabricant);
            }
            if (depot != "-1")
            {
                sql += "AND ref_article IN (SELECT ref_article FROM V_ARTICLE_DEPOT WHERE num_depot = @dep) ";
                cmd.Parameters.AddWithValue("@dep", depot);
            }
            if (libelle != "" && libelle != "*")
            {
                sql += "AND libelle LIKE @lib ";
                cmd.Parameters.AddWithValue("@lib", libelle.Replace('*', '%'));
            }

            // ajoute l'ordre croissanrt ou decroissant selon la variable ordre 
            sql += "ORDER BY ref_article " + (C_Decroissant.Checked ? "DESC" : "ASC");

            try
            {
                cmd.CommandText = sql;
                cmd.Connection = Connexion();

                // charge et ajoute a la datagrid les info récupéré de la requete
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                G_Liste.DataSource = dt;
            }
            // en cas d'erreur on recupère l'execption sql
            catch (SqlException ex)
            {
                // affiche une popup avvec un msg d'erreur et de l'execption
                MessageBox.Show("Erreur de chargement des articles :\n" + ex.Message);
            }
        }

        // combobox change
        private void Filtre_Changed(object sender, EventArgs e)
        {
            // verifie si on a deja tout charger pour eviter les requete inutile
            if (load) return;
            // appelle la fonction de chargement du grid vu qu'elle permet aussi de refresh le grid
            grid_load();
        }

        // bouton ajouter un article
        private void B_AddArticle_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (article f = new article(this))   // this = la fenêtre liste actuelle
            {
                f.nv_article = true;
                f.ShowDialog();
            }

            this.Show();
        }

        // bouton de reset
        private void Reset_Click(object sender, EventArgs e)
        {
            C_RCategorie.SelectedValue = "*";
            C_RFabricant.SelectedValue = "*";
            C_RDepot.SelectedValue = -1;
            C_RLibele.SelectedValue = "*";
        }


        // sabonne a l'evenemtn de fermeture du form
        private void liste_FormClosed(object sender, FormClosedEventArgs e)
        {
            cnx?.Close();
        }


        private void G_Liste_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // RowIndex vaut -1 quand on double-clique sur l'en-tête des colonnes
            if (e.RowIndex < 0) return;

            // récupère la ligne de la DataTable liée à la ligne double-cliquée
            if (G_Liste.Rows[e.RowIndex].DataBoundItem is DataRowView ligne)
            {
                // les noms sont les alias de la requête SQL (AS [Référence]...)
                string reference = ligne["Référence"].ToString();
                string libelle = ligne["Libellé"].ToString();

                MessageBox.Show($"Ligne {e.RowIndex} : {reference} - {libelle}");
            }
        }
    }
}
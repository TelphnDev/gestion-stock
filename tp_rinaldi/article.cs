using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tp_rinaldi
{
    public partial class article : Form
    {
        public bool nv_article = false;

        private liste liste;

        // login a la bdd
        private const string chaineConnexion =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=gestionstock;Integrated Security=True";
        public article(liste l)
        {
            InitializeComponent();
            liste = l;
        }

        private void article_Load(object sender, EventArgs e)
        {
            liste.combo_load(C_RReference, "V_ARTICLE_DETAIL", "ref_article", "ref_article", "?");
            liste.combo_load(C_RLibelle, "V_ARTICLE_DETAIL", "libelle", "libelle", "?");

            GridView.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dépôt", DataPropertyName = "depot" });
            GridView.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock", DataPropertyName = "stock" });


            // apparence proche de la maquette
            GridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            GridView.RowHeadersVisible = false;
            GridView.AllowUserToAddRows = false;
            GridView.ReadOnly = true;
            GridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            GridView.BackgroundColor = Color.Gainsboro;
            GridView.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
        }



    }
}

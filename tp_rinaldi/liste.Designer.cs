namespace tp_rinaldi
{
    partial class liste
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.L_RCategorie = new System.Windows.Forms.Label();
            this.L_RFabricant = new System.Windows.Forms.Label();
            this.L_RDepot = new System.Windows.Forms.Label();
            this.L_RLibele = new System.Windows.Forms.Label();
            this.C_RCategorie = new System.Windows.Forms.ComboBox();
            this.C_RFabricant = new System.Windows.Forms.ComboBox();
            this.C_RDepot = new System.Windows.Forms.ComboBox();
            this.C_RLibele = new System.Windows.Forms.ComboBox();
            this.C_Decroissant = new System.Windows.Forms.CheckBox();
            this.B_AddArticle = new System.Windows.Forms.Button();
            this.G_Liste = new System.Windows.Forms.DataGridView();
            this.Reset = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.G_Liste)).BeginInit();
            this.SuspendLayout();
            // 
            // L_RCategorie
            // 
            this.L_RCategorie.AutoSize = true;
            this.L_RCategorie.Location = new System.Drawing.Point(12, 9);
            this.L_RCategorie.Name = "L_RCategorie";
            this.L_RCategorie.Size = new System.Drawing.Size(131, 13);
            this.L_RCategorie.TabIndex = 0;
            this.L_RCategorie.Text = "Recherche par catégorie :";
            // 
            // L_RFabricant
            // 
            this.L_RFabricant.AutoSize = true;
            this.L_RFabricant.Location = new System.Drawing.Point(12, 36);
            this.L_RFabricant.Name = "L_RFabricant";
            this.L_RFabricant.Size = new System.Drawing.Size(128, 13);
            this.L_RFabricant.TabIndex = 1;
            this.L_RFabricant.Text = "Recherche par fabricant :";
            // 
            // L_RDepot
            // 
            this.L_RDepot.AutoSize = true;
            this.L_RDepot.Location = new System.Drawing.Point(12, 71);
            this.L_RDepot.Name = "L_RDepot";
            this.L_RDepot.Size = new System.Drawing.Size(114, 13);
            this.L_RDepot.TabIndex = 2;
            this.L_RDepot.Text = "Recherche par dépôt :";
            // 
            // L_RLibele
            // 
            this.L_RLibele.AutoSize = true;
            this.L_RLibele.Location = new System.Drawing.Point(12, 109);
            this.L_RLibele.Name = "L_RLibele";
            this.L_RLibele.Size = new System.Drawing.Size(111, 13);
            this.L_RLibele.TabIndex = 3;
            this.L_RLibele.Text = "Recherche par libele :";
            // 
            // C_RCategorie
            // 
            this.C_RCategorie.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.C_RCategorie.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_RCategorie.FormattingEnabled = true;
            this.C_RCategorie.Location = new System.Drawing.Point(149, 6);
            this.C_RCategorie.Name = "C_RCategorie";
            this.C_RCategorie.Size = new System.Drawing.Size(353, 21);
            this.C_RCategorie.TabIndex = 4;
            this.C_RCategorie.SelectedValueChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // C_RFabricant
            // 
            this.C_RFabricant.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.C_RFabricant.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_RFabricant.FormattingEnabled = true;
            this.C_RFabricant.Location = new System.Drawing.Point(149, 33);
            this.C_RFabricant.Name = "C_RFabricant";
            this.C_RFabricant.Size = new System.Drawing.Size(353, 21);
            this.C_RFabricant.TabIndex = 5;
            this.C_RFabricant.SelectedValueChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // C_RDepot
            // 
            this.C_RDepot.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.C_RDepot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_RDepot.FormattingEnabled = true;
            this.C_RDepot.Location = new System.Drawing.Point(149, 68);
            this.C_RDepot.Name = "C_RDepot";
            this.C_RDepot.Size = new System.Drawing.Size(353, 21);
            this.C_RDepot.TabIndex = 6;
            this.C_RDepot.SelectedValueChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // C_RLibele
            // 
            this.C_RLibele.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.C_RLibele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_RLibele.FormattingEnabled = true;
            this.C_RLibele.Location = new System.Drawing.Point(149, 106);
            this.C_RLibele.Name = "C_RLibele";
            this.C_RLibele.Size = new System.Drawing.Size(353, 21);
            this.C_RLibele.TabIndex = 7;
            this.C_RLibele.SelectedValueChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // C_Decroissant
            // 
            this.C_Decroissant.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.C_Decroissant.AutoSize = true;
            this.C_Decroissant.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_Decroissant.Location = new System.Drawing.Point(675, 8);
            this.C_Decroissant.Name = "C_Decroissant";
            this.C_Decroissant.Size = new System.Drawing.Size(137, 17);
            this.C_Decroissant.TabIndex = 8;
            this.C_Decroissant.Text = "Classement décroissant";
            this.C_Decroissant.UseVisualStyleBackColor = true;
            this.C_Decroissant.Click += new System.EventHandler(this.Filtre_Changed);
            // 
            // B_AddArticle
            // 
            this.B_AddArticle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.B_AddArticle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.B_AddArticle.Location = new System.Drawing.Point(675, 104);
            this.B_AddArticle.Name = "B_AddArticle";
            this.B_AddArticle.Size = new System.Drawing.Size(137, 23);
            this.B_AddArticle.TabIndex = 9;
            this.B_AddArticle.Text = "Nouvelle article";
            this.B_AddArticle.UseVisualStyleBackColor = true;
            this.B_AddArticle.Click += new System.EventHandler(this.B_AddArticle_Click);
            // 
            // G_Liste
            // 
            this.G_Liste.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.G_Liste.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.G_Liste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.G_Liste.Location = new System.Drawing.Point(15, 133);
            this.G_Liste.Name = "G_Liste";
            this.G_Liste.Size = new System.Drawing.Size(797, 426);
            this.G_Liste.TabIndex = 10;
            this.G_Liste.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.G_Liste_CellDoubleClick);
            // 
            // Reset
            // 
            this.Reset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Reset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Reset.Location = new System.Drawing.Point(535, 104);
            this.Reset.Name = "Reset";
            this.Reset.Size = new System.Drawing.Size(111, 23);
            this.Reset.TabIndex = 11;
            this.Reset.Text = "Reset les filtre";
            this.Reset.UseVisualStyleBackColor = true;
            this.Reset.Click += new System.EventHandler(this.Reset_Click);
            // 
            // liste
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 571);
            this.Controls.Add(this.Reset);
            this.Controls.Add(this.G_Liste);
            this.Controls.Add(this.B_AddArticle);
            this.Controls.Add(this.C_Decroissant);
            this.Controls.Add(this.C_RLibele);
            this.Controls.Add(this.C_RDepot);
            this.Controls.Add(this.C_RFabricant);
            this.Controls.Add(this.C_RCategorie);
            this.Controls.Add(this.L_RLibele);
            this.Controls.Add(this.L_RDepot);
            this.Controls.Add(this.L_RFabricant);
            this.Controls.Add(this.L_RCategorie);
            this.MinimumSize = new System.Drawing.Size(840, 610);
            this.Name = "liste";
            this.Text = "Liste des articles";
            this.Load += new System.EventHandler(this.liste_Load);
            ((System.ComponentModel.ISupportInitialize)(this.G_Liste)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label L_RCategorie;
        private System.Windows.Forms.Label L_RFabricant;
        private System.Windows.Forms.Label L_RDepot;
        private System.Windows.Forms.Label L_RLibele;
        private System.Windows.Forms.ComboBox C_RCategorie;
        private System.Windows.Forms.ComboBox C_RFabricant;
        private System.Windows.Forms.ComboBox C_RDepot;
        private System.Windows.Forms.ComboBox C_RLibele;
        private System.Windows.Forms.CheckBox C_Decroissant;
        private System.Windows.Forms.Button B_AddArticle;
        public System.Windows.Forms.DataGridView G_Liste;
        private System.Windows.Forms.Button Reset;
    }
}


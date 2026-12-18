namespace tp_rinaldi
{
    partial class article
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.C_RLibelle = new System.Windows.Forms.ComboBox();
            this.C_RReference = new System.Windows.Forms.ComboBox();
            this.L_RLibelle = new System.Windows.Forms.Label();
            this.L_RReference = new System.Windows.Forms.Label();
            this.L_TBReference = new System.Windows.Forms.Label();
            this.L_TBLibellle = new System.Windows.Forms.Label();
            this.L_CCategorie = new System.Windows.Forms.Label();
            this.L_CFabricant = new System.Windows.Forms.Label();
            this.L_CUnite = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.TB_Reference = new System.Windows.Forms.TextBox();
            this.TB_libelle = new System.Windows.Forms.TextBox();
            this.btn_libelle = new System.Windows.Forms.Button();
            this.C_Categorie = new System.Windows.Forms.ComboBox();
            this.C_Fabricant = new System.Windows.Forms.ComboBox();
            this.C_Unite = new System.Windows.Forms.ComboBox();
            this.GridView = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GridView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(206)))), ((int)(((byte)(70)))));
            this.panel1.Controls.Add(this.C_RLibelle);
            this.panel1.Controls.Add(this.C_RReference);
            this.panel1.Controls.Add(this.L_RLibelle);
            this.panel1.Controls.Add(this.L_RReference);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(830, 92);
            this.panel1.TabIndex = 0;
            // 
            // C_RLibelle
            // 
            this.C_RLibelle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.C_RLibelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_RLibelle.FormattingEnabled = true;
            this.C_RLibelle.Location = new System.Drawing.Point(150, 55);
            this.C_RLibelle.Name = "C_RLibelle";
            this.C_RLibelle.Size = new System.Drawing.Size(295, 21);
            this.C_RLibelle.TabIndex = 3;
            // 
            // C_RReference
            // 
            this.C_RReference.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.C_RReference.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_RReference.FormattingEnabled = true;
            this.C_RReference.Location = new System.Drawing.Point(150, 13);
            this.C_RReference.Name = "C_RReference";
            this.C_RReference.Size = new System.Drawing.Size(295, 21);
            this.C_RReference.TabIndex = 2;
            // 
            // L_RLibelle
            // 
            this.L_RLibelle.AutoSize = true;
            this.L_RLibelle.Location = new System.Drawing.Point(12, 58);
            this.L_RLibelle.Name = "L_RLibelle";
            this.L_RLibelle.Size = new System.Drawing.Size(113, 13);
            this.L_RLibelle.TabIndex = 1;
            this.L_RLibelle.Text = "Recherche par libellé :";
            // 
            // L_RReference
            // 
            this.L_RReference.AutoSize = true;
            this.L_RReference.Location = new System.Drawing.Point(12, 16);
            this.L_RReference.Name = "L_RReference";
            this.L_RReference.Size = new System.Drawing.Size(132, 13);
            this.L_RReference.TabIndex = 0;
            this.L_RReference.Text = "Recherche par reference :";
            // 
            // L_TBReference
            // 
            this.L_TBReference.AutoSize = true;
            this.L_TBReference.Location = new System.Drawing.Point(12, 123);
            this.L_TBReference.Name = "L_TBReference";
            this.L_TBReference.Size = new System.Drawing.Size(63, 13);
            this.L_TBReference.TabIndex = 1;
            this.L_TBReference.Text = "Référence :";
            // 
            // L_TBLibellle
            // 
            this.L_TBLibellle.AutoSize = true;
            this.L_TBLibellle.Location = new System.Drawing.Point(12, 152);
            this.L_TBLibellle.Name = "L_TBLibellle";
            this.L_TBLibellle.Size = new System.Drawing.Size(43, 13);
            this.L_TBLibellle.TabIndex = 2;
            this.L_TBLibellle.Text = "Libellé :";
            // 
            // L_CCategorie
            // 
            this.L_CCategorie.AutoSize = true;
            this.L_CCategorie.Location = new System.Drawing.Point(12, 190);
            this.L_CCategorie.Name = "L_CCategorie";
            this.L_CCategorie.Size = new System.Drawing.Size(58, 13);
            this.L_CCategorie.TabIndex = 3;
            this.L_CCategorie.Text = "Catégorie :";
            // 
            // L_CFabricant
            // 
            this.L_CFabricant.AutoSize = true;
            this.L_CFabricant.Location = new System.Drawing.Point(12, 222);
            this.L_CFabricant.Name = "L_CFabricant";
            this.L_CFabricant.Size = new System.Drawing.Size(57, 13);
            this.L_CFabricant.TabIndex = 4;
            this.L_CFabricant.Text = "Fabricant :";
            // 
            // L_CUnite
            // 
            this.L_CUnite.AutoSize = true;
            this.L_CUnite.Location = new System.Drawing.Point(12, 262);
            this.L_CUnite.Name = "L_CUnite";
            this.L_CUnite.Size = new System.Drawing.Size(38, 13);
            this.L_CUnite.TabIndex = 5;
            this.L_CUnite.Text = "Unité :";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(15, 354);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(96, 354);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 7;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(200, 354);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 8;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // TB_Reference
            // 
            this.TB_Reference.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TB_Reference.Location = new System.Drawing.Point(81, 120);
            this.TB_Reference.Name = "TB_Reference";
            this.TB_Reference.Size = new System.Drawing.Size(167, 20);
            this.TB_Reference.TabIndex = 9;
            // 
            // TB_libelle
            // 
            this.TB_libelle.Location = new System.Drawing.Point(81, 149);
            this.TB_libelle.Name = "TB_libelle";
            this.TB_libelle.Size = new System.Drawing.Size(216, 20);
            this.TB_libelle.TabIndex = 10;
            // 
            // btn_libelle
            // 
            this.btn_libelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_libelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_libelle.Location = new System.Drawing.Point(254, 123);
            this.btn_libelle.MaximumSize = new System.Drawing.Size(43, 23);
            this.btn_libelle.MinimumSize = new System.Drawing.Size(43, 23);
            this.btn_libelle.Name = "btn_libelle";
            this.btn_libelle.Size = new System.Drawing.Size(43, 23);
            this.btn_libelle.TabIndex = 11;
            this.btn_libelle.Text = "...";
            this.btn_libelle.UseVisualStyleBackColor = true;
            // 
            // C_Categorie
            // 
            this.C_Categorie.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_Categorie.FormattingEnabled = true;
            this.C_Categorie.Location = new System.Drawing.Point(81, 187);
            this.C_Categorie.Name = "C_Categorie";
            this.C_Categorie.Size = new System.Drawing.Size(216, 21);
            this.C_Categorie.TabIndex = 12;
            // 
            // C_Fabricant
            // 
            this.C_Fabricant.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_Fabricant.FormattingEnabled = true;
            this.C_Fabricant.Location = new System.Drawing.Point(81, 219);
            this.C_Fabricant.Name = "C_Fabricant";
            this.C_Fabricant.Size = new System.Drawing.Size(216, 21);
            this.C_Fabricant.TabIndex = 13;
            // 
            // C_Unite
            // 
            this.C_Unite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.C_Unite.FormattingEnabled = true;
            this.C_Unite.Location = new System.Drawing.Point(81, 259);
            this.C_Unite.Name = "C_Unite";
            this.C_Unite.Size = new System.Drawing.Size(216, 21);
            this.C_Unite.TabIndex = 14;
            // 
            // GridView
            // 
            this.GridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridView.Location = new System.Drawing.Point(347, 120);
            this.GridView.Name = "GridView";
            this.GridView.Size = new System.Drawing.Size(465, 439);
            this.GridView.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(96, 459);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "label1";
            // 
            // article
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 571);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GridView);
            this.Controls.Add(this.C_Unite);
            this.Controls.Add(this.C_Fabricant);
            this.Controls.Add(this.C_Categorie);
            this.Controls.Add(this.btn_libelle);
            this.Controls.Add(this.TB_libelle);
            this.Controls.Add(this.TB_Reference);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.L_CUnite);
            this.Controls.Add(this.L_CFabricant);
            this.Controls.Add(this.L_CCategorie);
            this.Controls.Add(this.L_TBLibellle);
            this.Controls.Add(this.L_TBReference);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(840, 610);
            this.Name = "article";
            this.Text = "article";
            this.Load += new System.EventHandler(this.article_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label L_RReference;
        private System.Windows.Forms.Label L_RLibelle;
        private System.Windows.Forms.ComboBox C_RLibelle;
        private System.Windows.Forms.ComboBox C_RReference;
        private System.Windows.Forms.Label L_TBReference;
        private System.Windows.Forms.Label L_TBLibellle;
        private System.Windows.Forms.Label L_CCategorie;
        private System.Windows.Forms.Label L_CFabricant;
        private System.Windows.Forms.Label L_CUnite;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox TB_Reference;
        private System.Windows.Forms.TextBox TB_libelle;
        private System.Windows.Forms.Button btn_libelle;
        private System.Windows.Forms.ComboBox C_Categorie;
        private System.Windows.Forms.ComboBox C_Fabricant;
        private System.Windows.Forms.ComboBox C_Unite;
        private System.Windows.Forms.DataGridView GridView;
        private System.Windows.Forms.Label label1;
    }
}
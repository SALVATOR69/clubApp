namespace GestionActivites.IHM
{
    partial class FrmActivites
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            lblTitre = new Label();
            lblRecherche = new Label();
            txtRecherche = new TextBox();
            dgvActivites = new DataGridView();
            grpSaisie = new GroupBox();
            lblId = new Label();
            txtId = new TextBox();
            lblNomCat = new Label();
            txtNomCat = new TextBox();
            lblDateDeb = new Label();
            dtpDateDeb = new DateTimePicker();
            lblDateFin = new Label();
            dtpDateFin = new DateTimePicker();
            btnNouveau = new Button();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvActivites).BeginInit();
            grpSaisie.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Location = new Point(14, 12);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(248, 32);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Gestion des activités";
            // 
            // lblRecherche
            // 
            lblRecherche.AutoSize = true;
            lblRecherche.Location = new Point(14, 69);
            lblRecherche.Name = "lblRecherche";
            lblRecherche.Size = new Size(177, 20);
            lblRecherche.TabIndex = 1;
            lblRecherche.Text = "Recherche par catégorie :";
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(194, 65);
            txtRecherche.Margin = new Padding(3, 4, 3, 4);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(342, 27);
            txtRecherche.TabIndex = 0;
            txtRecherche.TextChanged += txtRecherche_TextChanged;
            // 
            // dgvActivites
            // 
            dgvActivites.AllowUserToAddRows = false;
            dgvActivites.AllowUserToDeleteRows = false;
            dgvActivites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivites.Location = new Point(14, 113);
            dgvActivites.Margin = new Padding(3, 4, 3, 4);
            dgvActivites.MultiSelect = false;
            dgvActivites.Name = "dgvActivites";
            dgvActivites.ReadOnly = true;
            dgvActivites.RowHeadersWidth = 51;
            dgvActivites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivites.Size = new Size(594, 480);
            dgvActivites.TabIndex = 1;
            dgvActivites.CellClick += dgvActivites_CellClick;
            // 
            // grpSaisie
            // 
            grpSaisie.Controls.Add(lblId);
            grpSaisie.Controls.Add(txtId);
            grpSaisie.Controls.Add(lblNomCat);
            grpSaisie.Controls.Add(txtNomCat);
            grpSaisie.Controls.Add(lblDateDeb);
            grpSaisie.Controls.Add(dtpDateDeb);
            grpSaisie.Controls.Add(lblDateFin);
            grpSaisie.Controls.Add(dtpDateFin);
            grpSaisie.Controls.Add(btnNouveau);
            grpSaisie.Controls.Add(btnAjouter);
            grpSaisie.Controls.Add(btnModifier);
            grpSaisie.Controls.Add(btnSupprimer);
            grpSaisie.Location = new Point(623, 107);
            grpSaisie.Margin = new Padding(3, 4, 3, 4);
            grpSaisie.Name = "grpSaisie";
            grpSaisie.Padding = new Padding(3, 4, 3, 4);
            grpSaisie.Size = new Size(343, 487);
            grpSaisie.TabIndex = 2;
            grpSaisie.TabStop = false;
            grpSaisie.Text = "Activité";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(17, 40);
            lblId.Name = "lblId";
            lblId.Size = new Size(31, 20);
            lblId.TabIndex = 0;
            lblId.Text = "ID :";
            // 
            // txtId
            // 
            txtId.Location = new Point(126, 36);
            txtId.Margin = new Padding(3, 4, 3, 4);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(91, 27);
            txtId.TabIndex = 1;
            txtId.TabStop = false;
            // 
            // lblNomCat
            // 
            lblNomCat.AutoSize = true;
            lblNomCat.Location = new Point(17, 93);
            lblNomCat.Name = "lblNomCat";
            lblNomCat.Size = new Size(81, 20);
            lblNomCat.TabIndex = 2;
            lblNomCat.Text = "Catégorie :";
            // 
            // txtNomCat
            // 
            txtNomCat.Location = new Point(126, 89);
            txtNomCat.Margin = new Padding(3, 4, 3, 4);
            txtNomCat.Name = "txtNomCat";
            txtNomCat.Size = new Size(199, 27);
            txtNomCat.TabIndex = 0;
            // 
            // lblDateDeb
            // 
            lblDateDeb.AutoSize = true;
            lblDateDeb.Location = new Point(17, 147);
            lblDateDeb.Name = "lblDateDeb";
            lblDateDeb.Size = new Size(91, 20);
            lblDateDeb.TabIndex = 3;
            lblDateDeb.Text = "Date début :";
            // 
            // dtpDateDeb
            // 
            dtpDateDeb.Format = DateTimePickerFormat.Short;
            dtpDateDeb.Location = new Point(126, 143);
            dtpDateDeb.Margin = new Padding(3, 4, 3, 4);
            dtpDateDeb.Name = "dtpDateDeb";
            dtpDateDeb.Size = new Size(199, 27);
            dtpDateDeb.TabIndex = 1;
            // 
            // lblDateFin
            // 
            lblDateFin.AutoSize = true;
            lblDateFin.Location = new Point(17, 200);
            lblDateFin.Name = "lblDateFin";
            lblDateFin.Size = new Size(69, 20);
            lblDateFin.TabIndex = 4;
            lblDateFin.Text = "Date fin :";
            // 
            // dtpDateFin
            // 
            dtpDateFin.Format = DateTimePickerFormat.Short;
            dtpDateFin.Location = new Point(126, 196);
            dtpDateFin.Margin = new Padding(3, 4, 3, 4);
            dtpDateFin.Name = "dtpDateFin";
            dtpDateFin.Size = new Size(199, 27);
            dtpDateFin.TabIndex = 2;
            // 
            // btnNouveau
            // 
            btnNouveau.Location = new Point(17, 267);
            btnNouveau.Margin = new Padding(3, 4, 3, 4);
            btnNouveau.Name = "btnNouveau";
            btnNouveau.Size = new Size(149, 47);
            btnNouveau.TabIndex = 3;
            btnNouveau.Text = "Nouveau";
            btnNouveau.Click += btnNouveau_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(177, 267);
            btnAjouter.Margin = new Padding(3, 4, 3, 4);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(149, 47);
            btnAjouter.TabIndex = 4;
            btnAjouter.Text = "Ajouter";
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(17, 333);
            btnModifier.Margin = new Padding(3, 4, 3, 4);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(149, 47);
            btnModifier.TabIndex = 5;
            btnModifier.Text = "Modifier";
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(177, 333);
            btnSupprimer.Margin = new Padding(3, 4, 3, 4);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(149, 47);
            btnSupprimer.TabIndex = 6;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // FrmActivites
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(983, 613);
            Controls.Add(lblTitre);
            Controls.Add(lblRecherche);
            Controls.Add(txtRecherche);
            Controls.Add(dgvActivites);
            Controls.Add(grpSaisie);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmActivites";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des activités";
            Load += FrmActivites_Load;
            ((System.ComponentModel.ISupportInitialize)dgvActivites).EndInit();
            grpSaisie.ResumeLayout(false);
            grpSaisie.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblRecherche;
        private TextBox txtRecherche;
        private DataGridView dgvActivites;
        private GroupBox grpSaisie;
        private Label lblId;
        private TextBox txtId;
        private Label lblNomCat;
        private TextBox txtNomCat;
        private Label lblDateDeb;
        private DateTimePicker dtpDateDeb;
        private Label lblDateFin;
        private DateTimePicker dtpDateFin;
        private Button btnNouveau;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
    }
}

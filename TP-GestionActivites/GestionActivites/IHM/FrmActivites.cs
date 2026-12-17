using GestionActivites.BLL;
using GestionActivites.Entities;

namespace GestionActivites.IHM
{

    public partial class FrmActivites : Form
    {
        private ActiviteBLL bll;

        public FrmActivites()
        {
            InitializeComponent();
        }

        private void FrmActivites_Load(object sender, EventArgs e)
        {
            try
            {
                bll = new ActiviteBLL();   
                ChargerGrille(bll.ObtenirTous());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connexion à la base impossible : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerGrille(List<Activite> liste)
        {
            dgvActivites.DataSource = null;    
            dgvActivites.DataSource = liste;  

            if (dgvActivites.Columns["Id"] != null)
            {
                dgvActivites.Columns["Id"].HeaderText = "ID";
                dgvActivites.Columns["Id"].Width = 60;
            }
            if (dgvActivites.Columns["NomCat"] != null)
            {
                dgvActivites.Columns["NomCat"].HeaderText = "Catégorie d'activité";
                dgvActivites.Columns["NomCat"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dgvActivites.Columns["DateDeb"] != null)
            {
                dgvActivites.Columns["DateDeb"].HeaderText = "Date début";
                dgvActivites.Columns["DateDeb"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvActivites.Columns["DateFin"] != null)
            {
                dgvActivites.Columns["DateFin"].HeaderText = "Date fin";
                dgvActivites.Columns["DateFin"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void Rafraichir()
        {
            if (txtRecherche.Text.Trim() == "")
                ChargerGrille(bll.ObtenirTous());
            else
                ChargerGrille(bll.Rechercher(txtRecherche.Text));
        }

        private void Vider()
        {
            txtId.Clear();
            txtNomCat.Clear();
            dtpDateDeb.Value = DateTime.Today;
            dtpDateFin.Value = DateTime.Today;
            txtNomCat.Focus();
        }

        private bool ConnexionOk()
        {
            if (bll == null)
            {
                MessageBox.Show("Pas de connexion à la base de données.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void dgvActivites_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvActivites.CurrentRow == null) return;
            int index = dgvActivites.CurrentRow.Index;
            txtId.Text = dgvActivites.Rows[index].Cells[0].Value.ToString();
            txtNomCat.Text = dgvActivites.Rows[index].Cells[1].Value.ToString();
            dtpDateDeb.Value = DateTime.Parse(dgvActivites.Rows[index].Cells[2].Value.ToString());
            dtpDateFin.Value = DateTime.Parse(dgvActivites.Rows[index].Cells[3].Value.ToString());
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            Vider();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ConnexionOk()) return;
            try
            {
                Activite a = new Activite(0, txtNomCat.Text,
                    dtpDateDeb.Value.Date, dtpDateFin.Value.Date);
                if (bll.Ajouter(a))
                {
                    Rafraichir();
                    Vider();
                    MessageBox.Show("Activité ajoutée avec succès.", "Ajout",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (!ConnexionOk()) return;
            if (txtId.Text == "")
            {
                MessageBox.Show("Sélectionnez d'abord une activité dans la liste.");
                return;
            }
            try
            {
                Activite a = new Activite(Convert.ToInt32(txtId.Text), txtNomCat.Text,
                    dtpDateDeb.Value.Date, dtpDateFin.Value.Date);
                if (bll.Modifier(a))
                {
                    Rafraichir();
                    MessageBox.Show("Activité modifiée avec succès.", "Modification",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Aucune activité n'a été modifiée.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (!ConnexionOk()) return;
            if (txtId.Text == "")
            {
                MessageBox.Show("Sélectionnez d'abord une activité dans la liste.");
                return;
            }
            // confirmation
            DialogResult r = MessageBox.Show("Voulez-vous supprimer l'activité « " +
                txtNomCat.Text + " » ?", "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (r == DialogResult.No) return;
            try
            {
                if (bll.Supprimer(Convert.ToInt32(txtId.Text)))
                {
                    Rafraichir();
                    Vider();
                    MessageBox.Show("Activité supprimée.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            if (bll == null) return;
            try
            {
                Rafraichir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

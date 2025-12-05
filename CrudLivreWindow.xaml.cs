using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace BibliothequeWPF
{
    public partial class CrudLivreWindow : Window
    {
        private string connectionString;

        public CrudLivreWindow(string connStr)
        {
            InitializeComponent();
            connectionString = connStr;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAuteurs();
            LoadLivres();
        }

        private void LoadAuteurs()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM auteurs", conn))
            {
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            cbAuteur.ItemsSource = dt.DefaultView;
            cbAuteur.DisplayMemberPath = "nom";
            cbAuteur.SelectedValuePath = "id";
        }

        private void LoadLivres()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT l.id, l.titre, a.nom AS auteur, l.nb_pages, l.prix
                FROM livres l
                INNER JOIN auteurs a ON l.id_auteur = a.id";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            dgLivres.ItemsSource = dt.DefaultView;
        }

        private void dgLivres_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgLivres.SelectedItem == null) return;
            DataRowView row = (DataRowView)dgLivres.SelectedItem;
            txtTitre.Text = row["titre"].ToString();
            txtPages.Text = row["nb_pages"].ToString();
            txtPrix.Text = row["prix"].ToString();
            cbAuteur.Text = row["auteur"].ToString();
        }

        private bool ValidateInputs(out int nbPages, out double prix)
        {
            nbPages = 0;
            prix = 0;
            if (string.IsNullOrWhiteSpace(txtTitre.Text) || cbAuteur.SelectedValue == null || string.IsNullOrWhiteSpace(txtPages.Text) || string.IsNullOrWhiteSpace(txtPrix.Text))
            {
                MessageBox.Show("Tous les champs sont obligatoires !");
                return false;
            }
            if (!int.TryParse(txtPages.Text, out nbPages))
            {
                MessageBox.Show("Le nombre de pages doit être un entier !");
                return false;
            }
            if (!double.TryParse(txtPrix.Text, out prix))
            {
                MessageBox.Show("Le prix doit être un nombre !");
                return false;
            }
            return true;
        }

        private bool IsTitreUnique(string titre, int? id = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM livres WHERE titre=@titre" + (id.HasValue ? " AND id<>@id" : ""), conn))
            {
                cmd.Parameters.AddWithValue("@titre", titre);
                if (id.HasValue) cmd.Parameters.AddWithValue("@id", id.Value);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count == 0;
            }
        }

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs(out int nbPages, out double prix)) return;
            if (!IsTitreUnique(txtTitre.Text))
            {
                MessageBox.Show("Le titre doit être unique !");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO livres(titre, id_auteur, nb_pages, prix) VALUES(@titre, @id_auteur, @nb_pages, @prix)", conn))
            {
                cmd.Parameters.AddWithValue("@titre", txtTitre.Text);
                cmd.Parameters.AddWithValue("@id_auteur", cbAuteur.SelectedValue);
                cmd.Parameters.AddWithValue("@nb_pages", nbPages);
                cmd.Parameters.AddWithValue("@prix", prix);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadLivres();
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (dgLivres.SelectedItem == null) return;
            if (!ValidateInputs(out int nbPages, out double prix)) return;

            DataRowView row = (DataRowView)dgLivres.SelectedItem;
            int id = (int)row["id"];
            if (!IsTitreUnique(txtTitre.Text, id))
            {
                MessageBox.Show("Le titre doit être unique !");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE livres SET titre=@titre, id_auteur=@id_auteur, nb_pages=@nb_pages, prix=@prix WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@titre", txtTitre.Text);
                cmd.Parameters.AddWithValue("@id_auteur", cbAuteur.SelectedValue);
                cmd.Parameters.AddWithValue("@nb_pages", nbPages);
                cmd.Parameters.AddWithValue("@prix", prix);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadLivres();
        }

        private void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (dgLivres.SelectedItem == null) return;
            if (MessageBox.Show("Voulez-vous vraiment supprimer ce livre ?", "Confirmer", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            DataRowView row = (DataRowView)dgLivres.SelectedItem;
            int id = (int)row["id"];
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM livres WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadLivres();
        }
    }
}

using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace BibliothequeWPF
{
    public partial class CrudAuteurWindow : Window
    {
        private string connectionString;
        public CrudAuteurWindow(string connStr)
        {
            InitializeComponent();
            connectionString = connStr;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAuteurs();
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
            dgAuteurs.ItemsSource = dt.DefaultView;
        }

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text)) return;
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO auteurs(nom) VALUES(@nom)", conn))
            {
                cmd.Parameters.AddWithValue("@nom", txtNom.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadAuteurs();
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (dgAuteurs.SelectedItem == null || string.IsNullOrWhiteSpace(txtNom.Text)) return;
            DataRowView row = (DataRowView)dgAuteurs.SelectedItem;
            int id = (int)row["id"];
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE auteurs SET nom=@nom WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@nom", txtNom.Text);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadAuteurs();
        }

        private void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (dgAuteurs.SelectedItem == null) return;
            if (MessageBox.Show("Voulez-vous vraiment supprimer cet auteur ?", "Confirmer", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            DataRowView row = (DataRowView)dgAuteurs.SelectedItem;
            int id = (int)row["id"];
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM auteurs WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadAuteurs();
        }
    }
}

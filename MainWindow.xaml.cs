using System;
using System.Data;
using System.Data.SqlClient; // Changed from System.Data.SqlClient
using System.Linq;
using System.Windows;

namespace BibliothequeWPF
{
    public partial class MainWindow : Window
    {
        string connectionString = @"Server=localhost\SQLEXPRESS;Database=LibraryDB;Trusted_Connection=True;";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAuteurs();
            LoadLivres();
        }

        private void LoadAuteurs()
        {
            DataTable dt = new DataTable();
            using (var conn = new SqlConnection(connectionString)) // IDE0090: simplified 'new' expression
            using (var cmd = new SqlCommand("SELECT * FROM auteurs", conn)) // IDE0090: simplified 'new' expression
            {
                conn.Open();
                using (var adapter = new SqlDataAdapter(cmd)) // IDE0090: simplified 'new' expression
                {
                    adapter.Fill(dt);
                }
            }
            cbAuteur.ItemsSource = dt.DefaultView;
            cbAuteur.DisplayMemberPath = "nom";
            cbAuteur.SelectedValuePath = "id";
        }

        private void LoadLivres()
        {
            dgLivres.ItemsSource = GetLivres().DefaultView;
            UpdateStats();
        }

        private DataTable GetLivres()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT l.id, l.titre, a.nom AS auteur, l.nb_pages, l.prix
                FROM livres l
                INNER JOIN auteurs a ON l.id_auteur = a.id";
            using (var conn = new SqlConnection(connectionString)) // IDE0090: simplified 'new' expression
            using (var cmd = new SqlCommand(query, conn)) // IDE0090: simplified 'new' expression
            {
                conn.Open();
                using (var adapter = new SqlDataAdapter(cmd)) // IDE0090: simplified 'new' expression
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        private void btnFiltrerTitre_Click(object sender, RoutedEventArgs e)
        {
            string titre = txtTitre.Text;
            DataTable dt = GetLivres();
            if (!string.IsNullOrEmpty(titre))
            {
                var filtered = dt.AsEnumerable()
                    .Where(r => r.Field<string>("titre").Contains(titre, StringComparison.OrdinalIgnoreCase));
                dt = filtered.Any() ? filtered.CopyToDataTable() : dt.Clone();
            }
            dgLivres.ItemsSource = dt.DefaultView;
            UpdateStats();
        }

        private void btnFiltrerAuteur_Click(object sender, RoutedEventArgs e)
        {
            if (cbAuteur.SelectedValue == null) return;
            string nomAuteur = cbAuteur.Text;
            DataTable dt = GetLivres();
            var filtered = dt.AsEnumerable()
                .Where(r => r.Field<string>("auteur") == nomAuteur);
            dt = filtered.Any() ? filtered.CopyToDataTable() : dt.Clone();
            dgLivres.ItemsSource = dt.DefaultView;
            UpdateStats();
        }

        private void UpdateStats()
        {
            if (dgLivres.ItemsSource is DataView dv)
            {
                DataTable dt = dv.ToTable();
                lblTotalLivres.Content = dt.Rows.Count;
                lblMoyennePrix.Content = dt.Rows.Count > 0 ? dt.AsEnumerable().Average(r => Convert.ToDouble(r["prix"])).ToString("0.00") : "0.00";
            }
        }

        private void btnCrudAuteurs_Click(object sender, RoutedEventArgs e)
        {
            CrudAuteurWindow w = new CrudAuteurWindow(connectionString);
            w.ShowDialog();
            LoadAuteurs();
            LoadLivres();
        }

        private void btnCrudLivres_Click(object sender, RoutedEventArgs e)
        {
            CrudLivreWindow w = new CrudLivreWindow(connectionString);
            w.ShowDialog();
            LoadLivres();
        }
    }
}

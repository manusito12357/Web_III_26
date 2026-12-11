using MongoDB.Driver;
using logueoMongoDB.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace logueoMongoDB
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        IMongoCollection<Usuario> usuarioDB;
        public MainWindow()
        {
            InitializeComponent();
            //un cliente para la conexion
            var client = new MongoClient("mongodb://localhost:27017");
            //el nombre de la base de datos 
            var database = client.GetDatabase("logueo");
            //la coleccion y que se acople al modelo de la clase usuario
            usuarioDB = database.GetCollection<Usuario>("usuario");
        }
        
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnLogin_click(object sender, RoutedEventArgs e)
        {
            if (UsernameTextBox.Text == "" || PasswordBox.Password == "")
            {
                MessageBox.Show("Llena todos los campos");
                return;
            }

            var usuario = usuarioDB.Find(u => u.Username == UsernameTextBox.Text && u.Password == PasswordBox.Password).FirstOrDefault();

            if (usuario == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
            else
            {
                principal p = new principal();
                p.Show();
                this.Close();
            }
        }
    }
}

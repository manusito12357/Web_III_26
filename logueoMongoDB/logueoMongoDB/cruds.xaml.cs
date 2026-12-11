using logueoMongoDB.Model;
using MongoDB.Driver;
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
    /// Lógica de interacción para cruds.xaml
    /// </summary>
    public partial class cruds : UserControl
    {
        IMongoCollection<Usuario> usuarioDB;

        public cruds()
        {
            InitializeComponent();
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("logueo");
            usuarioDB = database.GetCollection<Usuario>("usuario");
            Mostrar();

        }
        private void Mostrar()
        {
            dgDatos.ItemsSource = usuarioDB.Find(u => true).ToList();
        }
        private void Limpiar()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtEmail.Text = "";
            txtUsuario.Text = "";
            psbPassword.Password = "";
        }


        private void ButtonAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (txtNombre.Text == "" || txtEmail.Text == "" || txtUsuario.Text == "" || psbPassword.Password == "")
            {
                MessageBox.Show("Llena todos los campos");
                return;
            }

            Usuario u = new Usuario();
            u.Nombre = txtNombre.Text;
            u.Email = txtEmail.Text;
            u.Username = txtUsuario.Text;
            u.Password = psbPassword.Password;

            usuarioDB.InsertOne(u);
            Mostrar();
            Limpiar();
        }

        private void ButtonActualizar_Click(object sender, RoutedEventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Selecciona un usuario de la tabla");
                return;
            }

            Usuario u = new Usuario();
            u.Id = txtId.Text;
            u.Nombre = txtNombre.Text;
            u.Email = txtEmail.Text;
            u.Username = txtUsuario.Text;
            u.Password = psbPassword.Password;

            usuarioDB.ReplaceOne(x => x.Id == txtId.Text, u);
            Mostrar();
            Limpiar();
        }

        private void ButtonEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Selecciona un usuario de la tabla");
                return;
            }

            usuarioDB.DeleteOne(x => x.Id == txtId.Text);
            Mostrar();
            Limpiar();
        }

        private void ButtonLimpiar_Click(object sender, RoutedEventArgs e)
        {
            Limpiar();
        }

        private void dgDatos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Usuario u = dgDatos.SelectedItem as Usuario;
            if (u != null)
            {
                txtId.Text = u.Id;
                txtNombre.Text = u.Nombre;
                txtEmail.Text = u.Email;
                txtUsuario.Text = u.Username;
                psbPassword.Password = u.Password;
            }

        }
    }
}

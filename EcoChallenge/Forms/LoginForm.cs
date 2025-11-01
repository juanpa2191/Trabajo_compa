using System;
using System.Windows.Forms;
using EcoChallenge.Repositories;

namespace EcoChallenge.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IUserRepository userRepository;

        public LoginForm()
        {
            InitializeComponent();
            userRepository = new UserRepository();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Validaciones básicas
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Por favor ingrese un nombre de usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor ingrese una contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Validar credenciales contra la base de datos
                if (userRepository.ValidateCredentials(username, password))
                {
                    MessageBox.Show("Inicio de sesión exitoso.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Navegar al formulario principal
                    MainForm mainForm = new MainForm(userRepository.GetByUsername(username));
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Credenciales incorrectas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }
    }
}
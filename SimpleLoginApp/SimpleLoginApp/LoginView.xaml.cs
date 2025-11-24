using System.Windows;
using System.Windows.Controls;

namespace SimpleLoginApp
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
            txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;
            if (username == "student" && password == "pass123")
            {
                MessageBox.Show("Добро пожаловать, " + username + "!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Неверные данные","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
                ClearFields();
            }
        }
        private void ClearFields()
        {
            txtUsername.Text = string.Empty;
            txtPassword.Password = string.Empty;
            txtUsername.Focus();
        }
    }
}

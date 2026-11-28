using LabWork11.Context;
using System.Windows;

namespace LabWork11
{
    /// <summary>
    /// Логика взаимодействия для DBWindow.xaml
    /// </summary>
    public partial class DBWindow : Window
    {
        public Mydb1Context Mydb1 { get; set; } = new();
        public DBWindow()
        {
            InitializeComponent();
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            if (!LoginTextBox.Text.Equals(null) && !PasswordTextBox.Text.Equals(null))
            {
                User user = Mydb1.Users.FirstOrDefault(u => u.Login.Equals(LoginTextBox.Text) && u.Password.Equals(PasswordTextBox.Text));
                if (user is not null)
                {
                    MessageBox.Show("Вы вошли");
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
        }
    }
}

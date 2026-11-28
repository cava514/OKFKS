using System.Security.Principal;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LabWork11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public WindowsIdentity WindowsIdentity { get; set; } = WindowsIdentity.GetCurrent();
        public WindowsPrincipal WindowsPrincipal { get; set; }
        public MainWindow()
        {
            InitializeComponent();

            WindowsPrincipal = new WindowsPrincipal(WindowsIdentity);

            IEnumerable<string> groups = WindowsIdentity.Groups.Select(x => x.Translate(typeof(NTAccount)).Value);

            NameUserLabel.Content = Environment.UserName;
            NameDomainLabel.Content = groups.Where(d => d.Equals(WindowsPrincipal.IsInRole("PC-KLASS\\Student")));
            NameComputerLabel.Content = WindowsIdentity.Name;
        }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow();
            if (WindowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
            {
                adminWindow.Show();
            }
            else
            {
                MessageBox.Show("Недостаточно прав");
            }
        }

        private void VoenkomButton_Click(object sender, RoutedEventArgs e)
        {
            VoenkomWindow vo = new VoenkomWindow();
            if (WindowsPrincipal.IsInRole("PC-KLASS\\Student"))
            {
                vo.Show();
            }
            else
            {
                MessageBox.Show("Недостаточно прав");
            }
        }

        private void StudentButton_Click(object sender, RoutedEventArgs e)
        {
            StudentWindow studentWindow = new StudentWindow();
            if (WindowsPrincipal.IsInRole("PC-KLASS\\Student"))
            {
                studentWindow.Show();
            }
            else
            {
                MessageBox.Show("Недостаточно прав");
            }
        }

        private void BdButton_Click(object sender, RoutedEventArgs e)
        {
            DBWindow dbWindow = new DBWindow();
            dbWindow.Show();
        }
    }
}
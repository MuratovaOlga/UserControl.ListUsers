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
using WpfApp13.Data;

namespace WpfApp13.View
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : UserControl
    {
        private MainWindow mainWindow;
        public Authorization(MainWindow main)
        {
            mainWindow = main;
            InitializeComponent();
        }

        private void AuthClick(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(LoginBox.Text) && !string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                var user = UserContex.Users.FirstOrDefault(p=> p.Login == LoginBox.Text && p.Password == PasswordBox.Password);

                if (user != null)
                {
                    UserContex.CurrentUser = user;
                    mainWindow.AuthControl.Content = new NavigationControl(user);
                }
                else
                    MessageBox.Show("Пользователь не найден!");

            }
            else
                MessageBox.Show("Не все поля заполнены!");
        }
    }
}

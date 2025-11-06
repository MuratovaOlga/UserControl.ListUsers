using System.Windows;
using System.Windows.Controls;
using WpfApp13.Data;

namespace WpfApp13.View
{
    /// <summary>
    /// Логика взаимодействия для ListUsers.xaml
    /// </summary>
    public partial class ListUsers : UserControl
    {
        public ListUsers(User _currentUser)
        {
            InitializeComponent();
            var list = new List<User>(UserContex.Users);
            if(UserContex.CurrentUser != null)
            {
                list.Remove(UserContex.CurrentUser);
            }
            listUsers.ItemsSource = list;
        }

        private void AddFiend(object sender, RoutedEventArgs e)
        {
            User user = (sender as Button).DataContext as User;
            if(user != null 
                && UserContex.CurrentUser.Friend.Contains(user) != true 
                && UserContex.CurrentUser.BlackList.Contains(user) != true)
            {
                UserContex.CurrentUser.Friend.Add(user);
            }
            else{
                MessageBox.Show("Не возможно");
            }

        }

        private void AddBlackList(object sender, RoutedEventArgs e)
        {
            User user = (sender as Button).DataContext as User;

            if (user != null
               && UserContex.CurrentUser.BlackList.Contains(user) != true)
            {
                if(UserContex.CurrentUser.Friend.Contains(user) == true)
                {
                    UserContex.CurrentUser.Friend.Remove(user);
                }
                UserContex.CurrentUser.BlackList.Add(user);
            }
            else
            {
                MessageBox.Show("Не возможно");
            }
        }
    }
}

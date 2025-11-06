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
    /// Логика взаимодействия для NavigationControl.xaml
    /// </summary>
    public partial class NavigationControl : UserControl
    {
        private User currentUser;
        public NavigationControl(User _currentUser)
        {
            InitializeComponent();
            currentUser = _currentUser;
        }

        private void OpenList(object sender, RoutedEventArgs e)
        {
            string content = (sender as Button).Content.ToString();

            switch (content)
            {
                case "Пользователи":
                    ListControl.Content = new ListUsers(currentUser);
                    break;
                case "Друзья":
                    ListControl.Content = new FrendsList();
                    break;
                case "Черный список":
                    ListControl.Content = new BlackLists();
                    break;
            }

        }
    }
}

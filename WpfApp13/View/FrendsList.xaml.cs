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
    /// Логика взаимодействия для FrendsList.xaml
    /// </summary>
    public partial class FrendsList : UserControl
    {
        public FrendsList()
        {
            InitializeComponent();
            friendList.ItemsSource = UserContex.CurrentUser.Friend;
        }
    }
}

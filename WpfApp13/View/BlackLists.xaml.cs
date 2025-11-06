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
    /// Логика взаимодействия для BlackLists.xaml
    /// </summary>
    public partial class BlackLists : UserControl
    {
        public BlackLists()
        {
            InitializeComponent();
            blackList.ItemsSource = UserContex.CurrentUser.BlackList;
        }
    }
}

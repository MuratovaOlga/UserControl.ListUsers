using System.Windows;
using WpfApp13.View;

namespace WpfApp13
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AuthControl.Content = new Authorization(this);
        }
    }
}
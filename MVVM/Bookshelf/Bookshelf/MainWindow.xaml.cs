using System.Windows;

namespace Bookshelf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            this.DataContext = new BookshelfViewModel();
        }
    }
}
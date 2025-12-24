using LeastSquares.ViewModels;
using LeastSquares.ViewModels;
using System.Windows;

namespace LeastSquares
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}

using System.Windows;
using MvvmExpressionCalculator.ViewModels;

namespace MvvmExpressionCalculator.Views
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
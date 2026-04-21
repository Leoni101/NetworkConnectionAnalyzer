using NetworkConnectionAnalyzer.ViewModels;
using System.Windows;

namespace NetworkConnectionAnalyzer;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
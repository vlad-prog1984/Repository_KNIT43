using System.Windows;
using FantasyArena.Wpf.ViewModels;

namespace FantasyArena.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}

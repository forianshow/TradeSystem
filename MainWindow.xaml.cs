using System.Windows;
using TradeSystem.ViewModels;

namespace TradeSystem;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}

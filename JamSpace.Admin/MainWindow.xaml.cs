using System.Windows;
using JamSpace.Admin.ViewModels;

namespace JamSpace.Admin;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
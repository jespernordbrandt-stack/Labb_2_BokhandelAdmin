using BokhandelAdmin.ViewModels;
using System.Windows;

namespace BokhandelAdmin;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainViewModel();
    }
}
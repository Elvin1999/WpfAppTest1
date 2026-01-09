using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
       
    }

    private void Button_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
       
        MessageBox.Show("Salam sen buttona click eledin");
    }

    private void lbl1_MouseEnter(object sender, MouseEventArgs e)
    {
        this.lbl1.FontSize = 60;
    }

    private void lbl1_MouseLeave(object sender, MouseEventArgs e)
    {
        this.lbl1.FontSize = 30;
    }
}
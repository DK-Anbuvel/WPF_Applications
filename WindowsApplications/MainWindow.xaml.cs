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

namespace WindowsApplications
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void applybtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Description text: {this.descriptiontxt.Text}");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.a.IsChecked = this.b.IsChecked =
            this.c.IsChecked = this.d.IsChecked =
            this.e.IsChecked = this.f.IsChecked =
            this.g.IsChecked = this.h.IsChecked =
            this.i.IsChecked = this.i.IsChecked =
            this.j.IsChecked = this.j.IsChecked = false;
        }
        private void checkbox_checked(object sender,RoutedEventArgs e)
        {
            this.parttxt.Text += ((CheckBox)sender).Content;
        }

        private void PaintCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.PaintCombo == null) return;
            var combo = (ComboBox)sender;
            var comboItem = combo.SelectedItem as ComboBoxItem;

            this.parttxt.Text = (string)comboItem.Content; 
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PaintCombo_SelectionChanged(this.PaintCombo, null);
        }
    }
}
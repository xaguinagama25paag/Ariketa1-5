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

namespace Ariketa1_5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
    
        public MainWindow()
        {
            InitializeComponent();
            counter.Text = "";
        }

        private void Change(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Tag)
            {
                case "0":
                    textua.FontFamily = new FontFamily("Comic Sans MS");
                    break;
                case "1":
                    textua.FontWeight = FontWeights.Bold;
                    break;
                case "2":
                    textua.TextDecorations = TextDecorations.Strikethrough;
                    break;
                case "3":
                    textua.FontSize = textua.FontSize+1;
                    break;
                case "4":
                    textua.FontFamily = new FontFamily("Courier");
                    break;
                case "5":
                    textua.FontStyle = FontStyles.Italic;
                    break;
                case "6":
                    textua.TextDecorations = TextDecorations.Underline;
                    break;
                case "7":
                    textua.FontSize = textua.FontSize - 1;
                    break;
            }
        }
        private void Select(object sender, RoutedEventArgs e)
        {
            counter.Text = "Textua " + textukaxa.Text.Length + " karaktereak ditu eta aukeratu den textua: "+textukaxa.SelectedText;
        }
        private void Sal(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
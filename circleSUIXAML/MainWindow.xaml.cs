using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace circleSUIXAML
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            List<Ellipse> ellipses = new List<Ellipse>();


            for (int i = 0; i < 1; i++)
            {
                random = new Random();

                ellipses.Add(new Ellipse());
                ellipses[i].Width = random.Next(20, 100);
                ellipses[i].Height = ellipses[i].Width;
                ellipses[i].Fill = new SolidColorBrush(Color.FromRgb((byte)random.Next(0, 256), (byte)random.Next(0, 256), (byte)random.Next(0, 256)));
                ellipses[i].Stroke = Brushes.Black;
                ellipses[i].StrokeThickness = 2;
                ellipses[i].Visibility = Visibility.Visible;
                ellipses[i].Opacity = 25.05;

                Canvas.SetLeft(ellipses[i], random.Next(0, 800)+random.Next(10,50));
                Canvas.SetTop(ellipses[i], random.Next(0, 600));
                this.gridmain.Children.Add(ellipses[i]);

                Canvas.SetLeft(ellipses[i], random.Next(0, 800) + random.Next(10, 50)*i);
                Canvas.SetTop(ellipses[i], random.Next(0, 600));
            }

        }
    }
}

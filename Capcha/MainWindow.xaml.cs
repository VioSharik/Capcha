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

namespace Capcha
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
        
    {
        private Image firstButton;
        public MainWindow()
        {
            InitializeComponent();
            LoadPuzzle();
        }

        private void LoadPuzzle()
        {
            var rnd = new Random();
            var pices = Enumerable.Range(1, 4).OrderBy(x => rnd.Next()).ToList();
            pices.ForEach(x =>
            {
                var img = new Image
                {
                    Source = new BitmapImage(new Uri($"Images/{x}.png", UriKind.Relative)),
                    Tag = x,
                    Stretch = Stretch.Fill
                };
                img.MouseLeftButtonUp += Pices_Click;
                PuzzleGrid.Children.Add(img);
            });
        }
        
        private void Pices_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Image clicked)
            {
                if (firstButton == null)
                {
                    firstButton = clicked;
                    firstButton.Opacity = 0.5;
                    return;
                }
                if (clicked != firstButton)
                {
                    (firstButton.Source, clicked.Source) = (clicked.Source, firstButton.Source);
                    (firstButton.Tag, clicked.Tag) = (clicked.Tag, firstButton.Tag);
                }
                firstButton.Opacity = 1;
                firstButton = null;
                CheckPuzzle();
            }
        }
        private void CheckPuzzle()
        {
            if (PuzzleGrid.Children.OfType<Image>()
                .Select((img, i) => i + 1 == (int)img.Tag)
                .All(x => x))
            {
                MessageBox.Show("Капча решена!");
            }
            
        }
    }
}

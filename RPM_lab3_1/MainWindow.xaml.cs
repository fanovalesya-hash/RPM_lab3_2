using RPM_lab3_2.Fabric;
using RPM_lab3_2.Figure;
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

namespace RPM_lab3_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DrawFigures();
        }


        private void cmbColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                DrawFigures();
            }
        }

        private void DrawFigures()
        {
            if (cmbColor.SelectedItem is not ComboBoxItem selectedItem)
                return;

            string colorName = selectedItem.Content?.ToString() ?? "";

            IFigureFactory factory = colorName switch
            {
                "Красный" => new RedFigureFactory(),
                "Синий" => new BlueFigureFactory(),
                "Зелёный" => new GreenFigureFactory(),
                _ => null!
            };

            if (factory == null) return;

            spShapes.Children.Clear();
            
            spShapes.Children.Add(factory.CreateCircle().CreateUIElement());
            spShapes.Children.Add(factory.CreateSquare().CreateUIElement());
            spShapes.Children.Add(factory.CreateTriangle().CreateUIElement());
            
        }

    }
}
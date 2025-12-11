using System.Windows;
using System.Windows.Media;

namespace rgb
{
    public partial class MainWindow : Window
    {
        private byte rZapis = 255, gZapis = 255, bZapis = 255;

        public MainWindow()
        {
            InitializeComponent();

            suwakR.ValueChanged += Suwak_Zmiana;
            suwakG.ValueChanged += Suwak_Zmiana;
            suwakB.ValueChanged += Suwak_Zmiana;

            przycisk.Click += Pobierz_Click;

            suwakR.Value = 255;
            suwakG.Value = 255;
            suwakB.Value = 255;

            Aktualizuj();
        }

        private void Suwak_Zmiana(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            etykietaR.Text = ((int)suwakR.Value).ToString();
            etykietaG.Text = ((int)suwakG.Value).ToString();
            etykietaB.Text = ((int)suwakB.Value).ToString();

            Aktualizuj();
        }

        private void Aktualizuj()
        {
            duzyProstokat.Background = new SolidColorBrush(Color.FromRgb(
                (byte)suwakR.Value,
                (byte)suwakG.Value,
                (byte)suwakB.Value
            ));
        }

        private void Pobierz_Click(object sender, RoutedEventArgs e)
        {
            rZapis = (byte)suwakR.Value;
            gZapis = (byte)suwakG.Value;
            bZapis = (byte)suwakB.Value;

            malyProstokat.Background = new SolidColorBrush(Color.FromRgb(
                rZapis, gZapis, bZapis
            ));

            tekst.Text = $"{rZapis}, {gZapis}, {bZapis}";
        }
    }
}

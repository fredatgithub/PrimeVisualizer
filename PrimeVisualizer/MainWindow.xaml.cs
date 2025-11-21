using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PrimeVisualizer
{
  public partial class MainWindow: Window
  {
    private double _zoom = 1.0;
    private const double ZoomStep = 0.1;

    public MainWindow()
    {
      InitializeComponent();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
      if (!int.TryParse(MinBox.Text, out int min) ||
          !int.TryParse(MaxBox.Text, out int max) ||
          max <= min)
      {
        MessageBox.Show("Invalid Min/Max values");
        return;
      }

      DrawPrimes(min, max);
    }

    private void DrawPrimes(int min, int max)
    {
      DrawArea.Children.Clear();

      int count = max - min + 1;
      int cols = (int)Math.Sqrt(count);
      int rows = (int)Math.Ceiling(count / (double)cols);

      double cellSize = 6;

      bool[] primes = Sieve(max);

      int index = 0;

      for (int y = 0; y < rows; y++)
      {
        for (int x = 0; x < cols; x++)
        {
          int n = min + index;
          if (n > max) return;

          bool isPrime = primes[n];

          Ellipse dot = new Ellipse()
          {
            Width = 5,
            Height = 5,
            Fill = isPrime ? Brushes.DarkGreen : Brushes.White
          };

          Canvas.SetLeft(dot, x * cellSize);
          Canvas.SetTop(dot, y * cellSize);

          DrawArea.Children.Add(dot);

          index++;
        }
      }
    }

    private bool[] Sieve(int limit)
    {
      bool[] prime = Enumerable.Repeat(true, limit + 1).ToArray();
      prime[0] = prime[1] = false;

      for (int i = 2; i * i <= limit; i++)
        if (prime[i])
          for (int j = i * i; j <= limit; j += i)
            prime[j] = false;

      return prime;
    }

    private void Window_MouseWheel(object sender, MouseWheelEventArgs e)
    {
      if (e.Delta > 0)
        _zoom += ZoomStep;
      else
        _zoom = Math.Max(0.1, _zoom - ZoomStep);

      ZoomTransform.ScaleX = _zoom;
      ZoomTransform.ScaleY = _zoom;
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
      ExportCanvasToPng(DrawArea);
    }

    private void ExportCanvasToPng(Canvas canvas)
    {
      // Désactiver temporairement le zoom
      double oldScaleX = ZoomTransform.ScaleX;
      double oldScaleY = ZoomTransform.ScaleY;
      ZoomTransform.ScaleX = 1;
      ZoomTransform.ScaleY = 1;

      // Calcul correct de la taille du canvas
      canvas.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
      canvas.Arrange(new Rect(canvas.DesiredSize));
      canvas.UpdateLayout();

      int width = (int)canvas.ActualWidth;
      int height = (int)canvas.ActualHeight;

      // Vérifier la taille
      if (width <= 0 || height <= 0)
      {
        MessageBox.Show("Erreur : la zone de dessin n’a pas de taille. Dessine quelque chose avant d’exporter.");
        ZoomTransform.ScaleX = oldScaleX;
        ZoomTransform.ScaleY = oldScaleY;
        return;
      }

      // Rendu en bitmap
      RenderTargetBitmap rtb = new RenderTargetBitmap(
          width, height,
          96, 96,
          PixelFormats.Pbgra32);

      rtb.Render(canvas);

      // Fenêtre de sauvegarde
      var dialog = new Microsoft.Win32.SaveFileDialog()
      {
        Filter = "Image PNG|*.png",
        FileName = "primes.png"
      };

      if (dialog.ShowDialog() == true)
      {
        using (var fs = System.IO.File.OpenWrite(dialog.FileName))
        {
          var encoder = new PngBitmapEncoder();
          encoder.Frames.Add(BitmapFrame.Create(rtb));
          encoder.Save(fs);
        }
        MessageBox.Show("Image exportée avec succès !");
      }

      // Restaurer le zoom
      ZoomTransform.ScaleX = oldScaleX;
      ZoomTransform.ScaleY = oldScaleY;
    }
  }
}

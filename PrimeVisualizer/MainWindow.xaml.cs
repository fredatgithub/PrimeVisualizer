using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PrimeVisualizer
{
  public partial class MainWindow: Window
  {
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
  }
}

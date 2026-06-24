using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Media;

namespace lab_8
{
    public partial class MainWindow : Window
    {
        private const int BoardSize = 3;
        private const int TileSize = 150;
        private Image[,] tiles = new Image[BoardSize, BoardSize];
        private int emptyX, emptyY;
        private int stepCount = 0;

        public MainWindow()
        {
            InitializeComponent();
            SetupGame();
        }

        private void SetupGame()
        {
            GameCanvas.Children.Clear();
            tiles = new Image[BoardSize, BoardSize];

            int[] finalLayout = { 1, 2, 3, 4, 5, 6, 7, 8, 0 };
            int idx = 0;

            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    int value = finalLayout[idx++];
                    if (value == 0)
                    {
                        emptyX = r;
                        emptyY = c;
                        continue;
                    }

                    Image tile = CreateTile(value, r, c);
                    Canvas.SetLeft(tile, c * TileSize);
                    Canvas.SetTop(tile, r * TileSize);
                    GameCanvas.Children.Add(tile);
                    tiles[r, c] = tile;
                }
            }

            stepCount = 0;
            UpdateStepCounter();
            StatusText.Text = "";
            GameCanvas.IsEnabled = true;
        }

        private Image CreateTile(int number, int r, int c)
        {
            Image tile = new Image
            {
                Width = TileSize,
                Height = TileSize,
                Stretch = System.Windows.Media.Stretch.Fill,
                Tag = new TileInfo { Number = number, Row = r, Col = c }
            };

            string imagePath = $"Images/{number}.jpg";
            tile.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
            tile.MouseDown += Tile_MouseDown;

            return tile;
        }

        private void Tile_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Image clickedTile = sender as Image;
            TileInfo tag = clickedTile.Tag as TileInfo;
            int r = tag.Row;
            int c = tag.Col;

            if ((Math.Abs(r - emptyX) == 1 && c == emptyY) ||
                (Math.Abs(c - emptyY) == 1 && r == emptyX))
            {
                MoveTile(r, c, clickedTile);
                CheckCompletion();
            }
        }

        private void MoveTile(int r, int c, Image tile)
        {
            GameCanvas.Children.Remove(tile);

            Canvas.SetLeft(tile, emptyY * TileSize);
            Canvas.SetTop(tile, emptyX * TileSize);

            tiles[emptyX, emptyY] = tile;
            tiles[r, c] = null;

            TileInfo tag = tile.Tag as TileInfo;
            tag.Row = emptyX;
            tag.Col = emptyY;

            GameCanvas.Children.Add(tile);

            emptyX = r;
            emptyY = c;

            stepCount++;
            UpdateStepCounter();
        }

        private void CheckCompletion()
        {
            int expectedNumber = 1;
            bool isComplete = true;

            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    if (r == BoardSize - 1 && c == BoardSize - 1)
                    {
                        if (tiles[r, c] != null)
                            isComplete = false;
                    }
                    else
                    {
                        if (tiles[r, c] == null ||
                            (tiles[r, c].Tag as TileInfo).Number != expectedNumber)
                        {
                            isComplete = false;
                        }
                        expectedNumber++;
                    }
                }
            }

            if (isComplete)
            {
                StatusText.Text = "Победа!";
                GameCanvas.IsEnabled = false;

                // Добавляем финальную картинку на место пустой ячейки
                Image finalTile = CreateTile(9, emptyX, emptyY);
                Canvas.SetLeft(finalTile, emptyY * TileSize);
                Canvas.SetTop(finalTile, emptyX * TileSize);
                GameCanvas.Children.Add(finalTile);
                tiles[emptyX, emptyY] = finalTile;

                // Воспроизводим звук победы
                SystemSounds.Exclamation.Play();
            }
        }

        private void Shuffle_Click(object sender, RoutedEventArgs e)
        {
            var numbers = Enumerable.Range(1, BoardSize * BoardSize - 1).Concat(new[] { 0 }).ToArray();
            ShuffleArray(numbers);

            GameCanvas.Children.Clear();
            tiles = new Image[BoardSize, BoardSize];

            int idx = 0;
            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    int value = numbers[idx++];
                    if (value == 0)
                    {
                        emptyX = r;
                        emptyY = c;
                        continue;
                    }

                    Image tile = CreateTile(value, r, c);
                    Canvas.SetLeft(tile, c * TileSize);
                    Canvas.SetTop(tile, r * TileSize);
                    GameCanvas.Children.Add(tile);
                    tiles[r, c] = tile;
                }
            }

            stepCount = 0;
            UpdateStepCounter();
            StatusText.Text = "";
            GameCanvas.IsEnabled = true;
        }

        private void ShuffleArray(int[] array)
        {
            Random rng = new Random();
            int n = array.Length;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (array[k], array[n]) = (array[n], array[k]);
            }
        }

        private void Template_Click(object sender, RoutedEventArgs e)
        {
            GameCanvas.Children.Clear();
            tiles = new Image[BoardSize, BoardSize];

            int[] predefinedOrder = { 1, 2, 3, 4, 0, 5, 7, 8, 6 };
            int idx = 0;

            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    int value = predefinedOrder[idx++];
                    if (value == 0)
                    {
                        emptyX = r;
                        emptyY = c;
                        continue;
                    }

                    Image tile = CreateTile(value, r, c);
                    Canvas.SetLeft(tile, c * TileSize);
                    Canvas.SetTop(tile, r * TileSize);
                    GameCanvas.Children.Add(tile);
                    tiles[r, c] = tile;
                }
            }

            stepCount = 0;
            UpdateStepCounter();
            StatusText.Text = "";
            GameCanvas.IsEnabled = true;
        }

        private void UpdateStepCounter()
        {
            MoveCounter.Text = $"Ходов: {stepCount}";
        }
    }

    public class TileInfo
    {
        public int Number { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
    }
}
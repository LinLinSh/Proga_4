using System;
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

namespace Lab_1_proga
{
    public partial class MainWindow : Window
    {
        private List<Brush> availableColors;
        private Random random;
        public MainWindow()
        {
            InitializeComponent();
            main_win.MaxHeight = 800;
            main_win.MinHeight = 400;
            main_win.MaxWidth = 1000;
            main_win.MinWidth = 600;
            main_win.Background = Brushes.Khaki;
            availableColors = new List<Brush>
            {
                Brushes.Gray,
                Brushes.Brown,
                Brushes.Red,
                Brushes.RoyalBlue,
                Brushes.Silver
            };
            random = new Random();
        }

        private void main_win_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (availableColors.Count == 0)
            {
                // Если все цвета использованы, сбрасываем список
                availableColors = new List<Brush>
        {
            Brushes.Gray,
            Brushes.Brown,
            Brushes.Red,
            Brushes.RoyalBlue,
            Brushes.Silver
        };
            }

            // Выбираем случайный цвет и удаляем его из доступных
            int index = random.Next(availableColors.Count);
            main_win.Background = availableColors[index];
            availableColors.RemoveAt(index);
        }

        private void main_win_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (main_win.WindowState == WindowState.Normal)
                main_win.WindowState = WindowState.Maximized;
            else
                main_win.WindowState = WindowState.Normal;
        }
        

        private void main_win_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                double midHeight = 600;
                double midWidth = 800;

                double newHeight;
                double newWidth;

                // Условие для изменения размеров с 1000 на 800 на 600 на 400
                if (this.Width == 1000 && this.Height == 800)
                {
                    newHeight = 400;
                    newWidth = 600;
                }
                else
                {
                    // Ваши предыдущие условия для других размеров
                    if (this.Height > midHeight)
                    {
                        newHeight = midHeight - (this.Height - midHeight);
                    }
                    else
                    {
                        newHeight = midHeight + (midHeight - this.Height);
                    }

                    if (this.Width > midWidth)
                    {
                        newWidth = midWidth - (this.Width - midWidth);
                    }
                    else
                    {
                        newWidth = midWidth + (midWidth - this.Width);
                    }
                }

                // Проверка, чтобы размеры соответствовали диапазону
                if (newHeight >= this.MinHeight && newHeight <= this.MaxHeight)
                {
                    this.Height = newHeight;
                }

                if (newWidth >= this.MinWidth && newWidth <= this.MaxWidth)
                {
                    this.Width = newWidth;
                }
            }



            if (e.Key == Key.Escape)
            {
                this.Close();
            }
        }
    }
}
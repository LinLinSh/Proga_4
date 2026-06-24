using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Lab_7proga
{
    public partial class MainWindow : Window
    {
        private Random random = new Random();
        private int randomClicks = 0; // Счетчик нажатий на кнопку "Рандом"
        private const int MaxRandomClicks = 5; // Максимальное количество нажатий

        public MainWindow()
        {
            InitializeComponent();
            UpdateColor();
        }

        // Обработчик события для ScrollBar
        private void OpacityScrollBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            double opacity = opacityScrollBar.Value / 255;
            colorRectangle.Opacity = opacity;

            if (opacity < 0.25)
            {
                randomButton.IsEnabled = false;
            }
            else
            {
                randomButton.IsEnabled = true;
            }

            UpdateLabelVisibility(opacity);
        }

        // Обработчик события для Slider
        private void ColorSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            redTextBox.Text = ((int)redSlider.Value).ToString();
            greenTextBox.Text = ((int)greenSlider.Value).ToString();
            blueTextBox.Text = ((int)blueSlider.Value).ToString();
            UpdateColor();
        }

        // Обработчик события для кнопки "Рандом"
        private void RandomColorButton_Click(object sender, RoutedEventArgs e)
        {
            randomClicks++;
            if (randomClicks >= MaxRandomClicks)
            {
                randomButton.IsEnabled = false;
            }

            redSlider.Value = random.Next(0, 256);
            greenSlider.Value = random.Next(0, 256);
            blueSlider.Value = random.Next(0, 256);
            opacityScrollBar.Value = random.Next(0, 256);
        }

        // Обновление цвета прямоугольника
        private void UpdateColor()
        {
            byte red = ParseByte(redTextBox.Text);
            byte green = ParseByte(greenTextBox.Text);
            byte blue = ParseByte(blueTextBox.Text);
            byte alpha = (byte)opacityScrollBar.Value;

            Color color = Color.FromArgb(alpha, red, green, blue);
            colorRectangle.Fill = new SolidColorBrush(color);

            // Инвертирование цвета текста метки
            byte invertedRed = (byte)(255 - red);
            byte invertedGreen = (byte)(255 - green);
            byte invertedBlue = (byte)(255 - blue);
            visibilityLabel.Foreground = new SolidColorBrush(Color.FromRgb(invertedRed, invertedGreen, invertedBlue));
        }

        // Обновление видимости метки
        private void UpdateLabelVisibility(double opacity)
        {
            visibilityLabel.Visibility = opacity > 0.25 ? Visibility.Visible : Visibility.Collapsed;
        }

        // Парсинг строки в byte
        private byte ParseByte(string text)
        {
            return byte.TryParse(text, out byte result) ? result : (byte)0;
        }

        // Ограничение ввода только цифр в TextBox
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }

        // Привязка колесика мыши к ScrollBar
        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);

            if (e.Delta > 0)
            {
                opacityScrollBar.Value = Math.Min(opacityScrollBar.Value + 10, opacityScrollBar.Maximum);
            }
            else
            {
                opacityScrollBar.Value = Math.Max(opacityScrollBar.Value - 10, opacityScrollBar.Minimum);
            }
        }
    }
}
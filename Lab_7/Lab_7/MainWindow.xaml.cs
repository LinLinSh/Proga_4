using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Lab_7
{
    public partial class MainWindow : Window
    {
        private int randomClickCount = 0; 
        private const int MaxRandomClicks = 1; 

        public MainWindow()
        {
            InitializeComponent();

            RedSlider.TickFrequency = 25;

            RedSlider.ValueChanged += ColorSlider_ValueChanged;
            GreenScrollBar.ValueChanged += ColorScrollBar_ValueChanged;
            BlueScrollBar.ValueChanged += ColorScrollBar_ValueChanged;
            VisibilityScrollBar.ValueChanged += VisibilityScrollBar_ValueChanged;
            RedTextBox.TextChanged += ColorTextBox_TextChanged;
            GreenTextBox.TextChanged += ColorTextBox_TextChanged;
            BlueTextBox.TextChanged += ColorTextBox_TextChanged;

            
            UpdateRectangleColor();
            UpdateRectangleVisibility();
        }

        private void Red_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }

        }
        private void Green_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }
        private void Blue_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }
        private void UpdateRectangleColor()
        {
            byte red = (byte)RedSlider.Value;
            byte green = (byte)GreenScrollBar.Value;
            byte blue = (byte)BlueScrollBar.Value;

            ColorRectangle.Fill = new SolidColorBrush(Color.FromRgb(red, green, blue));
            BackgroundLabel.Foreground = new SolidColorBrush(Color.FromRgb((byte)(255 - red), (byte)(255 - green), (byte)(255 - blue)));

            RedTextBox.Text = red.ToString();
            GreenTextBox.Text = green.ToString();
            BlueTextBox.Text = blue.ToString();
        }

        
        private void UpdateRectangleVisibility()
        {
            double visibility = VisibilityScrollBar.Value / 100.0;
            ColorRectangle.Opacity = visibility;

            RandomButton.IsEnabled = visibility > 0.25 && randomClickCount < MaxRandomClicks;
        }

        
        private void ColorSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateRectangleColor();
        }

        private void ColorScrollBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateRectangleColor();
        }


        private void ColorTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            var textBox = sender as System.Windows.Controls.TextBox;

            if (textBox != null && !string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (int.TryParse(textBox.Text, out int value))
                {
                    
                    value = Math.Min(Math.Max(value, 0), 255);

                    
                    if (value.ToString() != textBox.Text)
                    {
                        textBox.Text = value.ToString();
                        textBox.CaretIndex = textBox.Text.Length; 
                    }

                    
                    if (textBox == RedTextBox)
                    {
                        RedSlider.Value = value;
                    }
                    else if (textBox == GreenTextBox)
                    {
                        GreenScrollBar.Value = value;
                    }
                    else if (textBox == BlueTextBox)
                    {
                        BlueScrollBar.Value = value;
                    }
                }
                else
                {
                    
                    textBox.Text = "0";
                    textBox.CaretIndex = textBox.Text.Length; 
                }
            }
        }


        private void VisibilityScrollBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            double visibility = VisibilityScrollBar.Value / 100.0;
            ColorRectangle.Opacity = visibility;

            VisibilityTextBox.Text = $"{VisibilityScrollBar.Value:F0}%";

            RandomButton.IsEnabled = visibility >= 0.25 && randomClickCount < MaxRandomClicks;
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            RedSlider.Value = random.Next(0, 256);
            GreenScrollBar.Value = random.Next(0, 256);
            BlueScrollBar.Value = random.Next(0, 256);

            randomClickCount++;
            if (randomClickCount >= MaxRandomClicks)
            {
                RandomButton.IsEnabled = false;
            }
        }

        protected override void OnMouseWheel(System.Windows.Input.MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            VisibilityScrollBar.Value += e.Delta > 0 ? 5 : -5;
            VisibilityScrollBar.Value = Math.Min(Math.Max(VisibilityScrollBar.Value, 0), 100);
        }
    }
}
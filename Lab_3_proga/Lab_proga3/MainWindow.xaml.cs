using System.Reflection.Emit;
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

namespace Lab_proga3
{
    public partial class MainWindow : Window
    {
        private int initialX = 210;
        private int initialY = 200; 
        private int currentX;
        private int currentY;
        private int shag = 20;
        public MainWindow()
        {
            InitializeComponent();
            this.ResizeMode = ResizeMode.NoResize;
            this.WindowStyle = WindowStyle.SingleBorderWindow;
            currentX = initialX;
            currentY = initialY;
        }

        private void MovePoint(int deltaX, int deltaY)
        {
            int newX = currentX + deltaX;
            int newY = currentY + deltaY;

            if (newX >= -shag && newX <= (this.Width - labelPoint.Width + shag +10) &&
                newY >= -shag && newY <= (this.Height - labelPoint.Height + shag))
            {
                currentX = newX;
                currentY = newY;
                labelPoint.Margin = new Thickness(currentX, currentY, 0, 0);
                UpdateButtonState();
            }
        }

        private void UpdateButtonState()
        {
            buttonUp.IsEnabled = currentY > - shag;
            buttonDown.IsEnabled = currentY < (this.Height - labelPoint.Height - shag -15);
            buttonLeft.IsEnabled = currentX > 0;
            buttonRight.IsEnabled = currentX < (this.Width - labelPoint.Width - shag + 30);
        }

        private void buttonUp_Click(object sender, RoutedEventArgs e)
        {
            MovePoint(0, -shag);
        }

        private void buttonDown_Click(object sender, RoutedEventArgs e)
        {
            MovePoint(0, shag);
        }

        private void buttonLeft_Click(object sender, RoutedEventArgs e)
        {
            MovePoint(-shag, 0);
        }

        private void buttonRight_Click(object sender, RoutedEventArgs e)
        {
            MovePoint(shag, 0);
        }

        private void buttonInfo_Click(object sender, RoutedEventArgs e)
        {
            int offsetX = currentX - initialX;
            int offsetY = currentY - initialY;
            MessageBox.Show($"Положение: ({currentX + 10}; {currentY + 20})\nОтклонение: ({offsetX}; {offsetY})");
        }
    }
}
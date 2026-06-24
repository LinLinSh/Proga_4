using System.Diagnostics.Metrics;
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


namespace Lab_2_proga
{
    public partial class MainWindow : Window
    {
        private int counter;
        public MainWindow()
        {
            InitializeComponent();
            counter = 0;
            UpdateCounterLabel();

            Label2.FontFamily = new FontFamily("Times New Roman");
            Label2.FontSize = 30;
            Label2.FontWeight = FontWeights.Bold;
            Label2.Foreground = new SolidColorBrush(Colors.Green);

            Label3.FontFamily = new FontFamily("Aria");
            Label3.FontSize = 30;
            Label3.FontWeight = FontWeights.Bold;
            Label3.Foreground = new SolidColorBrush(Colors.Aqua);

            Label4.FontFamily = new FontFamily("Ubuntu");
            Label4.FontSize = 30;
            Label4.FontWeight = FontWeights.ExtraLight;
            Label4.Foreground = new SolidColorBrush(Colors.BlueViolet);
        }



        private void Main_Win_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            int counter1 = counter + 1;
            if (counter < 0 && counter1 >= 0 && counter1 != 2)
            {
                counter = counter1;
                UpdateCounterLabel();
                CheckSignChange();
            }
            if (counter1 == 2)
            {
                counter = counter1;
                UpdateCounterLabel();
                CheckSignChange();
            }
            else
            {
                counter = counter1;
                UpdateCounterLabel();
            }
        }

        private void Main_Win_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            int counter1 = counter - 2;
            if (counter >= 0 && counter1 < 0 && counter1 != 2)
            {
                counter = counter1;
                UpdateCounterLabel();
                CheckSignChange();
            }
            if (counter1 == 2)
            {
                counter = counter1;
                UpdateCounterLabel();
                CheckSignChange();
            }
            else
            {
                counter = counter1;
                UpdateCounterLabel();
            }
            
        }

        private void UpdateCounterLabel()
        {
            Grid.Content = "Счётчик: " + counter;
        }

        private void CheckSignChange()
        {
            if (counter < 0)
            {
                MessageBox.Show("Значение стало отрицательным: " + counter);
            }
            else if (counter >= 0 && counter != 2)
            {
                MessageBox.Show("Значение стало положительным: " + counter);
            }
            else if (counter == 2) 
            {
                MessageBox.Show("Мой вариант " + counter);
            }
        }
    }
}
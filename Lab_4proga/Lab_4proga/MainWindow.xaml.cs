using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab_4proga
{
    public partial class MainWindow : Window
    {
        public string Nname2 = "Марк";
        public string Nname1 = "Артем";
        public string Fruct1 = "Арбуз";
        public string Fruct2 = "Мандарин";

        public MainWindow()
        {
            InitializeComponent();
            name1.Content = Nname1;
            name2.Content = Nname2;
            FructAR1.Content = Fruct1;
            FructAR2.Content = Fruct2;
            FructMA1.Content = Fruct1;
            FructMA2.Content = Fruct2;

            // Подписываемся на события TextChanged для каждого поля
            txtArbuxA.TextChanged += TextBox_TextChanged;
            txtMandA.TextChanged += TextBox_TextChanged;
            txtklAebMa.TextChanged += TextBox_TextChanged;
            txtpersPolina.TextChanged += TextBox_TextChanged;
        }

        private void BtnCount_Click(object sender, RoutedEventArgs e)
        {
            int klA = 0;
            int MAA = 0;
            int AMA = 0;
            int MMA = 0;

            bool istxtA = ValidateInput(txtArbuxA.Text, out klA);
            bool istxtpMA = ValidateInput(txtMandA.Text, out MAA);
            bool istxtM = ValidateInput(txtklAebMa.Text, out AMA);
            bool istxtMM = ValidateInput(txtpersPolina.Text, out MMA);

            lblError.Content = "";
            ResetErrorStyles();

            if ((!istxtA || klA < 0) || (!istxtpMA || MAA < 0) || (!istxtM || AMA < 0) || (!istxtMM || MMA < 0))
            {
                if (!istxtA || klA < 0)
                {
                    ShowError(txtArbuxA);
                    lblError.Content += $"Некорректные {Fruct1} {Nname1}. ";
                }

                if (!istxtpMA || MAA < 0)
                {
                    ShowError(txtMandA);
                    lblError.Content += $"Некорректные {Fruct2} {Nname1}. ";
                }

                if (!istxtM || AMA < 0)
                {
                    ShowError(txtklAebMa);
                    lblError.Content += $"Некорректные {Fruct1} {Nname2}. ";
                }

                if (!istxtMM || MMA < 0)
                {
                    ShowError(txtpersPolina);
                    lblError.Content += $"Некорректные {Fruct2} {Nname2}. ";
                }
            }
            else
            {
                int totalApples = klA + AMA;
                int totalPears = MAA + MMA;

                txtResult.Text = $"Всего {Fruct1}: {totalApples}, всего {Fruct2}: {totalPears}\n";

                if (klA > AMA)
                {
                    txtResult.Text += $"У {Nname1} больше {Fruct1}.\n";
                }
                else if (AMA > klA)
                {
                    txtResult.Text += $"У {Nname2} больше {Fruct1}.\n";
                }
                else
                {
                    txtResult.Text += $"У {Nname1} и {Nname2} одинаковое количество {Fruct1}.\n";
                }

                if (MAA > MMA)
                {
                    txtResult.Text += $"У {Nname1} больше {Fruct2}.\n";
                }
                else if (MMA > MAA)
                {
                    txtResult.Text += $"У {Nname2} больше {Fruct2}.\n";
                }
                else
                {
                    txtResult.Text += $"У {Nname1} и {Nname2} одинаковое количество {Fruct2}.\n";
                }

                txtResult.Visibility = Visibility.Visible;

                // Блокировка полей ввода после вывода результата
                txtArbuxA.IsEnabled = false;
                txtMandA.IsEnabled = false;
                txtklAebMa.IsEnabled = false;
                txtpersPolina.IsEnabled = false;
            }
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            txtArbuxA.Clear();
            txtMandA.Clear();
            txtklAebMa.Clear();
            txtpersPolina.Clear();
            txtResult.Visibility = Visibility.Hidden;
            lblError.Content = "";
            ResetErrorStyles();

            // Разблокировка полей ввода
            txtArbuxA.IsEnabled = true;
            txtMandA.IsEnabled = true;
            txtklAebMa.IsEnabled = true;
            txtpersPolina.IsEnabled = true;
        }

        private void ShowError(TextBox textBox)
        {
            textBox.BorderBrush = Brushes.Red;
        }

        private void ResetErrorStyles()
        {
            // Возвращаем цвет границы к синему (или другому цвету по умолчанию)
            txtArbuxA.BorderBrush = Brushes.Blue;
            txtMandA.BorderBrush = Brushes.Blue;
            txtklAebMa.BorderBrush = Brushes.Blue;
            txtpersPolina.BorderBrush = Brushes.Blue;
        }

        private bool ValidateInput(string input, out int result)
        {
            // Проверка на наличие пробелов перед цифрой
            if (string.IsNullOrWhiteSpace(input) || input.TrimStart() != input)
            {
                result = 0;
                return false;
            }

            return int.TryParse(input, out result);
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Сбрасываем цвет границы при изменении текста
                textBox.BorderBrush = Brushes.Blue;
            }
        }
    }
}
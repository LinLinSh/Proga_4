using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.IO;
using System;
using System.Collections.Generic;

namespace Lab_6_proga
{
    public partial class MainWindow : Window
    {
        private Dictionary<string, string> countryCodes = new Dictionary<string, string>()
        {
            {"Россия", "+7"},
            {"США", "+1"},
            {"Канада", "+1"},
            {"Казахстан", "+7" }
        };

        private bool isMobileSelected = true; 

        public MainWindow()
        {
            InitializeComponent();
            usersList.SelectedIndex = 0; 
            UpdatePhoneFormatting();
        }

        private void cbCountry_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateCountryCode();
        }

        private void tbPhone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }

        private void tbPhone_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdatePhoneFormatting();
        }

        private void UsersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (usersList.SelectedItem is TextBlock selectedItem)
            {
                if (selectedItem.Name == "rbMobile")
                {
                    isMobileSelected = true;
                }
                else if (selectedItem.Name == "rbHome")
                {
                    isMobileSelected = false;
                }
                UpdatePhoneFormatting();
            }
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            string day = (tbDay.SelectedItem as ComboBoxItem)?.Content.ToString();
            string month = (cbMonth.SelectedItem as ComboBoxItem)?.Content.ToString();
            string yearText = tbYear.Text;

            if (string.IsNullOrEmpty(day) ||
                string.IsNullOrEmpty(month) ||
                string.IsNullOrEmpty(yearText) ||
                string.IsNullOrEmpty(tbName.Text) ||
                string.IsNullOrEmpty(tbSurname.Text) ||
                string.IsNullOrEmpty(tbPhone.Text) ||
                cbCountry.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            if (!int.TryParse(day, out int dayNumber) || !int.TryParse(yearText, out int year))
            {
                MessageBox.Show("Некорректный формат дня или года. Введите число.");
                return;
            }

            int maxDaysInMonth = GetMaxDaysInMonth(month, year);
            if (dayNumber < 1 || dayNumber > maxDaysInMonth)
            {
                MessageBox.Show($"Некорректный день для месяца {month}. Введите число от 1 до {maxDaysInMonth}.");
                return;
            }

            DateTime birthDate;
            try
            {
                birthDate = new DateTime(year, GetMonthNumber(month), dayNumber);
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Некорректная дата рождения.");
                return;
            }

            DateTime today = DateTime.Now;
            int age = today.Year - birthDate.Year;
            if (today.Month < birthDate.Month || (today.Month == birthDate.Month && today.Day < birthDate.Day))
            {
                age--;
            }

            if (age < 18 || age > 80)
            {
                MessageBox.Show("Возраст должен быть между 18 и 80 лет.");
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Имя: {tbName.Text}");
            sb.AppendLine($"Фамилия: {tbSurname.Text}");

            if (cbCountry.SelectedItem != null)
            {
                sb.AppendLine($"Страна: {((ComboBoxItem)cbCountry.SelectedItem).Content}");
            }

            sb.AppendLine($"Номер телефона: {tbCountryCode.Text} {tbPhone.Text}");
            sb.AppendLine($"Дата рождения: {day} {month} {year}");

            string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Anketa.txt");

            try
            {
                File.AppendAllText(filePath, sb.ToString() + Environment.NewLine);
                MessageBox.Show("Анкета успешно сохранена в файл.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении в файл: {ex.Message}");
            }
        }

        private int GetMaxDaysInMonth(string month, int year)
        {
            switch (month.ToLower())
            {
                case "январь":
                case "март":
                case "май":
                case "июль":
                case "август":
                case "октябрь":
                case "декабрь":
                    return 31;
                case "апрель":
                case "июнь":
                case "сентябрь":
                case "ноябрь":
                    return 30;
                case "февраль":
                    return DateTime.IsLeapYear(year) ? 29 : 28;
                default:
                    throw new ArgumentException("Некорректный месяц.");
            }
        }

        private int GetMonthNumber(string monthName)
        {
            switch (monthName.ToLower())
            {
                case "январь": return 1;
                case "февраль": return 2;
                case "март": return 3;
                case "апрель": return 4;
                case "май": return 5;
                case "июнь": return 6;
                case "июль": return 7;
                case "август": return 8;
                case "сентябрь": return 9;
                case "октябрь": return 10;
                case "ноябрь": return 11;
                case "декабрь": return 12;
                default: throw new ArgumentException("Некорректное название месяца.");
            }
        }

        private void UpdateCountryCode()
        {
            if (cbCountry.SelectedItem != null)
            {
                ComboBoxItem selectedItem = (ComboBoxItem)cbCountry.SelectedItem;
                string selectedCountry = selectedItem.Content.ToString().Trim();

                if (countryCodes.ContainsKey(selectedCountry))
                {
                    string countryCode = countryCodes[selectedCountry];
                    tbCountryCode.Text = countryCode;
                }
                else
                {
                    MessageBox.Show($"Ошибка: Код страны для '{selectedCountry}' не найден в словаре.");
                }
            }
        }

        private void UpdatePhoneFormatting()
        {
            string text = tbPhone.Text.Replace(" ", "");
            string formattedText = "";

            if (isMobileSelected)
            {
                if (cbCountry.Text == "Казахстан")
                {
                    for (int i = 0; i < text.Length && i < 10; i++)
                    {
                        if (i == 5)
                        {
                            formattedText += " ";
                        }
                        formattedText += text[i];
                    }
                }
                else
                {
                    for (int i = 0; i < text.Length && i < 10; i++)
                    {
                        if (i == 3 || i == 6 || i == 8)
                        {
                            formattedText += " ";
                        }
                        formattedText += text[i];
                    }
                }
            }
            else
            {
                for (int i = 0; i < text.Length && i < 10; i++)
                {
                    if (i == 4 || i == 7)
                    {
                        formattedText += " ";
                    }
                    formattedText += text[i];
                }
            }

            tbPhone.Text = formattedText;
            tbPhone.CaretIndex = formattedText.Length;
        }
    }
}

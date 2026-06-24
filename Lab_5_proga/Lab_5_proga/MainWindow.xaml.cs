using System.IO;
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

namespace Lab_5_proga
{

    public partial class MainWindow : Window
    {
        private const string settingsFile = "settings.config";

        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            
            ApplyRandomInitialValues();
            UpdateButtonState();
            //LoadSettings();

        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SaveSettings();
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsFile))
                {
                    string[] lines = File.ReadAllLines(settingsFile);

                    if (lines.Length >= 10) 
                    {
                        checkBoxItalic.IsChecked = bool.Parse(lines[0]);
                        checkBoxBold.IsChecked = bool.Parse(lines[1]);
                        checkBoxUnderline.IsChecked = bool.Parse(lines[2]);
                        radioButtonLowerCase.IsChecked = bool.Parse(lines[3]);
                        radioButtonUpperCase.IsChecked = bool.Parse(lines[4]);
                        radioButtonImmediate.IsChecked = bool.Parse(lines[5]);
                        radioButtonOnClick.IsChecked = bool.Parse(lines[6]);
                        checkBoxBlueText.IsChecked = bool.Parse(lines[7]);
                        checkBoxRedText.IsChecked = bool.Parse(lines[8]);
                        checkBoxGrayBackground.IsChecked = bool.Parse(lines[9]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке настроек: " + ex.Message);
            }
        }

        private void SaveSettings()
        {
            try
            {
                string[] lines = new string[10];

                if (checkBoxItalic != null)
                    lines[0] = checkBoxItalic.IsChecked?.ToString() ?? "False";
                else
                    lines[0] = "False";

                if (checkBoxBold != null)
                    lines[1] = checkBoxBold.IsChecked?.ToString() ?? "False";
                else
                    lines[1] = "False";

                if (checkBoxUnderline != null)
                    lines[2] = checkBoxUnderline.IsChecked?.ToString() ?? "False";
                else
                    lines[2] = "False";

                if (radioButtonLowerCase != null)
                    lines[3] = radioButtonLowerCase.IsChecked?.ToString() ?? "False";
                else
                    lines[3] = "False";

                if (radioButtonUpperCase != null)
                    lines[4] = radioButtonUpperCase.IsChecked?.ToString() ?? "False";
                else
                    lines[4] = "False";

                if (radioButtonImmediate != null)
                    lines[5] = radioButtonImmediate.IsChecked?.ToString() ?? "False";
                else
                    lines[5] = "False";

                if (radioButtonOnClick != null)
                    lines[6] = radioButtonOnClick.IsChecked?.ToString() ?? "False";
                else
                    lines[6] = "False";

                if (checkBoxBlueText != null)
                    lines[7] = checkBoxBlueText.IsChecked?.ToString() ?? "False";
                else
                    lines[7] = "False";

                if (checkBoxRedText != null)
                    lines[8] = checkBoxRedText.IsChecked?.ToString() ?? "False";
                else
                    lines[8] = "False";

                if (checkBoxGrayBackground != null)
                    lines[9] = checkBoxGrayBackground.IsChecked?.ToString() ?? "False";
                else
                    lines[9] = "False";

                File.WriteAllLines(settingsFile, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении настроек: {ex.Message}\n{ex.StackTrace}");
            }
        }



        private void ApplyRandomInitialValues()
        {
            Random random = new Random();
            checkBoxItalic.IsChecked = random.Next(2) == 0;
            checkBoxBold.IsChecked = random.Next(2) == 0;
            checkBoxUnderline.IsChecked = random.Next(2) == 0;

            if (random.Next(2) == 0)
            {
                radioButtonLowerCase.IsChecked = true;
            }
            else
            {
                radioButtonUpperCase.IsChecked = true;
            }

            if (random.Next(2) == 0)
            {
                radioButtonImmediate.IsChecked = true;
            }
            else
            {
                radioButtonOnClick.IsChecked = true;
            }

            
            checkBoxBlueText.IsChecked = random.Next(2) == 0;
            checkBoxRedText.IsChecked = random.Next(2) == 0;
            checkBoxGrayBackground.IsChecked = random.Next(2) == 0;

            
            if (checkBoxBlueText.IsChecked == true && checkBoxRedText.IsChecked == true)
            {
                checkBoxRedText.IsChecked = false;
            }
        }


        private void UpdateButtonState()
        {
            buttonUpdate.IsEnabled = radioButtonOnClick.IsChecked == true;
        }

        private void ApplySettings()
        {
            FontStyle style = FontStyles.Normal;
            if (checkBoxItalic.IsChecked == true) style = FontStyles.Italic;
            FontWeight weight = FontWeights.Normal;
            if (checkBoxBold.IsChecked == true) weight = FontWeights.Bold;

            TextDecorationCollection decorations = new TextDecorationCollection();
            if (checkBoxUnderline.IsChecked == true) decorations.Add(TextDecorations.Underline);
            else decorations = null;

            if (radioButtonUpperCase.IsChecked == true)
            {
                textBoxText.Text = textBoxText.Text.ToUpper();
            }
            else
            {
                textBoxText.Text = textBoxText.Text.ToLower();
            }

            textBoxText.FontStyle = style;
            textBoxText.FontWeight = weight;
            textBoxText.TextDecorations = decorations;

            if (checkBoxBlueText.IsChecked == true)
            {
                textBoxText.Foreground = Brushes.Blue;
            }
            else if (checkBoxRedText.IsChecked == true)
            {
                textBoxText.Foreground = Brushes.Red;
            }
            else
            {
                textBoxText.Foreground = Brushes.Black;
            }

            if (checkBoxGrayBackground.IsChecked == true)
            {
                textBoxText.Background = Brushes.LightGray;
            }
            else
            {
                textBoxText.Background = Brushes.White;
            }
        }

        private void Setting_Changed(object sender, RoutedEventArgs e)
        {
            if (radioButtonImmediate.IsChecked == true)
            {
                ApplySettings();
            }
            UpdateButtonState();
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            ApplySettings();
        }

        private void RadioButtonRegister_Checked(object sender, RoutedEventArgs e)
        {
            if (radioButtonImmediate.IsChecked == true)
            {
                ApplySettings();
            }
        }

        private void RadioButtonUpdate_Checked(object sender, RoutedEventArgs e)
        {
            UpdateButtonState(); 
        }
    }
}

//поменять False и True на 0 и 1
//Писать сохранение и обновление без if 
//Не использовать steckpanel

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab_8proga
{
    public partial class MainWindow : Window
    {
        private const int Size = 3; // Размер игрового поля (3x3)
        private const int CellSize = 100; // Размер одной ячейки
        private Button[,] buttons = new Button[Size, Size];
        private int emptyRow, emptyCol; // Позиция пустой ячейки
        private int moveCount = 0; // Счетчик шагов

        public MainWindow()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            // Очищаем Canvas
            GameCanvas.Children.Clear();

            // Инициализируем игровое поле в финальной последовательности
            int[] finalOrder = { 1, 2, 3, 4, 5, 6, 7, 8, 0 }; // 0 обозначает пустую ячейку

            int index = 0;
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    int number = finalOrder[index++];

                    if (number == 0)
                    {
                        // Пустая ячейка
                        emptyRow = row;
                        emptyCol = col;
                        continue;
                    }

                    // Создаем кнопку
                    Button button = new Button
                    {
                        Content = number.ToString(),
                        Width = CellSize,
                        Height = CellSize,
                        FontSize = 24,
                        Tag = new Point(row, col) // Сохраняем позицию кнопки
                    };
                    button.Click += Button_Click;

                    // Размещаем кнопку на Canvas
                    Canvas.SetLeft(button, col * CellSize);
                    Canvas.SetTop(button, row * CellSize);

                    // Добавляем кнопку на игровое поле
                    GameCanvas.Children.Add(button);
                    buttons[row, col] = button;
                }
            }

            // Сбрасываем счетчик шагов
            moveCount = 0;
            UpdateMoveCounter();
        }

        private void Shuffle(int[] array)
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            Point position = (Point)clickedButton.Tag;
            int row = (int)position.X;
            int col = (int)position.Y;

            // Проверяем, можно ли переместить кнопку
            if ((Math.Abs(row - emptyRow) == 1 && col == emptyCol) ||
                (Math.Abs(col - emptyCol) == 1 && row == emptyRow))
            {
                // Перемещаем кнопку
                MoveButton(row, col, clickedButton);
                CheckWin();
            }
        }

        private void MoveButton(int row, int col, Button button)
        {
            // Обновляем позиции
            buttons[emptyRow, emptyCol] = button;
            buttons[row, col] = null;

            // Перемещаем кнопку на Canvas
            Canvas.SetLeft(button, emptyCol * CellSize);
            Canvas.SetTop(button, emptyRow * CellSize);

            // Обновляем Tag кнопки
            button.Tag = new Point(emptyRow, emptyCol);

            // Обновляем пустую ячейку
            emptyRow = row;
            emptyCol = col;

            // Увеличиваем счетчик шагов
            moveCount++;
            UpdateMoveCounter();
        }

        private void CheckWin()
        {
            int expectedNumber = 1;
            bool isWin = true;

            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    if (row == Size - 1 && col == Size - 1)
                    {
                        if (buttons[row, col] != null)
                            isWin = false;
                    }
                    else if (buttons[row, col]?.Content.ToString() != expectedNumber.ToString())
                    {
                        isWin = false;
                    }
                    expectedNumber++;
                }
            }

            if (isWin)
            {
                // Добавляем кнопку с числом 9 на место пустой ячейки
                AddFinalPiece();

                // Выводим сообщение о победе
                StatusText.Text = "Вы победили!";
                GameCanvas.IsEnabled = false; // Блокируем игровое поле
            }
        }

        private void AddFinalPiece()
        {
            // Создаем кнопку с числом 9
            Button finalButton = new Button
            {
                Content = "9",
                Width = CellSize,
                Height = CellSize,
                FontSize = 24,
                IsEnabled = false // Кнопка неактивна
            };

            // Размещаем кнопку на месте пустой ячейки
            Canvas.SetLeft(finalButton, emptyCol * CellSize);
            Canvas.SetTop(finalButton, emptyRow * CellSize);

            // Добавляем кнопку на игровое поле
            GameCanvas.Children.Add(finalButton);
        }

        private void Shuffle_Click(object sender, RoutedEventArgs e)
        {
            // Перемешиваем числа
            var numbers = Enumerable.Range(1, Size * Size - 1).Concat(new[] { 0 }).ToArray();
            Shuffle(numbers);

            // Очищаем Canvas
            GameCanvas.Children.Clear();

            int index = 0;
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    int number = numbers[index++];

                    if (number == 0)
                    {
                        // Пустая ячейка
                        emptyRow = row;
                        emptyCol = col;
                        continue;
                    }

                    // Создаем кнопку
                    Button button = new Button
                    {
                        Content = number.ToString(),
                        Width = CellSize,
                        Height = CellSize,
                        FontSize = 24,
                        Tag = new Point(row, col) // Сохраняем позицию кнопки
                    };
                    button.Click += Button_Click;

                    // Размещаем кнопку на Canvas
                    Canvas.SetLeft(button, col * CellSize);
                    Canvas.SetTop(button, row * CellSize);

                    // Добавляем кнопку на игровое поле
                    GameCanvas.Children.Add(button);
                    buttons[row, col] = button;
                }
            }

            // Сбрасываем счетчик шагов
            moveCount = 0;
            UpdateMoveCounter();

            // Очищаем статус победы
            StatusText.Text = "";
            GameCanvas.IsEnabled = true;
        }

        private void Template_Click(object sender, RoutedEventArgs e)
        {
            SetTemplate();
        }

        private void SetTemplate()
        {
            // Очищаем Canvas
            GameCanvas.Children.Clear();

            // Задаем порядок чисел в шаблоне
            int[] templateOrder = { 1, 2, 3, 4, 5, 6, 7, 0, 8 }; // 0 обозначает пустую ячейку

            int index = 0;
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    int number = templateOrder[index++];

                    if (number == 0)
                    {
                        // Пустая ячейка
                        emptyRow = row;
                        emptyCol = col;
                        continue;
                    }

                    // Создаем кнопку
                    Button button = new Button
                    {
                        Content = number.ToString(),
                        Width = CellSize,
                        Height = CellSize,
                        FontSize = 24,
                        Tag = new Point(row, col) // Сохраняем позицию кнопки
                    };
                    button.Click += Button_Click;

                    // Размещаем кнопку на Canvas
                    Canvas.SetLeft(button, col * CellSize);
                    Canvas.SetTop(button, row * CellSize);

                    // Добавляем кнопку на игровое поле
                    GameCanvas.Children.Add(button);
                    buttons[row, col] = button;
                }
            }

            // Сбрасываем счетчик шагов
            moveCount = 0;
            UpdateMoveCounter();

            // Проверяем победу
            CheckWin();
        }

        private void UpdateMoveCounter()
        {
            MoveCounter.Text = $"Шагов: {moveCount}";
        }
    }
}
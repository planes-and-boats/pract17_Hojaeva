using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using System.IO;

namespace pract_17
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string fileContent = "";
        public MainWindow()
        {
            InitializeComponent();
            Task1Content.Visibility = Visibility.Collapsed;
            Task2Content.Visibility = Visibility.Collapsed;
        }
        private void ResetMenuChecks()      //очистка меню
        {
            Task1MenuItem.IsChecked = false;
            Task2MenuItem.IsChecked = false;
        }
        private void  LoadFile()    //чтение из файла
        {
            try
            {
                if (File.Exists("text.txt"))
                {
                    fileContent = File.ReadAllText("text.txt");
                    txtFileContent.Text = fileContent;
                }
                else
                {
                    txtFileContent.Text = "Файл text.txt не найден!";
                }
            }
            catch (Exception ex)
            {
                txtFileContent.Text = $"Ошибка при чтении файла: {ex}";
            }
        }
        private void Task1MenuItem_Click(object sender, RoutedEventArgs e)      //выбор 1 задания в меню
        {
            ResetMenuChecks();
            Task1MenuItem.IsChecked = true;
            Task2Content.Visibility = Visibility.Collapsed;
            Task1Content.Visibility = Visibility.Visible;
            LoadFile();
        }

        private void Task2MenuItem_Click(object sender, RoutedEventArgs e)      //выбор 2 задания в меню
        {
            ResetMenuChecks();
            Task2MenuItem.IsChecked = true;
            Task1Content.Visibility = Visibility.Collapsed;
            Task2Content.Visibility = Visibility.Visible;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)        //'выход' в меню
        {
            Close();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)       //кнопка для 1 задания
        {
            string searchWord = txtSearchWord.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(searchWord))      //проверка на входные данные
            {
                lblResult.Text = "Ошибка, введите слово для поиска!";
                return;
            }
            string text = fileContent.ToLower();
            var cleanChars = text.Select(ch => char.IsLetterOrDigit(ch) ? ch : ' ');
            text = new string(cleanChars.ToArray());
            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int count = words.Count(w => w == searchWord);
            lblResult.Text = $"Были найдены {count} вхождения (ий) поискового запроса '{searchWord}'";
        }

        private void btnProcess_Click(object sender, RoutedEventArgs e)     //кнопка для 2 задания
        {
            string text = txtArrayInput.Text;
            string[] inputArray = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (inputArray.Length == 0)      //проверка на входные данные
            {
                lblStatus.Text = "Ошибка, введите хотя бы одну строку!";
                return;
            }
            char[] digits = inputArray.SelectMany(line => line.Where(ch => char.IsDigit(ch))).ToArray();
            int totalDigits = digits.Length;
            string textDigits = string.Join(", ", digits);
            txtDigitsResult.Text = $"Количество цифыр в массиве: {totalDigits}\nЦифры: {textDigits}";   //пункт А
            string[] parts = text.Split(new[] { '/' }, 2);
            string textBeforeSlash = parts[0].Trim();
            txtBeforSlash.Text = textBeforeSlash.Trim();        //пункт Б
            string textAfterSlash = "";
            if (parts.Length > 1)
            {
                textAfterSlash = parts[1];
            }
            var invertedChars = textAfterSlash.Select(ch => char.IsUpper(ch) ? char.ToLower(ch) : char.ToUpper(ch));
            string textResult = new string(invertedChars.ToArray()).Trim();
            txtAfterSlash.Text = textResult;        //пункт В
            string chagedText = parts[0] + textResult;
            try
            {
                File.WriteAllText("text2.txt", chagedText);     //запись в файл
                lblStatus.Text = "Измененный массив записан в файл: text2.txt";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Ошибка при записи в файл: {ex}";
            }
        }
    }
}

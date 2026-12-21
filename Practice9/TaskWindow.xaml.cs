using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Practice9
{
    public partial class TaskWindow : Window
    {
        public TaskWindow()
        {
            InitializeComponent();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            int number = Convert.ToInt32(numberTextBox.Text);

            if (number < 10 || number > 99)
            {
                resultTextBlock.Text = "Число не двузначное";
                return;
            }

            int firstDigit = number / 10;
            int secondDigit = number % 10;

            if (firstDigit == 2 || firstDigit == 7 || secondDigit == 2 || secondDigit == 7)
            {
                resultTextBlock.Text = "Да, есть цифра 2 или 7";
            }
            else
            {
                resultTextBlock.Text = "Нет цифр 2 и 7";
            }
        }
    }
}
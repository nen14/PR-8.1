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
using System.Windows.Shapes;

namespace PIZDAAAA
{
    /// <summary>
    /// Логика взаимодействия для Sbros.xaml
    /// </summary>
    public partial class Sbros : Window
    {
        public Sbros()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(phonenumber.Text))
            {
                MessageBox.Show("Напишите номер телефона!", "Сообщение",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
            else
            {
                 MessageBox.Show("Ссылка на востановление аккаунта отправлена!","Сообщение",
                 MessageBoxButton.OK,
                 MessageBoxImage.Information);
            }
        }
    }
}

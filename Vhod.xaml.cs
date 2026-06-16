using PIZDAAAA;
using RealEstateAgency;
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
    /// Логика взаимодействия для Vhod.xaml
    /// </summary>
    public partial class Vhod : Window
    {
        public Vhod()
        {
            InitializeComponent();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Имитация задержки подключения к БД
                System.Threading.Thread.Sleep(1000);

                string login = Login.Text;
                string password = Password.Password;

                // Проверка на пустые поля
                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Имитация проверки данных в БД
                if (login == "admin" && password == "12345")
                {
                    MessageBox.Show("Добро пожаловать администратор!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    AdminPanelWindow admin = new AdminPanelWindow();
                    admin.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных!\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            if (String.IsNullOrWhiteSpace(Login.Text))
            {
                MessageBox.Show("Напишите логин", "Сообщение",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
            else
            {
                if (Password.Password == string.Empty)
                {
                    MessageBox.Show("Неправильный логин или пароль", "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }    
            }
        }

        private void login_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Sbros sbros = new Sbros();
            sbros.Show();
            Close();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}

//if (Login.Text != string.Empty && Password.Password != string.Empty)
//{
//    MessageBox.Show("Вы успешно вошли в систему!", "Успех!",
//    MessageBoxButton.OK);
//    Sistema sistema = new Sistema();
//    sistema.Show();
//    Close();
//}
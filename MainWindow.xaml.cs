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


namespace PIZDAAAA
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
            public static Dictionary<string, string> PendingRequests = new Dictionary<string, string>();
            public static Dictionary<string, List<string>> UsersDatabase = new Dictionary<string, List<string>>();
            public MainWindow()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Vhod window2 = new Vhod();
            window2.Show();
            Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            //string fullEmail = string.Empty;
            //string fullname = LoginAvtr.Text.Trim();
            //if (PendingRequests.ContainsKey(fullEmail))
            //{
            //    MessageBox.Show("Ваша заявка уже находится на рассмотрении у администратора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            //    return;
            //}
            //PendingRequests.Add(fullEmail, fullname);
            //MessageBox.Show($"Уважаемый(а) {fullname}, профиль успешно сформирован!\n\n" +
            //    "Заявка отправлена администратору. После её одобрения в Панели Администратора " +
            //    "система автоматически сгенерирует вам список паролей для входа.",
            //    "Заявка создана", MessageBoxButton.OK, MessageBoxImage.Information);
            //MainWindow main = new MainWindow();
            //main.Show();
            //Close();
            bool arg1 = String.IsNullOrWhiteSpace(LoginAvtr.Text), arg2 = String.IsNullOrWhiteSpace(Pass.Text), arg3 = String.IsNullOrWhiteSpace(email.Text);

            bool counterError = (arg1 & arg2 | arg1 & arg3 | arg2 & arg3);
            if (counterError) 
            {
            MessageBox.Show("Введите данные!","Сообщение",
            MessageBoxButton.OK, 
            MessageBoxImage.Error);
            }
            else
            {
                if (arg1)
                {
                    MessageBox.Show("Напишите логин!", "Сообщение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                }
                else
                if (arg2)
                {
                    MessageBox.Show("Придумайте пароль!", "Сообщение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                }
                else
                if (arg3)
                {
                    MessageBox.Show("Напишите емаил!", "Сообщение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Вы успешно зарегестрировались!", "Успех!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Exclamation);
                    Sistema sistema = new Sistema();
                    sistema.Show();
                    Close();
                }
            }
        }
    }
}

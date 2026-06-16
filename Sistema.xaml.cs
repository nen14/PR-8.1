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
    /// Логика взаимодействия для Sistema.xaml
    /// </summary>
    public partial class Sistema : Window
    {
        public Sistema()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Cabinet cabinet = new Cabinet();
            cabinet.Show();
            Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Abonement abonement = new Abonement();
            abonement.Show();
            Close();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Otchet otchet= new Otchet();
            otchet.Show();
            Close();
        }

        private void Perehod_Click(object sender, RoutedEventArgs e)
        {
            Perehod perehod = new Perehod();
            perehod.Show();
            Close();
        }
    }
}

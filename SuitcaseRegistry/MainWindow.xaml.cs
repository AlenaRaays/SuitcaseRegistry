using SuitcaseRegistry.AppData;
using SuitcaseRegistry.Pages;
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

namespace SuitcaseRegistry
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppConnect.baggage_entities = new AppData.baggage_portal_systemEntities();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userobj = AppConnect.baggage_entities.users.FirstOrDefault(x =>
                    x.full_name.ToLower().Trim() == login.Text.ToLower().Trim() &&
                    x.ticket_number.ToLower().Trim() == password.Password.ToLower().Trim()
                );
                if (userobj == null)
                {
                    MessageBox.Show("Такого пользователя не существует", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show($"Добро пожаловать, пользователь {userobj.full_name}", "Авторизация прошла успешно", MessageBoxButton.OK, MessageBoxImage.Information);

                    Page mainPage = new Page();
                    AppFarme.MainFrame.Navigate(mainPage);                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

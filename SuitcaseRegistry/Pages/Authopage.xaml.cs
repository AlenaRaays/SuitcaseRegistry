using SuitcaseRegistry.AppData;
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

namespace SuitcaseRegistry.Pages
{
    /// <summary>
    /// Логика взаимодействия для Authopage.xaml
    /// </summary>
    public partial class Authopage : Page
    {
        public static int UserID;
        public Authopage()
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
                    UserID = userobj.id;
                    MessageBox.Show($"Добро пожаловать, пользователь {userobj.full_name}", "Авторизация прошла успешно", MessageBoxButton.OK, MessageBoxImage.Information);

                    MainPage mainPage = new MainPage();
                    AppFarme.MainFrame.Navigate(mainPage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Reg_Click(object sender, RoutedEventArgs e)
        {
            RegPage regPage = new RegPage();
            AppFarme.MainFrame.Navigate(regPage);

        }
    }
}

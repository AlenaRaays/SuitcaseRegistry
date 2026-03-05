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
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
            AppConnect.baggage_entities = new baggage_portal_systemEntities();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            bool[] valid = new bool[4];
            users user = new users();

            if (FIO.Text.Length < 3)
            {
                MessageBox.Show(" ФИО не может быть короче 3 символов");
                valid[0] = false;
            }
            else
            {
                user.full_name = FIO.Text;
                valid[0] = true;
            }

            user.role = "Passenger";

            if (!TicketNum.Text.StartsWith("BD"))
            {
                MessageBox.Show("Номер билета должен начинаться с префикса BD");
                valid[1] = false;
            }
            else
            {
                user.ticket_number = TicketNum.Text;
                valid[1] = true;
            }

            user.badge = null;

            if (!Email.Text.Contains("@"))
            {
                MessageBox.Show("Введите валидный email!");
                valid[2] = false;
            }
            else
            {
                user.email = Email.Text;
                valid[2] = true;
            }

            if (!PhoneNum.Text.StartsWith("+"))
            {
                MessageBox.Show("Номер телефона должен начинаться с '+'!");
                valid[3] = false;
            }
            else
            {
                user.phone = PhoneNum.Text;
                valid[3] = true;
            }

            user.registration_date = DateTime.Now;
            user.last_login = DateTime.Now;

            if (valid.All(x => x.Equals(true)))
            {
                try
                {
                    AppConnect.baggage_entities.users.Add(user);
                    AppConnect.baggage_entities.SaveChanges();
                    MessageBox.Show($"Регистрация прошла успешно! Добро пожаловать пользователь {user.full_name}");
                    AppFarme.MainFrame.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            AppFarme.MainFrame.GoBack();
        }
    }
}

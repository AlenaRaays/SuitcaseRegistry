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
            AppData.AppConnect.baggage_entities = new AppData.baggage_portal_systemEntities();
            AppData.AppFarme.MainFrame = FrameWin;
            FrameWin.Navigate(new Pages.Authopage());
        }
    }
}

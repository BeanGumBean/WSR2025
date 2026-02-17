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
using WPFTRAIN4.Manager;

namespace WPFTRAIN4.MyWindows
{
    /// <summary>
    /// Логика взаимодействия для EventWindow.xaml
    /// </summary>
    public partial class EventWindow : Window
    {
        private readonly ApiService _apiService;
        public EventWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
            Load();
        }

        private async void Load()
        {
            var list = await _apiService.GetEvent();
            if (list == null)
            {
                MessageBox.Show("Ошибка подключения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DGEvent.ItemsSource = list;
        }

        private async void BtnPast_Click(object sender, RoutedEventArgs e)
        {
            var list = await _apiService.GetEvent();
            if (list == null)
            {
                MessageBox.Show("Ошибка подключения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var flist = list.Where(p => p.DateOfEnd < DateTime.Now);
            DGEvent.ItemsSource = flist;
        }

        private async void BtnSimp_Click(object sender, RoutedEventArgs e)
        {
            var list = await _apiService.GetEvent();
            if (list == null)
            {
                MessageBox.Show("Ошибка подключения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var flist = list.Where(p => p.DateOfEnd >= DateTime.Now && p.DateOfStart < DateTime.Now);
            DGEvent.ItemsSource = flist;
        }

        private async void BtnFut_Click(object sender, RoutedEventArgs e)
        {
            var list = await _apiService.GetEvent();
            if (list == null)
            {
                MessageBox.Show("Ошибка подключения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var flist = list.Where(p => p.DateOfEnd > DateTime.Now && p.DateOfStart > DateTime.Now);
            DGEvent.ItemsSource = flist;
        }
    }
}

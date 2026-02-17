using DBLib;
using System;
using System.Collections.Generic;
using System.Drawing;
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
using WPFTRAIN4.Manager;

namespace WPFTRAIN4.MyPages
{
    /// <summary>
    /// Логика взаимодействия для WorkerPage.xaml
    /// </summary>
    public partial class WorkerPage : Page
    {
        private readonly ApiService _apiService;
        public WorkerPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            Loadworkers();
        }

        private void reBtn_Click(object sender, RoutedEventArgs e)
        {
            Loadworkers();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            MyWindows.WorkerWindow workerWindow = new MyWindows.WorkerWindow(null);
            workerWindow.ShowDialog();
        }

        private void BtnEvent_Click(object sender, RoutedEventArgs e)
        {
            MyWindows.EventWindow workerWindow = new MyWindows.EventWindow();
            workerWindow.ShowDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            ClassWorker worker = DGWorker.SelectedItem as ClassWorker;
            MyWindows.WorkerWindow workerWindow = new MyWindows.WorkerWindow(worker);
            workerWindow.ShowDialog();
        }

        private async void BtnFire_Click(object sender, RoutedEventArgs e)
        {
            ClassWorker worker = DGWorker.SelectedItem as ClassWorker;
            var list = await _apiService.GetEvent();
            var flist = list.Where(p => p.TypeOfEventId == 1 && (p.DateOfEnd >= DateTime.Now));
            var ev = flist.FirstOrDefault(p => p.WorkerId == worker.Id);

            if (ev != null)
            {
                MessageBox.Show("Вы не можете уволить данного сотрудника, потому что он проходит или будет проходить обучение.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }
            else
            {
                if (MessageBox.Show("Вы точно хотите уволить данного сотрудника?", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    var posts = await _apiService.GetPost();
                    var cabs = await _apiService.GetCabinets();
                    var subs = await _apiService.GetSubdivision();

                    DBLib.Post post = posts.FirstOrDefault(p => p.Name == worker.Post);
                    DBLib.Cabinet cab = cabs.FirstOrDefault(p => p.Name == worker.Cabinet);
                    DBLib.Subdivision sub = subs.FirstOrDefault(p => p.Name == worker.Subdivision);

                    DBLib.Worker worker1 = new DBLib.Worker 
                    {
                        Id = worker.Id,
                        FirstName = worker.FirstName,
                        LastName = worker.LastName,
                        MiddleName = worker.MiddleName,
                        Email = worker.Email,
                        Password = worker.Password,
                        Phone = worker.Phone,
                        DateOfBirth = worker.DateOfBirth,
                        PostId = post.Id,
                        CabinetId = cab.Id,
                        SubdivisionId = sub.Id,
                        Fired = true,
                    };

                    await _apiService.PutWorker(worker1, worker.Id);
                }
                else
                {
                    return;
                }
            }
        }

        private async void Loadworkers()
        {
            var list = await _apiService.GetWorker();
            if (list == null)
            {
                MessageBox.Show("Ошибка подключения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DGWorker.ItemsSource = list;
        }

        private void DGWorker_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            ClassWorker worker = e.Row.DataContext as ClassWorker;

            if (worker.Fired == true)
            {
                e.Row.Background = System.Windows.Media.Brushes.LightGray;
            }
            else
            {
                e.Row.Background = System.Windows.Media.Brushes.White;
            }
        }
    }
}

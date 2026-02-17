using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для WorkerWindow.xaml
    /// </summary>
    public partial class WorkerWindow : Window
    {
        private readonly ApiService _apiService;
        ClassWorker _classWorker;
        public WorkerWindow(ClassWorker worker)
        {
            InitializeComponent();
            _apiService = new ApiService();
            DataContext = worker;
            _classWorker = worker;
            Load();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            DateTime birth = DateTime.Now;

            StringBuilder errosr = new StringBuilder();

            if (string.IsNullOrEmpty(TBFirstName.Text))
            {
                errosr.AppendLine("Укажите фамилию");
            }
            else
            {
                bool correct = Regex.IsMatch(TBFirstName.Text, @"^[a-zA-Zа-яА-ЯёЁ]+$");
                if (!correct)
                {
                    errosr.AppendLine("Укажите корректную фамилию");
                }
            }
            if (string.IsNullOrEmpty(TBLastName.Text))
            {
                errosr.AppendLine("Укажите имя");
            }
            else
            {
                bool correct = Regex.IsMatch(TBLastName.Text, @"^[a-zA-Zа-яА-ЯёЁ]+$");
                if (!correct)
                {
                    errosr.AppendLine("Укажите корректное имя");
                }
            }
            if (string.IsNullOrEmpty(TBMiddleName.Text))
            {
                errosr.AppendLine("Укажите отчество");
            }
            else
            {
                bool correct = Regex.IsMatch(TBMiddleName.Text, @"^[a-zA-Zа-яА-ЯёЁ]+$");
                if (!correct)
                {
                    errosr.AppendLine("Укажите корректное отчество");
                }
            }
            if (string.IsNullOrEmpty(TBEmail.Text))
            {
                errosr.AppendLine("Укажите Email");
            }
            else
            {
                bool correct = Regex.IsMatch(TBEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!correct)
                {
                    errosr.AppendLine("Укажите корректный Email");
                }
            }
            if (string.IsNullOrEmpty(TBPhone.Text))
            {
                errosr.AppendLine("Укажите номер");
            }
            else
            {
                bool correct = Regex.IsMatch(TBPhone.Text, @"^\+7 \(\d{3}\) \d{3}-\d{2}-\d{2}$");
                if (!correct)
                {
                    errosr.AppendLine("Укажите корректный номер");
                }
            }
            if (string.IsNullOrEmpty(TBDateOfBirth.Text))
            {
                errosr.AppendLine("Укажите дату рождения");
            }
            else
            {
                try
                {
                    birth = Convert.ToDateTime(TBDateOfBirth.Text);
                }
                catch
                {
                    errosr.AppendLine("Укажите корректную дату рождения");
                }
            }
            if (string.IsNullOrEmpty(CBPost.Text))
            {
                errosr.AppendLine("Укажите должность");
            }
            if (string.IsNullOrEmpty(CBCabinet.Text))
            {
                errosr.AppendLine("Укажите кабинет");
            }
            if (string.IsNullOrEmpty(CBSub.Text))
            {
                errosr.AppendLine("Укажите отдел");
            }

            if (errosr.Length > 0)
            {
                MessageBox.Show(errosr.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var posts = await _apiService.GetPost();
            var cabs = await _apiService.GetCabinets();
            var subs = await _apiService.GetSubdivision();

            DBLib.Post post = posts.FirstOrDefault(p => p.Name == CBPost.Text);
            DBLib.Cabinet cab = cabs.FirstOrDefault(p => p.Name == CBCabinet.Text);
            DBLib.Subdivision sub = subs.FirstOrDefault(p => p.Name == CBSub.Text);

            if (_classWorker == null)
            {
                DBLib.Worker newworker = new DBLib.Worker
                {
                    Id = 0,
                    FirstName = TBFirstName.Text,
                    LastName = TBLastName.Text,
                    MiddleName = TBMiddleName.Text,
                    Email = TBEmail.Text,
                    Password = "Worker-00",
                    Phone = TBPhone.Text,
                    DateOfBirth = birth,
                    PostId = post.Id,
                    CabinetId = cab.Id,
                    SubdivisionId = sub.Id,
                    Fired = false,
                };
                await _apiService.AddWorker(newworker);
            }
            else
            {
                DBLib.Worker newworker = new DBLib.Worker
                {
                    Id = _classWorker.Id,
                    FirstName = TBFirstName.Text,
                    LastName = TBLastName.Text,
                    MiddleName = TBMiddleName.Text,
                    Email = TBEmail.Text,
                    Password = _classWorker.Password,
                    Phone = TBPhone.Text,
                    DateOfBirth = birth,
                    PostId = post.Id,
                    CabinetId = cab.Id,
                    SubdivisionId = sub.Id,
                    Fired = false,
                };
                await _apiService.PutWorker(newworker, _classWorker.Id);
            }
        }

        private async void Load()
        {
            var post = await _apiService.GetPost();
            var cabinet = await _apiService.GetCabinets();
            var subdivision = await _apiService.GetSubdivision();

            if (post == null || cabinet == null || subdivision == null)
            {
                MessageBox.Show("Ошибка подключения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            CBPost.ItemsSource = post;
            CBCabinet.ItemsSource = cabinet;
            CBSub.ItemsSource = subdivision;
        }
    }
}

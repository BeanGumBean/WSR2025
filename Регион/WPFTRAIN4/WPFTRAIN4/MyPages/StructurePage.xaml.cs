using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для StructurePage.xaml
    /// </summary>
    public partial class StructurePage : Page
    {
        private readonly ApiService _apiService;
        public StructurePage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            LoadDrevo();
        }

        private async void LoadDrevo()
        {
            var listsubs = await _apiService.GetSubdivision();
            var listdivs = await _apiService.GetDivision();

            if (listdivs == null || listsubs == null)
            {
                MessageBox.Show("Ошибка подключения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            StackPanel mainstack = new StackPanel();

            StackPanel divpanel = new StackPanel { Orientation = Orientation.Horizontal};
            StackPanel streladivpanel = new StackPanel { Orientation = Orientation.Horizontal};
            StackPanel vertdivpanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left};

            Button btndr = new Button { Content = "Дороги России"};
            btndr.Click += new RoutedEventHandler(BtnCl);

            Canvas hor = new Canvas { Width = 2455, Height = 10};
            Line hor1 = new Line { X1 = 1222, Y1 = 0, X2 = 1222, Y2 = 10};
            Line hor2 = new Line { X1 = 0, Y1 = 10, X2 = 2455, Y2 = 10, Margin = new Thickness(-300, 0, 0, 0) };
            hor.Children.Add(hor1);
            hor.Children.Add(hor2);

            mainstack.Children.Add(btndr);
            mainstack.Children.Add(hor);

            int verprom = 3600;

            foreach (DBLib.Division division in listdivs)
            {
                Button btndiv1 = new Button { Content = $"{division.Name}", Width = 200, Margin = new Thickness(0, 0, 5, 0)};
                btndiv1.Click += new RoutedEventHandler(BtnCl);

                divpanel.Children.Add(btndiv1);

                Canvas strela1 = new Canvas { Width = 10, Height = 10, Margin = new Thickness(105, 0, 85, 0)};
                Line strelaa1 = new Line { X1 = 5, Y1 = 0, X2 = 5, Y2 = 10};
                Line strelaa2 = new Line { X1 = 5, Y1 = 10, X2 = 0, Y2 = 5};
                Line strelaa3 = new Line { X1 = 5, Y1 = 10, X2 = 10, Y2 = 5};
                strela1.Children.Add(strelaa1);
                strela1.Children.Add(strelaa2);
                strela1.Children.Add(strelaa3);

                streladivpanel.Children.Add(strela1);

                Canvas vertline1 = new Canvas { Width = 10, Height = 3600, Margin = new Thickness(0, 0, 200, 0) };
                Line vertlinee1 = new Line { X1 = 10, Y1 = 0, X2 = 10, Y2 = verprom};
                Line vertlinee2 = new Line { X1 = 10, Y1 = verprom, X2 = 1950, Y2 = verprom};
                vertline1.Children.Add(vertlinee1);
                vertline1.Children.Add(vertlinee2);

                verprom -= 300;

                vertdivpanel.Children.Add(vertline1);
            }

            mainstack.Children.Add(streladivpanel);
            mainstack.Children.Add(divpanel);
            mainstack.Children.Add(vertdivpanel);

            int index = 0;
            int verh = 0;
            int left = 0;
            int strverh = 0;

            foreach(DBLib.Division division in listdivs)
            {
                StackPanel strelasubs1 = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(220 * index - left, -650 * index + verh - strverh, 0, 0)};
                StackPanel subspanel1 = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(220 * index - left, -650 * index + verh, 0, 0)};

                index++;

                if (index > 0)
                {
                    strverh = 60;
                }

                if (index > 1)
                {
                    left += 5;
                    verh += 50;
                }

                foreach(DBLib.Subdivision subdiv in listsubs.Where(p => p.DivisionId == division.Id))
                {
                    Button subsbtn1 = new Button { Content = $"{subdiv.Name}", Margin = new Thickness(0, 0, 5, 0), Width = 200};
                    subsbtn1.Click += new RoutedEventHandler(BtnCl);

                    subspanel1.Children.Add(subsbtn1);

                    Canvas strela1 = new Canvas { Width = 10, Height = 10, Margin = new Thickness(105, 0, 85, 0) };
                    Line strelaa1 = new Line { X1 = 5, Y1 = 0, X2 = 5, Y2 = 10 };
                    Line strelaa2 = new Line { X1 = 5, Y1 = 10, X2 = 0, Y2 = 5 };
                    Line strelaa3 = new Line { X1 = 5, Y1 = 10, X2 = 10, Y2 = 5 };
                    strela1.Children.Add(strelaa1);
                    strela1.Children.Add(strelaa2);
                    strela1.Children.Add(strelaa3);

                    strelasubs1.Children.Add(strela1);
                }
                mainstack.Children.Add(strelasubs1);
                mainstack.Children.Add(subspanel1);
            }
            Scroll.Content = mainstack;
        }

        private void BtnCl (object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Данная опция в разработке", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}

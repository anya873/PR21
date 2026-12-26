using System.Windows;
using System.Windows.Controls;
using Documents_Шаповалова.Classes;

namespace Documents_Шаповалова.Pages
{
    public partial class Responsibles : Page
    {
        public Responsibles()
        {
            InitializeComponent();
            CreateUI();
        }

        public void CreateUI()
        {
            parent.Children.Clear();
            foreach (ResponsibleContext r in MainWindow.init.AllResponsibles)
                parent.Children.Add(new Elements.ResponsibleItem(r));
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            MainWindow.init.OpenPages(MainWindow.pages.main);
        }

        private void AddResponsible(object sender, RoutedEventArgs e)
        {
            MainWindow.init.frame.Navigate(new Pages.AddResponsible());
        }
    }
}
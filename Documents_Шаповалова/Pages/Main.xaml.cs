using System.Windows;
using System.Windows.Controls;
using Documents_Шаповалова.Classes;

namespace Documents_Шаповалова.Pages
{
    public partial class Main : Page
    {
        public Main()
        {
            InitializeComponent();
            CreateUI();
        }

        public void CreateUI()
        {
            parent.Children.Clear();
            foreach (DocumentContext document in MainWindow.init.AllDocuments)
                parent.Children.Add(new Elements.Item(document));
        }
        private void OpenResponsibles(object sender, RoutedEventArgs e)
        {
            MainWindow.init.AllResponsibles =
                new ResponsibleContext().AllResponsibles();
            MainWindow.init.OpenPages(MainWindow.pages.responsibles);
        }


        private void Exit(object sender, RoutedEventArgs e)
        {
            MainWindow.init.Close();
        }

        private void AddDocuments(object sender, RoutedEventArgs e)
        {
            MainWindow.init.OpenPages(MainWindow.pages.add);
        }
    }
}
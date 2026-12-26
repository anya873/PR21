using System.Windows;
using System.Windows.Controls;
using Documents_Шаповалова.Classes;

namespace Documents_Шаповалова.Elements
{
    public partial class ResponsibleItem : UserControl
    {
        ResponsibleContext Responsible;

        public ResponsibleItem()
        {
            InitializeComponent();
        }

        public ResponsibleItem(ResponsibleContext responsible)
        {
            InitializeComponent();
            this.Responsible = responsible;

            lId.Content = Responsible.id.ToString();
            lFio.Content = Responsible.fio;
        }

        private void EditResponsible(object sender, RoutedEventArgs e)
        {
            MainWindow.init.frame.Navigate(
                new Pages.AddResponsible(Responsible));
        }

        private void DeleteResponsible(object sender, RoutedEventArgs e)
        {
            // Проверка: если ответственный используется в документах — предупредить
            if (MessageBox.Show(
                    $"Удалить ответственного «{Responsible.fio}»?",
                    "Подтверждение", MessageBoxButton.YesNo,
                    MessageBoxImage.Question) == MessageBoxResult.No)
                return;

            Responsible.Delete();
            MainWindow.init.AllResponsibles =
                new ResponsibleContext().AllResponsibles();
            MainWindow.init.OpenPages(MainWindow.pages.responsibles);
        }
    }
}
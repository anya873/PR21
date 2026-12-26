using Documents_Шаповалова.Classes;
using Documents_Шаповалова.Model;
using System.Windows;
using System.Windows.Controls;

namespace Documents_Шаповалова.Pages
{
    public partial class AddResponsible : Page
    {
        public Responsible Responsible;

        public AddResponsible()
        {
            InitializeComponent();
        }

        public AddResponsible(Responsible responsible)
        {
            InitializeComponent();
            this.Responsible = responsible;

            tb_fio.Text = responsible.fio;
            lTitle.Content = "Изменить ответственного";
            btnSave.Content = "Изменить";
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            MainWindow.init.OpenPages(MainWindow.pages.responsibles);
        }

        private void SaveResponsible(object sender, RoutedEventArgs e)
        {
            if (tb_fio.Text.Length == 0)
            {
                MessageBox.Show("Укажите ФИО");
                return;
            }

            if (Responsible == null)
            {
                ResponsibleContext newR = new ResponsibleContext();
                newR.fio = tb_fio.Text;
                newR.Save();
                MessageBox.Show("Ответственный добавлен");
            }
            else
            {
                ResponsibleContext newR = new ResponsibleContext();
                newR.id = Responsible.id;
                newR.fio = tb_fio.Text;
                newR.Save(true);
                MessageBox.Show("Ответственный изменён");
            }

            MainWindow.init.AllResponsibles =
                new ResponsibleContext().AllResponsibles();
            MainWindow.init.OpenPages(MainWindow.pages.responsibles);
        }
    }
}
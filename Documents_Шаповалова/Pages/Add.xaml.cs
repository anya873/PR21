using Documents_Шаповалова.Classes;
using Documents_Шаповалова.Model;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Documents_Шаповалова.Pages
{
    /// <summary>
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public partial class Add : Page
    {
        public Document Document;
        public string s_src = "";

        public Add()
        {
            InitializeComponent();
            LoadResponsibles();
        }

        public Add(Document document)
        {
            InitializeComponent();
            LoadResponsibles();

            this.Document = document;

            if (!string.IsNullOrEmpty(document.src) && File.Exists(document.src))
            {
                s_src = document.src;
                src.Source = new BitmapImage(new Uri(s_src));
            }

            tb_name.Text = document.name;
            cb_user.SelectedValue = document.user_id;
            tb_id.Text = document.id_document.ToString();
            tb_date.Text = document.date.ToString("dd.MM.yyyy");
            tb_status.SelectedIndex = document.status;
            tb_vector.Text = document.vector;
            btnAdd.Content = "Изменить";
        }

        // Загрузка списка ответственных в ComboBox
        private void LoadResponsibles()
        {
            List<ResponsibleContext> responsibles =
                new ResponsibleContext().AllResponsibles();

            cb_user.ItemsSource = responsibles;
            cb_user.DisplayMemberPath = "fio";
            cb_user.SelectedValuePath = "id";
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            MainWindow.init.OpenPages(MainWindow.pages.main);
        }

        private void SelectImage(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = "c:\\";
            ofd.Filter = "PNG (*.png)|*.png|All files (*.*)|*.*";
            ofd.FilterIndex = 2;
            ofd.ShowDialog();

            if (ofd.FileName != "")
            {
                src.Source = new BitmapImage(new Uri(ofd.FileName));
                s_src = ofd.FileName;
            }
        }

        private void AddDocument(object sender, RoutedEventArgs e)
        {
            if (s_src.Length == 0)
            {
                MessageBox.Show("Выберите изображение");
                return;
            }
            if (tb_name.Text.Length == 0)
            {
                MessageBox.Show("Укажите наименование");
                return;
            }
            if (cb_user.SelectedValue == null)
            {
                MessageBox.Show("Укажите ответственного");
                return;
            }
            if (tb_id.Text.Length == 0)
            {
                MessageBox.Show("Укажите код документа");
                return;
            }
            if (tb_date.Text.Length == 0)
            {
                MessageBox.Show("Укажите дату поступления");
                return;
            }
            if (tb_status.SelectedIndex == -1)
            {
                MessageBox.Show("Укажите статус");
                return;
            }
            if (tb_vector.Text.Length == 0)
            {
                MessageBox.Show("Укажите направление");
                return;
            }

            DateTime newDate;
            if (!DateTime.TryParse(tb_date.Text, out newDate))
            {
                MessageBox.Show("Некорректная дата");
                return;
            }

            int idDoc;
            if (!int.TryParse(tb_id.Text, out idDoc))
            {
                MessageBox.Show("Код документа должен быть числом");
                return;
            }

            int userId = (int)cb_user.SelectedValue;

            if (Document == null)
            {
                DocumentContext newDocument = new DocumentContext();
                newDocument.src = s_src;
                newDocument.name = tb_name.Text;
                newDocument.user_id = userId;
                newDocument.id_document = idDoc;
                newDocument.date = newDate;
                newDocument.status = tb_status.SelectedIndex;
                newDocument.vector = tb_vector.Text;
                newDocument.Save();
                MessageBox.Show("Документ добавлен");
            }
            else
            {
                DocumentContext newDocument = new DocumentContext();
                newDocument.id = Document.id;
                newDocument.src = s_src;
                newDocument.name = tb_name.Text;
                newDocument.user_id = userId;
                newDocument.id_document = idDoc;
                newDocument.date = newDate;
                newDocument.status = tb_status.SelectedIndex;
                newDocument.vector = tb_vector.Text;
                newDocument.Save(true);
                MessageBox.Show("Документ изменён");
            }

            MainWindow.init.AllDocuments = new DocumentContext().AllDocuments();
            MainWindow.init.OpenPages(MainWindow.pages.main);
        }
    }
}
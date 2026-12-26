using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Documents_Шаповалова.Classes;
using Documents_Шаповалова.Model; // ДОБАВЛЕНО для типа Responsible

namespace Documents_Шаповалова.Elements
{
    public partial class Item : UserControl
    {
        DocumentContext Document;

        public Item()
        {
            InitializeComponent();
        }

        public Item(DocumentContext document)
        {
            InitializeComponent();
            this.Document = document;

            if (!string.IsNullOrEmpty(Document.src))
                img.Source = new BitmapImage(new Uri(Document.src));

            // ИСПРАВЛЕНО: создаём ResponsibleContext, а не Responsible
            Responsible resp = new ResponsibleContext()
                .AllResponsibles()
                .FirstOrDefault(r => r.id == Document.user_id);

            string fio = resp != null ? resp.fio : "—";

            lName.Content = Document.name;
            lUser.Content = $"Ответственный: {fio}";
            lCode.Content = $"Код документа: {Document.id_document}";
            lDate.Content = $"Дата поступления: {Document.date:dd.MM.yyyy}";
            lStatus.Content = Document.status == 0
                ? "Статус: входящий"
                : "Статус: исходящий";
            lDirect.Content = "Направление: " + Document.vector;
        }

        private void EditDocument(object sender, RoutedEventArgs e)
        {
            MainWindow.init.frame.Navigate(new Pages.Add(Document));
        }

        private void DeleteDocument(object sender, RoutedEventArgs e)
        {
            Document.Delete();
            MainWindow.init.AllDocuments = new DocumentContext().AllDocuments();
            MainWindow.init.OpenPages(MainWindow.pages.main);
        }
    }
}
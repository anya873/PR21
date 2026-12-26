using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Documents_Шаповалова.Classes;

namespace Documents_Шаповалова
{
    public partial class MainWindow : Window
    {
        public static MainWindow init;

        // Свойство/поле типа List<DocumentContext>,
        // инициализируется результатом метода AllDocuments() у DocumentContext
        public List<DocumentContext> AllDocuments = new DocumentContext().AllDocuments();

        public enum pages
        {
            main,
            add
        }

        public MainWindow()
        {
            InitializeComponent();
            init = this;
            OpenPages(pages.main);
        }

        public void OpenPages(pages _pages)
        {
            if (_pages == pages.main)
                frame.Navigate(new Pages.Main());
            else if (_pages == pages.add)
                frame.Navigate(new Pages.Add());
        }
    }
}
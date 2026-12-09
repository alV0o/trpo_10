using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using trpo10.Classes;

namespace trpo10.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public ObservableCollection<Expense> ExpensesList {  get; set; }
        public ICollectionView ExpensesListView { get; set; }
        public string CategoryFilter { get; set; }
        public MainPage()
        {
            ExpensesList = ExpenseSingleton.Instance.ExpensesList;
            ExpensesListView = CollectionViewSource.GetDefaultView(ExpensesList);
            ExpensesListView.Filter = Filter;
            InitializeComponent();
            DataContext = this;
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPage());
        }

        private void CsvClick(object sender, RoutedEventArgs e)
        {
            CsvExporter csvExporter = new CsvExporter();
            csvExporter.Export(ExpensesList.ToList(), "file1.csv");
            MessageBox.Show("Успешно загружен файл");
        }

        private void JsonClick(object sender, RoutedEventArgs e)
        {
            JsonExporter jsonExporter = new JsonExporter();
            jsonExporter.Export(ExpensesList.ToList(), "file1.json");
            MessageBox.Show("Успешно загружен файл");
        }

        private void FullSumClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Общая сумма = {ExpenseSingleton.Instance.GetFullSum()}");
        }

        public bool Filter(object obj)
        {
            if (obj is not Expense) 
                return false;

            var exp = (Expense)obj;

            if (CategoryFilter != null && !exp.Category.Contains(CategoryFilter, StringComparison.CurrentCultureIgnoreCase))
                return false;
            return true;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ExpensesListView.Refresh();
        }
    }
}

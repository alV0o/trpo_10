using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для AddPage.xaml
    /// </summary>
    public partial class AddPage : Page
    {
        public Expense Expense { get; set; }
        public AddPage()
        {
            Expense = new Expense();
            InitializeComponent();
            DataContext = Expense;
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Expense != null &&
                    Expense.Sum > 0 &&
                    !String.IsNullOrWhiteSpace(Expense.Category) &&
                    !String.IsNullOrWhiteSpace(Expense.Description))
                {
                    ExpenseSingleton.Instance.ExpensesList.Add(Expense);
                    NavigationService.GoBack();
                }
                else
                {
                    MessageBox.Show("Заполните поля");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace trpo10.Classes
{
    public class Expense
    {
        public int Sum { get;set;  }
        public string Category {  get; set; }
        public DateTime Date {  get; set; } = DateTime.Now;
        public string Description {  get; set; }
    }

    public class ExpenseSingleton
    {
        private static readonly ExpenseSingleton _instance = new ExpenseSingleton();
        public static ExpenseSingleton Instance { get { return _instance; } }
        public ObservableCollection<Expense> ExpensesList { get; set; } = new ObservableCollection<Expense>();

        public int GetFullSum()
        {
            int sum = 0;
            foreach (var expense in ExpensesList)
            {
                sum += expense.Sum;
            }
            return sum;
        }
    }
}

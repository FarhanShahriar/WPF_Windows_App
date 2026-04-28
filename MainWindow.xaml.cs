using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TestApp
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<ToDo> Lists { get; set; } = new ObservableCollection<ToDo>();

        public MainWindow()
        {
            InitializeComponent();
            Lists.Add(new ToDo() { Title = "t1", Description = "d1"});
            Lists.Add(new ToDo() { Title = "t2", Description = "uvvuvuvuvvvkjhvkvkvkjvkjkjbbjbljkjhvjgvjcjcjvkhvjcvgggggggggggggggggggggggggggggggggggggggggggggggd2" });
            DataContext = this;
        }

        private void Add_Button_Click(object sender, RoutedEventArgs e)
        {
            CustomDialog customDialog = new CustomDialog(Lists);
            customDialog.ShowDialog();
        }

        private void Edit_Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            ToDo item = btn != null ? btn.Tag as ToDo : null;
            if (item != null)
            {
                CustomDialog customDialog = new CustomDialog(item);
                customDialog.ShowDialog();
            }
        }

        private void Delete_Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            ToDo item = btn != null ? btn.Tag as ToDo : null;
            if (item != null)
            {
                Lists.Remove(item);
            }
        }
    }
}

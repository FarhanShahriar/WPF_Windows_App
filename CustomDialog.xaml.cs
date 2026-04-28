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
using System.Windows.Shapes;

namespace TestApp
{
    
    public partial class CustomDialog : Window
    {
        public ObservableCollection<ToDo> lists;
        private ToDo boundItem;

        public CustomDialog(ToDo existing = null)
        {
            InitializeComponent();

            if (existing != null)
            {
                boundItem = existing;
                txtTitle.Text = existing.Title;
                txtDesc.Text = existing.Description;
            }
        }

        public CustomDialog(ObservableCollection<ToDo> lists)
        {
            this.lists = lists;
            InitializeComponent();
        }

        private void Cancel_Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Add_Button_Click(object sender, RoutedEventArgs e)
        {
            if (boundItem != null)
            {
                boundItem.Title = txtTitle.Text;
                boundItem.Description = txtDesc.Text;
            }
            else
            {
                ToDo toDo = new ToDo();
                toDo.Title = txtTitle.Text;
                toDo.Description = txtDesc.Text;
                lists.Add(toDo);
            }
            this.Close();
        }
    }
}

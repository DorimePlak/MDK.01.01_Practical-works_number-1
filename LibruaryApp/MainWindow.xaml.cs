using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using LibraryApp.ViewModels;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();

            if (FindName("BooksList") is ListView booksList)
            {
                booksList.AddHandler(GridViewColumnHeader.ClickEvent, new RoutedEventHandler(Header_Click));
            }
        }

        private void Header_Click(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is GridViewColumnHeader header &&
                header.Column?.DisplayMemberBinding is Binding binding)
            {
                string propertyName = binding.Path.Path;

                if (DataContext is MainViewModel vm)
                {
                    vm.Sort(propertyName);
                }
            }
        }
    }
}

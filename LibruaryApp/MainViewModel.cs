using LibraryApp.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace LibraryApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Book> _books = new ObservableCollection<Book>();
        private Book? _selectedBook;
        private string _newTitle = "";
        private string _newAuthor = "";
        private string _newYear = "";
        private string _newGenre = "";
        private string _newIsbn = "";
        private string _searchText = "";

        public MainViewModel()
        {
            LoadSampleData();
            AddBookCommand = new RelayCommand(AddBook, _ => !string.IsNullOrWhiteSpace(NewTitle));
            RemoveBookCommand = new RelayCommand(_ => { if (SelectedBook != null) Books.Remove(SelectedBook); }, _ => SelectedBook != null);
            ClearFieldsCommand = new RelayCommand(_ => ClearFields());
        }

        public ObservableCollection<Book> Books
        {
            get => _books;
            set { _books = value; OnPropertyChanged(nameof(Books)); }
        }

        public Book? SelectedBook
        {
            get => _selectedBook;
            set { _selectedBook = value; OnPropertyChanged(nameof(SelectedBook)); FillFields(); }
        }

        public string NewTitle 
        { 
            get => _newTitle; 
            set 
            {
                _newTitle = value; 
                OnPropertyChanged(nameof(NewTitle)); 
            } 
        }

        public string NewAuthor 
        { 
            get => _newAuthor; 
            set 
            { 
                _newAuthor = value; 
                OnPropertyChanged(nameof(NewAuthor)); 
            } 
        }

        public string NewYear 
        { 
            get => _newYear; 
            set 
            { 
                _newYear = value; 
                OnPropertyChanged(nameof(NewYear)); 
            } 
        }

        public string NewGenre 
        { 
            get => _newGenre; 
            set 
            { 
                _newGenre = value; 
                OnPropertyChanged(nameof(NewGenre)); 
            } 
        }

        public string NewIsbn 
        { 
            get => _newIsbn; 
            set
            {
                _newIsbn = value;
                OnPropertyChanged(nameof(NewIsbn));
            } 
        }

        public string SearchText 
        { 
            get => _searchText; 
            set 
            { 
                _searchText = value; 
                OnPropertyChanged(nameof(FilteredBooks)); 
            } 
        }

        public ObservableCollection<Book> FilteredBooks
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText)) return Books;
                var filtered = Books.Where(b =>
                    b.Title.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase) ||
                    b.Author.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase)
                ).ToList();
                return new ObservableCollection<Book>(filtered);
            }
        }

        public ICommand AddBookCommand { get; }
        public ICommand RemoveBookCommand { get; }
        public ICommand ClearFieldsCommand { get; }

        public void Sort(string propertyName)
        {
            var prop = typeof(Book).GetProperty(propertyName);
            if (prop == null) return;
            var sorted = Books.OrderBy(b => prop.GetValue(b)).ToList();
            Books.Clear();
            foreach (var b in sorted) Books.Add(b);
        }

        private void AddBook(object? p)
        {
            if (int.TryParse(NewYear, out int year))
            {
                Books.Add(new Book 
                { 
                    Title = NewTitle, 
                    Author = NewAuthor, 
                    Year = year, 
                    Genre = NewGenre, 
                    ISBN = NewIsbn 
                });
                ClearFields();
            }
        }

        private void FillFields()
        {
            if (SelectedBook == null) return;
            NewTitle = SelectedBook.Title; 
            NewAuthor = SelectedBook.Author;
            NewYear = SelectedBook.Year.ToString(); 
            NewGenre = SelectedBook.Genre; 
            NewIsbn = SelectedBook.ISBN;
        }

        private void ClearFields() 
        { 
            NewTitle = NewAuthor = NewYear = NewGenre = NewIsbn = ""; 
            SelectedBook = null; 
        }

        private void LoadSampleData()
        {
            Books.Add(new Book 
            { 
                Title = "1984", 
                Author = "Оруэлл", 
                Year = 1949, 
                Genre = "Антиутопия", 
                ISBN = "978-5-17" 
            });
            Books.Add(new Book 
            { 
                Title = "Мастер и Маргарита", 
                Author = "Булгаков", 
                Year = 1967, 
                Genre = "Роман", 
                ISBN = "978-5-38" });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

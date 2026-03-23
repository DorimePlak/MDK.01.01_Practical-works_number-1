using System.ComponentModel;

namespace LibraryApp.Models
{
    public class Book : INotifyPropertyChanged
    {
        private string _title = "";
        private string _author = "";
        private int _year;
        private string _genre = "";
        private string _isbn = "";

        public string Title 
        { 
            get => _title; 
            set 
            { 
                _title = value; 
                OnPropertyChanged(nameof(Title)); 
            } 
        }

        public string Author 
        { 
            get => _author; 
            set 
            { 
                _author = value; 
                OnPropertyChanged(nameof(Author)); 
            } 
        }

        public int Year 
        { 
            get => _year; 
            set 
            { 
                _year = value; 
                OnPropertyChanged(nameof(Year)); 
            } 
        }

        public string Genre 
        { 
            get => _genre; 
            set 
            { 
                _genre = value; 
                OnPropertyChanged(nameof(Genre)); 
            } 
        }

        public string ISBN 
        { 
            get => _isbn; 
            set 
            { 
                _isbn = value; 
                OnPropertyChanged(nameof(ISBN)); 
            } 
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

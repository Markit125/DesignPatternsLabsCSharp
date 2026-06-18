using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Bookshelf
{
    public class BookshelfViewModel : INotifyPropertyChanged
    {
        private Book _selectedBook;
        public ObservableCollection<Book> Books { get; set; }

        public Book SelectedBook
        {
            get { return _selectedBook; }
            set
            {
                if (_selectedBook != value)
                {
                    _selectedBook = value;
                    OnPropertyChanged();
                }
            }
        }


        public BookshelfViewModel()
        {
            Books = new ObservableCollection<Book>();

            LoadInitialDemoData();
        }

        private void LoadInitialDemoData()
        {
            Books.Add(new Book
            {
                Title = "Martin Eden",
                Author = "Jack London",
                Year = 1909,
                Price = 393.00m,
            });
            Books.Add(new Book
            {
                Title = "The Picture of Dorian Gray",
                Author = "Oscar Wilde",
                Year = 1890,
                Price = 286.00m,
            });
            Books.Add(new Book
            {
                Title = "The Island of Doctor Moreau",
                Author = "Herbert Wells",
                Year = 1896,
                Price = 339.00m,
            });
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}

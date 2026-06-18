// File: Book.cs
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.ComponentModel.DataAnnotations; // Required for [Key] attribute

namespace Bookshelf
{
    public class Book : INotifyPropertyChanged
    {
        // Id is the primary key for database identification
        [Key]
        public int Id { get; set; } // Settable for EF to populate after saving

        // Private fields to hold the property values
        private string _title;
        private string _author;
        private int _year;
        private decimal _price; // Using decimal for financial values for precision

        // Public properties with getters and setters.
        // Setters call OnPropertyChanged to notify UI of changes.
        public string Title
        {
            get { return _title; }
            set
            {
                if (_title != value) // Check if value actually changed
                {
                    _title = value;
                    OnPropertyChanged(); // Notifies that 'Title' property has changed
                }
            }
        }

        public string Author
        {
            get { return _author; }
            set
            {
                if (_author != value)
                {
                    _author = value;
                    OnPropertyChanged(); // Notifies that 'Author' property has changed
                }
            }
        }

        public int Year // Renamed from PublishYear for consistency with XAML bindings
        {
            get { return _year; }
            set
            {
                if (_year != value)
                {
                    _year = value;
                    OnPropertyChanged(); // Notifies that 'Year' property has changed
                }
            }
        }

        public decimal Price // Changed from float to decimal for accuracy
        {
            get { return _price; }
            set
            {
                if (_price != value)
                {
                    _price = value;
                    OnPropertyChanged(); // Notifies that 'Price' property has changed
                }
            }
        }

        // INotifyPropertyChanged implementation
        public event PropertyChangedEventHandler PropertyChanged;

        // Helper method to raise the PropertyChanged event
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
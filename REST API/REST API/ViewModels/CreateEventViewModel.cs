using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using REST_API.Model;
using REST_API.Services;

namespace REST_API.ViewModels
{
    public class CreateEventViewModel : INotifyPropertyChanged
    {
        private readonly EventService _eventService;

        private string _eventTitle;
        private string _description;
        private string _venue;
        private DateTime _eventDate = DateTime.Now;

        public string EventTitle
        {
            get => _eventTitle;
            set { _eventTitle = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public string Venue
        {
            get => _venue;
            set { _venue = value; OnPropertyChanged(); }
        }

        public DateTime EventDate
        {
            get => _eventDate;
            set { _eventDate = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }

        public CreateEventViewModel()
        {
            _eventService = new EventService();
            SaveCommand = new Command(async () => await SaveEvent());
        }

        private async Task SaveEvent()
        {
            if (string.IsNullOrWhiteSpace(EventTitle))
            {
                await Shell.Current.DisplayAlert("Validation", "Event title is required.", "OK");
                return;
            }

            var newEvent = new Events
            {
                Id = Guid.NewGuid().ToString(),
                EventTitle = EventTitle,
                Description = Description,
                Venue = Venue,
                EventDate = EventDate,
                Status = "Pending",
                IsDeleted = false,
                CreatedAt = DateTime.Now
            };

            await _eventService.CreateEvent(newEvent);
            await Shell.Current.GoToAsync("..");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
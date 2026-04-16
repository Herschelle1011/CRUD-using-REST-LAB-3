using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using REST_API.Model;
using REST_API.Services;

namespace REST_API.ViewModels
{
    [QueryProperty(nameof(EventId), "EventId")]
    public class UpdateEventViewModel : INotifyPropertyChanged
    {
        private readonly EventService _service;

        private string _eventId;
        private string _eventTitle;
        private string _description;
        private DateTime _eventDate = DateTime.Now;
        private string _venue;
        private string _status = "Pending";

        public string EventId
        {
            get => _eventId;
            set
            {
                _eventId = value;
                OnPropertyChanged();
                Task.Run(async () => await LoadEvent(value));
            }
        }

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

        public DateTime EventDate
        {
            get => _eventDate;
            set { _eventDate = value; OnPropertyChanged(); }
        }

        public string Venue
        {
            get => _venue;
            set { _venue = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public ICommand UpdateCommand { get; }
        public ICommand CancelCommand { get; }

        public UpdateEventViewModel()
        {
            _service = new EventService();
            UpdateCommand = new Command(async () => await UpdateEvent());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task LoadEvent(string id)
        {
            var events = await _service.GetEvents();
            var ev = events.FirstOrDefault(e => e.Id == id);
            if (ev != null)
            {
                EventTitle = ev.EventTitle;
                Description = ev.Description;
                Venue = ev.Venue;
                EventDate = ev.EventDate;
                Status = ev.Status;
            }
        }

        private async Task UpdateEvent()
        {
            if (string.IsNullOrWhiteSpace(EventTitle))
            {
                await Shell.Current.DisplayAlert("Validation", "Event title is required.", "OK");
                return;
            }

            var updatedEvent = new Events
            {
                Id = _eventId,
                EventTitle = EventTitle,
                Description = Description,
                EventDate = EventDate,
                Venue = Venue,
                Status = Status,
                IsDeleted = false,
                CreatedAt = DateTime.Now
            };

            await _service.UpdateEvent(_eventId, updatedEvent);
            await Shell.Current.GoToAsync("..");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
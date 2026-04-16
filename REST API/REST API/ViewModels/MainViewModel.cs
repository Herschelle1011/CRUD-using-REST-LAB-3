using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using REST_API.Model;
using REST_API.Services;

namespace REST_API.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly EventService _service;

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); FilterEvents(); }
        }

        private ObservableCollection<Events> _allEvents = new();
        public ObservableCollection<Events> Events { get; set; } = new();
        public ObservableCollection<Events> ArchivedEvents { get; set; } = new();

        public ICommand LoadCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SoftDeleteCommand { get; }
        public ICommand HardDeleteCommand { get; }
        public ICommand RestoreCommand { get; }
        public ICommand GoToCreateCommand { get; }
        public ICommand GoToArchiveCommand { get; }

        public MainViewModel()
        {
            _service = new EventService();
            LoadCommand = new Command(async () => await LoadEvents());
            EditCommand = new Command<Events>(OnEdit);
            SoftDeleteCommand = new Command<Events>(async (ev) => await OnSoftDelete(ev));
            HardDeleteCommand = new Command<Events>(async (ev) => await OnHardDelete(ev));
            RestoreCommand = new Command<Events>(async (ev) => await OnRestore(ev));
            GoToCreateCommand = new Command(async () => await OnCreate());
            GoToArchiveCommand = new Command(async () => await OnGoToArchive());

            MainThread.BeginInvokeOnMainThread(async () => await LoadEvents());
        }

        public async Task LoadEvents()
        {
            var list = await _service.GetEvents();

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                _allEvents.Clear();
                ArchivedEvents.Clear();

                foreach (var item in list)
                {
                    if (item.IsDeleted)
                        ArchivedEvents.Add(item);
                    else
                        _allEvents.Add(item);
                }

                FilterEvents();
            });

            OnPropertyChanged(nameof(ArchivedEvents));
        }

        private void FilterEvents()
        {
            Events.Clear();
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? _allEvents
                : _allEvents.Where(e =>
                    (e.EventTitle?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.Venue?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

            foreach (var item in filtered)
                Events.Add(item);

            OnPropertyChanged(nameof(Events));
        }

        private async void OnEdit(Events ev)
        {
            await Shell.Current.GoToAsync($"{nameof(UpdateView)}?EventId={ev.Id}");
        }

        private async Task OnSoftDelete(Events ev)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Archive Event",
                $"Move '{ev.EventTitle}' to archive?",
                "Archive", "Cancel");
            if (!confirm) return;

            ev.IsDeleted = true;
            await _service.UpdateEvent(ev.Id, ev);
            await LoadEvents();
        }

        private async Task OnHardDelete(Events ev)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Permanent Delete",
                $"Permanently delete '{ev.EventTitle}'? This cannot be undone.",
                "Delete", "Cancel");
            if (!confirm) return;

            await _service.DeleteEvent(ev.Id);
            await LoadEvents();
        }

        private async Task OnRestore(Events ev)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Restore Event",
                $"Restore '{ev.EventTitle}' back to active events?",
                "Restore", "Cancel");
            if (!confirm) return;

            ev.IsDeleted = false;
            await _service.UpdateEvent(ev.Id, ev);
            await LoadEvents();
        }

        private async Task OnCreate()
        {
            await Shell.Current.GoToAsync(nameof(CreateView));
        }

        private async Task OnGoToArchive()
        {
            await Shell.Current.GoToAsync(nameof(ArchiveView));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
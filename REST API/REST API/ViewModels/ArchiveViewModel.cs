using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using REST_API.Model;
using REST_API.Services;

namespace REST_API.ViewModels
{
    public class ArchiveViewModel : INotifyPropertyChanged
    {
        private readonly EventService _service;

        public ObservableCollection<Events> ArchivedEvents { get; set; } = new();

        public ICommand RestoreCommand { get; }
        public ICommand HardDeleteCommand { get; }
        public ICommand LoadCommand { get; }
     


        public ArchiveViewModel()
        {
            _service = new EventService();
            RestoreCommand = new Command<Events>(async (ev) => await OnRestore(ev));
            HardDeleteCommand = new Command<Events>(async (ev) => await OnHardDelete(ev));
            LoadCommand = new Command(async () => await LoadArchived());

        }

        public async Task LoadArchived()
        {
            var list = await _service.GetEvents();

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                ArchivedEvents.Clear();
                foreach (var item in list.Where(e => e.IsDeleted))
                    ArchivedEvents.Add(item);
            });

            OnPropertyChanged(nameof(ArchivedEvents));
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
            await LoadArchived();
        }

        private async Task OnHardDelete(Events ev)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Permanent Delete",
                $"Permanently delete '{ev.EventTitle}'? This cannot be undone.",
                "Delete Forever", "Cancel");
            if (!confirm) return;

            await _service.DeleteEvent(ev.Id);
            await LoadArchived();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
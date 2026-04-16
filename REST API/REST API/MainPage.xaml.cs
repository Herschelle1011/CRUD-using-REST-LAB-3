using REST_API.ViewModels;

namespace REST_API
{
    public partial class MainPage : ContentPage
    {
   

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel();

        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is MainViewModel vm)
                await vm.LoadEvents(); // ✅ Refresh every time you return to this page
        }
    }
}

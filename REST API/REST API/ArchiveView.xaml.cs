using REST_API.ViewModels;

namespace REST_API;

public partial class ArchiveView : ContentPage
{
	public ArchiveView()
	{
		InitializeComponent();
        BindingContext = new ArchiveViewModel();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ArchiveViewModel vm)
            await vm.LoadArchived(); 
    }
}
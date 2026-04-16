namespace REST_API;

public partial class CreateView : ContentPage
{
	public CreateView()
	{
        InitializeComponent();
	}
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

}
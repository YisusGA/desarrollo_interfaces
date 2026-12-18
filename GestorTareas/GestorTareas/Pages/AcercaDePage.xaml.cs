namespace GestorTareas.Pages;

public partial class AcercaDePage : ContentPage
{
	public AcercaDePage()
	{
		InitializeComponent();
	}

    private async void OnAtrasClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
namespace SaveStuff;

public partial class MainPage : ContentPage
{


    public MainPage()
    {
        InitializeComponent();
    }


    private void Save_OnClicked(object sender, EventArgs e)
    {
        Preferences.Set("UserName", txtInput.Text);
    }

    private void Read_OnClicked(object sender, EventArgs e)
    {
        txtInput.Text = Preferences.Get("UserName", "Oopsies");
    }

    private void Clear_OnClicked(object sender, EventArgs e)
    {
        txtInput.Text = String.Empty;
    }
}
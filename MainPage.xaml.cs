namespace GrpcMobileClient
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private readonly GrpcRepository _repos;
        public MainPage(GrpcRepository repos)
        {
            _repos = repos;
            InitializeComponent();
        }

        private async void OnCounterClicked(object sender, EventArgs e)
        {
            count++;
            var res = await _repos.ExecuteClientStreaming();
            await DisplayAlert("GrpcService Работает!", $"Result: {res.Msg} with {res.Flag} from server","Отмена");
            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }

}

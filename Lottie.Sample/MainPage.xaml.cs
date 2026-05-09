using System.Diagnostics;

namespace Lottie.Sample
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
        private void AnimationView_OnAnimationLoaded(object sender, object e)
        {

        }

        private void AnimationView_OnFailure(object sender, Exception e)
        {
            Trace.WriteLine(e.Message);
        }
    }
}

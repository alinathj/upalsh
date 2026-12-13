using System.Windows;

namespace ShoeStoreApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Pages.AuthPage());
        }

        private void MainFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            if (e.Content is System.Windows.Controls.Page page && !string.IsNullOrEmpty(page.Title))
            {
                this.Title = page.Title;
            }
            else
            {
                this.Title = "ООО Обувь";
            }
        }
    }
}
using Supermarket.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace Supermarket
{
    public sealed partial class MainPage : Page
    {
        // Khai báo ViewModel để dùng x:Bind (Strongly typed)
        public MainViewModel ViewModel { get; }

        public MainPage()
        {
            this.InitializeComponent();
            
            // Khởi tạo ViewModel
            ViewModel = new MainViewModel();
            
            // Gán vào DataContext để hệ thống Binding hoạt động
            this.DataContext = ViewModel;
        }
    }
}
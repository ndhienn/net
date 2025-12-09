using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Supermarket.DataContracts; // Kết nối với DataContract ở đây
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Supermarket.ViewModels
{
    // Phải là partial class để toolkit tự sinh code
    public partial class MainViewModel : ObservableObject
    {
        // ObservableCollection giúp giao diện tự cập nhật khi list thay đổi (thêm/xóa)
        [ObservableProperty]
        private ObservableCollection<Product> products;

        public MainViewModel()
        {
            Products = new ObservableCollection<Product>();
            // Gọi hàm load dữ liệu khi khởi tạo (hoặc gọi qua Command)
            _ = LoadDataAsync();
        }

        [RelayCommand] // Biến hàm này thành Command để bind vào Button
        public async Task LoadDataAsync()
        {
            // GIẢ LẬP: Sau này đoạn này sẽ gọi API tới Supermarket.Server
            // var list = await _httpClient.GetFromJsonAsync<List<Product>>("api/products");
            
            await Task.Delay(1000); // Giả vờ đợi server

            Products.Clear();
            Products.Add(new Product { Name = "Táo Envy", Price = 150000 });
            Products.Add(new Product { Name = "Bánh Mì", Price = 5000 });
            Products.Add(new Product { Name = "Sữa Tươi", Price = 32000 });
        }
    }
}
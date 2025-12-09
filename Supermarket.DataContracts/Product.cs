namespace Supermarket.DataContracts;

public class Product
{
    public int Id { get; set; } // Mã sản phẩm
    public string Name { get; set; } = string.Empty; // Tên sản phẩm
    public string Category { get; set; } = string.Empty; // Danh mục (VD: Đồ uống, Đồ ăn)
    public decimal Price { get; set; } // Giá tiền
}
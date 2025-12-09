using Microsoft.AspNetCore.Mvc;
using Supermarket.DataContracts; // Sử dụng Model từ thư mục Shared

namespace Supermarket.Server.Controllers;

[ApiController]
[Route("api/[controller]")] // Đường dẫn API sẽ là: api/products
public class ProductsController : ControllerBase
{
    // Giả lập Database bằng một danh sách tạm (Lưu trên RAM)
    // Khi bạn tắt Server, dữ liệu này sẽ mất (Bài sau ta sẽ nối Database thật)
    private static List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Coca Cola", Category = "Đồ uống", Price = 10000 },
        new Product { Id = 2, Name = "Bánh mỳ", Category = "Thực phẩm", Price = 5000 }
    };

    // 1. Lấy tất cả sản phẩm (GET: api/products)
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        return Ok(_products);
    }

    // 2. Lấy sản phẩm theo ID (GET: api/products/1)
    [HttpGet("{id}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound("Không tìm thấy sản phẩm này");
        }
        return Ok(product);
    }

    // 3. Thêm sản phẩm mới (POST: api/products)
    [HttpPost]
    public ActionResult<Product> Create([FromBody] Product newProduct)
    {
        // Tự động tạo ID mới (Lấy ID lớn nhất + 1)
        int newId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        newProduct.Id = newId;

        _products.Add(newProduct);

        // Trả về mã 201 Created và đường dẫn để xem sản phẩm vừa tạo
        return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
    }

    // 4. Xóa sản phẩm (DELETE: api/products/1)
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        _products.Remove(product);
        return NoContent(); // Xóa thành công, không cần trả về dữ liệu gì
    }
}

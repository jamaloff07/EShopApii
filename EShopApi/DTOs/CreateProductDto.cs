namespace EShopApi.DTOs;

public class CreateProductDto
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int CategoryId { get; set; }
}

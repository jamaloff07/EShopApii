namespace EShopApi.DTOs
{
    public class CategoryWithProductsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<CreateProductDto> Products { get; set; } = new();
    }
}

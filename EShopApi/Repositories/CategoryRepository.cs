using EShopApi.Context;
using EShopApi.DTOs;
using EShopApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace EShopApi.Repositories;

public class CategoryRepository : BaseRepository<Category>
{
    public CategoryRepository(EShopApiDbContext context) : base(context)
    {
    }

    public async Task<List<CategoryWithProductsDto>> GetAllCategoriesWithProductAsync()
    {
        var data = await (
            from c in _context.Categories.AsNoTracking()
            join p in _context.Products.AsNoTracking()
                on c.Id equals p.CategoryId into cp
            where !c.IsDeleted
            select new CategoryWithProductsDto
            {
                Id = c.Id,
                Name = c.Name,
                Products = cp
                    .Where(x => !x.IsDeleted)
                    .Select(x => new CreateProductDto
                    {
                        Name = x.Name,
                        Price = x.Price,
                        CategoryId = x.CategoryId
                    })
                    .ToList()
            }
        ).ToListAsync();

        return data;
    }



}

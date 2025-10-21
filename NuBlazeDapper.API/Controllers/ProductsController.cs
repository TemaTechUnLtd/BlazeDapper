using BlazeDapper.DAL;
using BlazeDapper.MODELS;
using BlazeDapper.MODELS.DAL;
using Microsoft.AspNetCore.Mvc;
using NuBlazeDapper.API.Services;

namespace NuBlazeDapper.API.Controllers
{
    [Route("api/[controller]")]
    public class ProductsController : BaseEntityController<Product>
    {
        public ProductsController(ITheRepository repository, EntityMetadataService metadataService)
            : base(repository, metadataService)
        {
        }

        protected override async Task<PagedResultSet<List<Product>>> GetEntityCollection(PagedDataRequest request)
        {
            return await Repository.GetProducts(request);
        }
    }
}

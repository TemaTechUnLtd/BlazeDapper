using BlazeDapper.DAL;
using BlazeDapper.MODELS;
using BlazeDapper.MODELS.DAL;
using Microsoft.AspNetCore.Mvc;
using NuBlazeDapper.API.Services;

namespace NuBlazeDapper.API.Controllers
{
    [Route("api/[controller]")]
    public class SuppliersController : BaseEntityController<Supplier>
    {
        public SuppliersController(ITheRepository repository, EntityMetadataService metadataService)
            : base(repository, metadataService)
        {
        }

        protected override async Task<PagedResultSet<List<Supplier>>> GetEntityCollection(PagedDataRequest request)
        {
            return await Repository.GetSuppliers(request);
        }
    }
}

using BlazeDapper.DAL;
using BlazeDapper.MODELS;
using BlazeDapper.MODELS.DAL;
using Microsoft.AspNetCore.Mvc;
using NuBlazeDapper.API.Services;

namespace NuBlazeDapper.API.Controllers
{
    [Route("api/[controller]")]
    public class CustomersController : BaseEntityController<Customer>
    {
        public CustomersController(ITheRepository repository, EntityMetadataService metadataService)
            : base(repository, metadataService)
        {
        }

        protected override async Task<PagedResultSet<List<Customer>>> GetEntityCollection(PagedDataRequest request)
        {
            return await Repository.GetCustomers(request);
        }
    }
}

using BlazeDapper.DAL;
using BlazeDapper.MODELS;
using BlazeDapper.MODELS.DAL;
using Microsoft.AspNetCore.Mvc;
using NuBlazeDapper.API.Services;

namespace NuBlazeDapper.API.Controllers
{
    [Route("api/[controller]")]
    public class OrderItemsController : BaseEntityController<OrderItem>
    {
        public OrderItemsController(ITheRepository repository, EntityMetadataService metadataService)
            : base(repository, metadataService)
        {
        }

        protected override async Task<PagedResultSet<List<OrderItem>>> GetEntityCollection(PagedDataRequest request)
        {
            return await Repository.GetOrderItems(request);
        }
    }
}

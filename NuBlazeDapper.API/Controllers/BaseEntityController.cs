using BlazeDapper.DAL;
using BlazeDapper.MODELS.DAL;
using Microsoft.AspNetCore.Mvc;
using NuBlazeDapper.API.DTOs;
using NuBlazeDapper.API.Services;

namespace NuBlazeDapper.API.Controllers
{
    [ApiController]
    public abstract class BaseEntityController<T> : ControllerBase where T : class
    {
        protected readonly ITheRepository Repository;
        protected readonly EntityMetadataService MetadataService;

        protected BaseEntityController(ITheRepository repository, EntityMetadataService metadataService)
        {
            Repository = repository;
            MetadataService = metadataService;
        }

        [HttpGet("metadata")]
        public ActionResult<ColumnMetadataDto[]> GetMetadata()
        {
            try
            {
                var metadata = MetadataService.GetMetadata<T>();
                return Ok(metadata);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to retrieve metadata", details = ex.Message });
            }
        }

        [HttpPost("search")]
        public async Task<ActionResult<PagedResultSetDto<List<T>>>> Search([FromBody] PagedDataRequestDto request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new { error = "Request cannot be null" });
                }

                var pagedRequest = DtoMapper.ToPagedDataRequest(request);
                var result = await GetEntityCollection(pagedRequest);
                var dto = DtoMapper.ToPagedResultSetDto(result);

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to search entities", details = ex.Message });
            }
        }

        protected abstract Task<PagedResultSet<List<T>>> GetEntityCollection(PagedDataRequest request);
    }
}

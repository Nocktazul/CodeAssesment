using CodeAssessment.API.Interfaces;
using CodeAssessment.Database.Interfaces;
using CodeAssessment.Database.Utils;
using CodeAssessment.Lib.BaseInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeAssessment.API.Controllers
{
    public class CRUDController<TService, TCreateVm, TUpdateVm, TDto, TEntity>(TService service) : ControllerBase
        where TService: class, IServiceCRUD<TDto, TEntity>
        where TCreateVm : class, IMapToDto<TDto>
        where TUpdateVm : class, IMapToDto<TDto>
        where TDto : class, IMapFromEntity<TDto, TEntity>, IMapToEntity<TEntity>, IId
        where TEntity : class
    {
        protected readonly TService _service = service;

        [HttpGet("")]
        public async Task<List<TDto>> GetAsync(CancellationToken cancellationToken)
        {
            return await this._service.GetAsync(cancellationToken);
        }

        [HttpGet("{id}")]
        public async Task<OperationResult<TDto>> GetByIdAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            return await this._service.GetByIdAsync(id, cancellationToken);
        }


        [HttpPost("")]
        public async Task<ActionResult<OperationResult>> PostAsync([FromBody] TCreateVm vmItem, CancellationToken cancellationToken)
        {
            var result = await this._service.CreateAsync(vmItem.MapToDto(), cancellationToken);
            return this.HandleOperationResultAsync<OperationResult>(result);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<OperationResult>> PutAsync([FromRoute] int id, [FromBody] TUpdateVm vmItem, CancellationToken cancellationToken)
        {
            var dto = vmItem.MapToDto();
            dto.Id = id;

            var result = await this._service.UpdateAsync(dto, cancellationToken);
            return this.HandleOperationResultAsync<OperationResult>(result);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<OperationResult>> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await this._service.DeleteAsync(id, cancellationToken);
            return this.HandleOperationResultAsync<OperationResult>(result);
        }

        protected ActionResult<T> HandleOperationResultAsync<T>(OperationResult operationResult)
        {
            if (operationResult.Success)
            {
                return this.Ok(operationResult);
            }

            return this.BadRequest(operationResult);
        }
    }
}

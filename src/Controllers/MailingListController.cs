using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using src.Modules.ViewModels.Newsletter.Mailing.Write;
using src.Services.Interfaces.Newsletter;

namespace src.Controllers.Newsletter.Mailing
{
    [ApiController]
    [Route("newsletter/mailing-lists")]
    public sealed class MailingListController(IMailingListService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await service.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var result = await service.GetByIdAsync(id, ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateMailingListFormModel form,
            CancellationToken ct)
        {
            var id = await service.CreateAsync(form, ct);
            var result = await service.GetByIdAsync(id, ct);
            return CreatedAtAction(nameof(GetById), new { id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateMailingListFormModel form,
            CancellationToken ct)
        {
            await service.UpdateAsync(id, form, ct);
            var result = await service.GetByIdAsync(id, ct);
            return Ok(new { message = "MailingList atualizada com sucesso.", data = result });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await service.DeleteAsync(id, ct);
            return Ok(new { message = "MailingList removida com sucesso." });
        }
    }
}
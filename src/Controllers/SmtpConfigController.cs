using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using src.Modules.ViewModels.Newsletter.SmtpConfig.Write;
using src.Services.Interfaces.Newsletter;

namespace src.Controllers
{
    [ApiController]
    [Route("newsletter/smtp-configs")]
    public sealed class SmtpConfigController(ISmtpConfigService service) : ControllerBase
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
            [FromBody] CreateSmtpConfigFormModel form,
            CancellationToken ct)
        {
            var id = await service.CreateAsync(form, ct);
            var result  = await service.GetByIdAsync(id, ct);
            return CreatedAtAction(nameof(GetById), new { id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateSmtpConfigFormModel form,
            CancellationToken ct)
        {

            await service.UpdateAsync(id, form, ct);
            return Ok(new { message = "Configuração SMTP atualizada com sucesso." });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await service.DeleteAsync(id, ct);
            return Ok(new { message = "Configuração SMTP removida com sucesso." });
        }
    }
}
using IPIC.Application.Qr.GetMyQr;
using IPIC.Domain.Rules;
using IPIC.WebAPI.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/qr")]
[Authorize(Roles = RoleNames.Alumno)]
public sealed class QrController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyQr(CancellationToken ct) =>
        Ok(await sender.Send(new GetMyQrQuery(User.StudentId()), ct));
}

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ToyotaAxle.Web.Data;
using ToyotaAxle.Web.Models;

namespace ToyotaAxle.Web.Controllers;

public sealed class HomeController(ToyotaAxleRepository repository) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await repository.GetSearchIndexAsync(cancellationToken));

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}

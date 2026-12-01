using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ToyotaAxle.Web.Data;
using ToyotaAxle.Web.Models;

namespace ToyotaAxle.Web.Controllers;

public sealed class AxlesController(ToyotaAxleRepository repository) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? modelId, string? seriesCode, int? axleTypeId, int? studPatternId, CancellationToken cancellationToken)
    {
        var filter = new AxleFilter { ModelId = modelId, SeriesCode = seriesCode, AxleTypeId = axleTypeId, StudPatternId = studPatternId };
        var axles = await repository.GetAxlesAsync(filter, cancellationToken);
        var description = modelId is > 0 ? "Model filter" :
            !string.IsNullOrWhiteSpace(seriesCode) ? $"Differential series {seriesCode}" :
            axleTypeId is > 0 ? "Axle type filter" : studPatternId is > 0 ? "Stud pattern filter" : "All axles";
        return View(new AxleListViewModel { Axles = axles, FilterDescription = description });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        AxleEditInput model;
        if (id is null)
        {
            model = new AxleEditInput();
        }
        else
        {
            var axle = await repository.GetAxleAsync(id.Value, cancellationToken);
            if (axle is null)
                return NotFound();
            model = new AxleEditInput
            {
                AxleId = axle.AxleId,
                ModelId = axle.ModelId,
                ModelCode = axle.ModelCode,
                AxleCodes = string.Join(", ", axle.Codes.Select(code => code.Code)),
                AxleTypeId = axle.AxleTypeId,
                StudPatternId = axle.StudPatternId,
                Width = axle.Width,
                BrakeTypeId = axle.BrakeTypeId,
                CaliperInfo = axle.CaliperInfo,
                Comments = axle.Comments,
                CreatedByDisplay = $"Created by {axle.CreatedByName} on {axle.CreatedDateText ?? "unknown date"}",
                UpdatedByDisplay = axle.UpdatedByName is null
                    ? null
                    : $"Last updated by {axle.UpdatedByName} on {axle.UpdatedDateText ?? "unknown date"}"
            };
        }
        await PopulateListsAsync(model, cancellationToken);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AxleEditInput model, CancellationToken cancellationToken)
    {
        if ((model.AxleCodes ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Any(code => code.Length > 30))
            ModelState.AddModelError(nameof(model.AxleCodes), "Each axle code must be 30 characters or fewer.");
        if (ModelState.IsValid && !await repository.AreValidLookupValuesAsync(model, cancellationToken))
            ModelState.AddModelError(string.Empty, "Select valid values for all lookup fields.");
        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(model, cancellationToken);
            return View(model);
        }

        try
        {
            var userId = int.Parse(User.FindFirst("user_id")!.Value, System.Globalization.CultureInfo.InvariantCulture);
            await repository.SaveAxleAsync(model, userId, cancellationToken);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateListsAsync(AxleEditInput model, CancellationToken cancellationToken)
    {
        ViewBag.Models = new SelectList(await repository.GetModelsAsync(cancellationToken), "Id", "Name", model.ModelId);
        ViewBag.AxleTypes = new SelectList(await repository.GetAxleTypesAsync(cancellationToken), "Id", "Name", model.AxleTypeId);
        ViewBag.StudPatterns = new SelectList(await repository.GetStudPatternsAsync(cancellationToken), "Id", "Name", model.StudPatternId);
        ViewBag.BrakeTypes = new SelectList(await repository.GetBrakeTypesAsync(cancellationToken), "Id", "Name", model.BrakeTypeId);
    }
}

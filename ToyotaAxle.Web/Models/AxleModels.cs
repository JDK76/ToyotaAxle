using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ToyotaAxle.Web.Models;

public sealed class LookupItem
{
    public int Id { get; init; }
    public string? Code { get; init; }
    public string Name { get; init; } = "";
    public int Count { get; init; }
}

public sealed class AxleSummary
{
    public int AxleId { get; init; }
    public int ModelId { get; init; }
    public int StudPatternId { get; init; }
    public int BrakeTypeId { get; init; }
    public string ModelDescription { get; init; } = "";
    public string ModelCode { get; init; } = "";
    public string AxleTypeDescription { get; init; } = "";
    public int AxleTypeId { get; init; }
    public string StudPatternDescription { get; init; } = "";
    public int Width { get; init; }
    public string BrakeTypeDescription { get; init; } = "";
    public string? CaliperInfo { get; init; }
    public string? Comments { get; init; }
    public string CreatedByName { get; init; } = "";
    public string? CreatedDateText { get; init; }
    public string? UpdatedByName { get; init; }
    public string? UpdatedDateText { get; init; }
    public List<AxleCodeDetail> Codes { get; set; } = [];
}

public sealed class AxleCodeDetail
{
    public string Code { get; init; } = "";
    public decimal? CwDiameter { get; init; }
    public string? Units { get; init; }
    public decimal? Ratio { get; init; }
    public int? PinionCount { get; init; }
    public string? LsdTypeDescription { get; init; }
}

public sealed class AxleEditInput
{
    public int? AxleId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int ModelId { get; set; }

    [StringLength(6)]
    public string? ModelCode { get; set; }

    [StringLength(500)]
    public string? AxleCodes { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int AxleTypeId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int StudPatternId { get; set; }

    [Range(0, 9999)]
    public int Width { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int BrakeTypeId { get; set; }

    [StringLength(500)]
    public string? CaliperInfo { get; set; }

    [StringLength(4000)]
    public string? Comments { get; set; }

    [BindNever]
    public string? CreatedByDisplay { get; set; }

    [BindNever]
    public string? UpdatedByDisplay { get; set; }
}

public sealed class AxleFilter
{
    public int? ModelId { get; init; }
    public string? SeriesCode { get; init; }
    public int? AxleTypeId { get; init; }
    public int? StudPatternId { get; init; }
}

public sealed class SearchIndexViewModel
{
    public IReadOnlyList<LookupItem> Models { get; init; } = [];
    public IReadOnlyList<LookupItem> Series { get; init; } = [];
    public IReadOnlyList<LookupItem> AxleTypes { get; init; } = [];
    public IReadOnlyList<LookupItem> StudPatterns { get; init; } = [];
}

public sealed class AxleListViewModel
{
    public IReadOnlyList<AxleSummary> Axles { get; init; } = [];
    public string FilterDescription { get; init; } = "All axles";
}

public sealed class LoginInput
{
    [Required, StringLength(100)]
    public string UserName { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public sealed class ApplicationUser
{
    public int Id { get; init; }
    public string UserName { get; init; } = "";
    public string PasswordHash { get; init; } = "";
    public int FailedLoginCount { get; init; }
    public DateTime? LockoutUntilUtc { get; init; }
}

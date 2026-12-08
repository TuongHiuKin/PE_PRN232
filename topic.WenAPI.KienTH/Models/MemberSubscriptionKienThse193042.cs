using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace SCMS.WenAPI.KienTH.Models;

public partial class MemberSubscriptionKienThse193042
{
    [Key]
    public int MemberSubscriptionKienThse193042id { get; set; }

    public string MemberName { get; set; } = null!;

    public string? PackageType { get; set; }

    public string? TrainingGoal { get; set; }

    public decimal? PricePaid { get; set; }

    public string? SubscriptionCode { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public string? BenefitInfo { get; set; }

    public int? Status { get; set; }

    public DateTime? RegisteredDate { get; set; }

    public DateTime? UpdateAt { get; set; }

    public int? MembershipPackageKienThse193042id { get; set; }

    public bool? IsActive { get; set; }
    public virtual MembershipPackageKienThse193042? MembershipPackageKienThse193042 { get; set; }
}

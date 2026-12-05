using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SCMS.WenAPI.KienTH.Models;

public partial class MembershipPackageKienThse193042
{
    public int MembershipPackageKienThse193042id { get; set; }

    public string PackageName { get; set; } = null!;

    public string? Description { get; set; }

    public int? Status { get; set; }

    public DateTime? PublishDate { get; set; }

    [JsonIgnore]
    public virtual ICollection<MemberSubscriptionKienThse193042> MemberSubscriptionKienThse193042s { get; set; } = new List<MemberSubscriptionKienThse193042>();
}

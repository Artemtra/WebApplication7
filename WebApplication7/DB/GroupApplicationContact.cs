using System;
using System.Collections.Generic;

namespace WebApplication7.DB;

public partial class GroupApplicationContact
{
    public int Id { get; set; }

    public int? ApplicationId { get; set; }

    public string? ContactName { get; set; }

    public string? ContactEmail { get; set; }

    public string ContactPhone { get; set; } = null!;

    public string Organization { get; set; } = null!;

    public virtual Application? Application { get; set; }
}

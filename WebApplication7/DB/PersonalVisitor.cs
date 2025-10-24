using System;
using System.Collections.Generic;

namespace WebApplication7.DB;

public partial class PersonalVisitor
{
    public int Id { get; set; }

    public int? ApplicationId { get; set; }

    public string? LastName { get; set; }

    public string? FirstName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public byte[] Organization { get; set; } = null!;

    public DateOnly? BirthDate { get; set; }

    public string? PassportSeries { get; set; }

    public string? PassportNumber { get; set; }

    public virtual Application? Application { get; set; }
}

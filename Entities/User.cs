using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Presnekov_Losev_pr.Entities;

public partial class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int RoleId { get; set; }

    [NotMapped]
    public string FullName => string.Join(" ", new[] { LastName, FirstName, MiddleName }.Where(x => !string.IsNullOrWhiteSpace(x)));

    public virtual UserRole Role { get; set; } = null!;
    [JsonIgnore]

    public virtual ICollection<ScheduledAppointment> ScheduledAppointments { get; set; } = new List<ScheduledAppointment>();
}

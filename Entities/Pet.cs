using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Presnekov_Losev_pr.Entities;

public partial class Pet
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public string Breed { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public string Name { get; set; } = null!;

    public int? OwnerId { get; set; }

    public virtual PetOwner? Owner { get; set; }
    [JsonIgnore]

    public virtual ICollection<ScheduledAppointment> ScheduledAppointments { get; set; } = new List<ScheduledAppointment>();
}

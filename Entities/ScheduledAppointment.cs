using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Presnekov_Losev_pr.Entities;

public partial class ScheduledAppointment
{
    public int Id { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public DateTime AppointmentTimestamp { get; set; }

    public int UserId { get; set; }

    public int PetId { get; set; }

    public int ServiceId { get; set; }
    [JsonIgnore]

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Pet Pet { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

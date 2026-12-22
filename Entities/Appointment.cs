using System;
using System.Collections.Generic;

namespace Presnekov_Losev_pr.Entities;

public partial class Appointment
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public string Diagnosis { get; set; } = null!;

    public string? Complains { get; set; }

    public float Temperature { get; set; }

    public string TemperatureUnits { get; set; } = null!;

    public float Weight { get; set; }

    public string WeightUnits { get; set; } = null!;

    public virtual ScheduledAppointment Schedule { get; set; } = null!;
}

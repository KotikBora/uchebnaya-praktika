using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Presnekov_Losev_pr.Entities;

public partial class PetOwner
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string PassportSeries { get; set; } = null!;

    public string PassportNumber { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string? Adress { get; set; }

    [NotMapped]
    public string FullName => string.Join(" ", new[] { LastName, FirstName, MiddleName }.Where(x => !string.IsNullOrWhiteSpace(x)));

    [JsonIgnore]
    public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();
}

using System;
using System.Collections.Generic;

namespace Clinic.Models;

public partial class Appointment
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public DateOnly VisitDate { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public virtual Patient Patient { get; set; } = null!;
}

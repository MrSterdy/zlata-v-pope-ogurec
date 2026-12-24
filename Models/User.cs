using System;
using System.Collections.Generic;

namespace Clinic.Models;

public partial class User
{
    public int Id { get; set; }
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? FullName { get; set; }
}

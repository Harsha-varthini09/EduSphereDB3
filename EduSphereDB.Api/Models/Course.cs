using System;
using System.Collections.Generic;

namespace EduSphereDB.Api.Models;

public partial class Course
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int Credits { get; set; }

    public int TeacherId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Account Teacher { get; set; } = null!;
}

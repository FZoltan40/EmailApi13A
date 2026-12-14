using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SendMailApi.Models;

public partial class Email
{
    public Guid Id { get; set; }
    [Required]

    public string? ToEmail { get; set; }
    [Required]

    public string? Subject { get; set; }
    [Required]

    public string? Body { get; set; }

    public DateTime? RegTime { get; set; }
}

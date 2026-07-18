using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

public partial class Customer:Person
{ 

    [StringLength(300)]
    public string? Notes { get; set; }
}

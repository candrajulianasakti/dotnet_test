// using System;

namespace API_test.Entities;

public class AppUser
{  
    public string Id { get; set; } = Guid.NewGuid().ToString();  // ketik prop untuk mempercepat pembuatan variable class

    public string? DisplayName { get; set; } // string? = enable to null

    public required string EmailAddress { get; set; }
}

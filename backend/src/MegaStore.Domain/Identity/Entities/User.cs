using MegaStore.Domain.Common;

namespace MegaStore.Domain.Identity.Entities;

public class User : EntityBase
{
    public required string Name {get; set; }
    public required string Email {get; set; }
    public required string NormalizedEmail {get; set;}
    public required string PasswordHash {get; set; }
} 
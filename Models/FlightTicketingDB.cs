using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightTicketingSystem.Models;
public class FlightTicketingDBDB(DbContextOptions options) : DbContext(options)
{
    // DB Sets
    public DbSet<Users> Users { get; set; }

}

// Entity Classes ------------------------------------------------------------

public class Users
{
    // Primary Key
    [Key]
    public int UserID { get; set; }

    // Core Login Info
    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [MaxLength(500)]
    public string PasswordHash { get; set; }

    // Role (Admin, Staff, Customer)
    [Required]
    public int RoleID { get; set; }

    // Login Security
    [Required]
    public int FailedAttempts { get; set; } = 0;

    [Required]
    public bool IsBlocked { get; set; } = false;

    public DateTime? LastLoginDate { get; set; }

    // Email Verification
    [Required]
    public bool IsEmailVerified { get; set; } = false;

    [MaxLength(10)]
    public string EmailOTP { get; set; }

    public DateTime? OTPExpiry { get; set; }

    // Password Recovery
    [MaxLength(100)]
    public string RecoveryCode { get; set; }

    public DateTime? RecoveryExpiry { get; set; }

    // Profile Info
    [MaxLength(150)]
    public string FullName { get; set; }

    [MaxLength(20)]
    public string Phone { get; set; }

    [MaxLength(300)]
    public string ProfilePhotoPath { get; set; }

    // System Fields
    [Required]
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime? UpdatedDate { get; set; }
}

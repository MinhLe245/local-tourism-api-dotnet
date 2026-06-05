using LocalTourism.Domain.Common;
using LocalTourism.Domain.Entities;
using System.ComponentModel.DataAnnotations;

public class BusinessProfile : BaseEntity
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    [MaxLength(255)]
    public string BusinessName { get; set; } = null!;

    [MaxLength(500)]
    public string Address { get; set; } = null!;

    [MaxLength(50)]
    public string TaxCode { get; set; } = null!;
    public string TaxCodeImage { get; set; } = null!;

    [MaxLength(12), MinLength(12)]
    public string OwnerID { get; set; } = null!;

    public string Description { get; set; } = string.Empty;
    public string? BusinessAvatar { get; set; }
    public string? ImageGallery { get; set; } // Anh gioi thieu
    public string? Video { get; set; }
    public DateTime? DeactivatedAt { get; set; } // Cho phep null neu chua bi khoa

    // Liên kết
    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    public virtual BusinessBank BusinessBank { get; set; } = null!;
    public virtual BussinessWallet BussinessWallets { get; set; } = null!;
    public virtual ICollection<AdminWallet> AdminTransactions { get; set; } = new List<AdminWallet>();

}
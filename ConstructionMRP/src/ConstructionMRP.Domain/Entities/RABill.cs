using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.Domain.Entities;

public class RABill : BaseEntity
{
    public Guid ProjectId { get; set; }
    public Guid SubcontractorId { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public DateTime BillDate { get; set; }
    public DateTime PeriodFrom { get; set; }
    public DateTime PeriodTo { get; set; }
    public decimal GrossBillValue { get; set; }
    public decimal PreviousBillGross { get; set; }
    public decimal NetCurrentBill { get; set; }
    public decimal RetentionPct { get; set; }
    public decimal RetentionAmount { get; set; }
    public decimal TDSRate { get; set; }
    public decimal TDSAmount { get; set; }
    public decimal MaterialRecoveryAmount { get; set; }
    public decimal OtherDeductionsAmount { get; set; }
    public string? OtherDeductionsDescription { get; set; }
    public decimal PriceVariationAmount { get; set; }
    public decimal NetPayable { get; set; }
    public RABillStatus Status { get; set; } = RABillStatus.Draft;
    public string? Remarks { get; set; }

    // Navigation
    public Project Project { get; set; } = null!;
    public Subcontractor Subcontractor { get; set; } = null!;
    public ICollection<RABillLineItem> LineItems { get; set; } = new List<RABillLineItem>();
    public ICollection<RABillPayment> Payments { get; set; } = new List<RABillPayment>();
    public ICollection<RetentionLedger> RetentionLedgerEntries { get; set; } = new List<RetentionLedger>();
}

public class RABillLineItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RABillId { get; set; }
    public Guid BOQItemId { get; set; }
    public decimal PreviousCumulativeQty { get; set; }
    public decimal CurrentBillQty { get; set; }
    public decimal CumulativeQty { get; set; }
    public decimal Rate { get; set; }
    public decimal CurrentAmount { get; set; }
    public decimal CumulativeAmount { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public RABill RABill { get; set; } = null!;
    public BOQItem BOQItem { get; set; } = null!;
}

public class RABillPayment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RABillId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal AmountPaid { get; set; }
    public string? UTRReference { get; set; }
    public PaymentMode PaymentMode { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid CreatedByUserId { get; set; }

    public RABill RABill { get; set; } = null!;
}

public class RetentionLedger
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Guid SubcontractorId { get; set; }
    public Guid? RABillId { get; set; }
    public RetentionTransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? DebitNoteNumber { get; set; }
    public decimal TDSOnRelease { get; set; }
    public decimal NetReleased { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid CreatedByUserId { get; set; }

    public Project Project { get; set; } = null!;
    public Subcontractor Subcontractor { get; set; } = null!;
    public RABill? RABill { get; set; }
}

namespace ConstructionMRP.Domain.Enums;

public enum ProjectStatus { Active, OnHold, Completed, Cancelled }

public enum MaterialCategory { Cement, Steel, Aggregate, Electrical, Plumbing, Finishing, Misc }

public enum GRNStatus { Draft, Submitted, Approved }

public enum SyncStatus { Synced, Pending, Conflict }

public enum Weather { Clear, Cloudy, Rainy, Windy, Foggy }

public enum SubcontractorTrade { Civil, Electrical, Plumbing, Finishing, Structural, Misc }

public enum TDSSection { Section194C, Section194J }

public enum RABillStatus { Draft, Submitted, Approved, PaymentProcessed }

public enum PaymentMode { NEFT, RTGS, Cheque, Cash }

public enum IssuedToType { Subcontractor, DirectLabor }

public enum RetentionTransactionType { Deducted, Released }

public enum SyncQueueStatus { Pending, Processed, Conflict, Error }

public enum UserRole { Admin, ProjectManager, SiteEngineer, BillingClerk, Viewer }

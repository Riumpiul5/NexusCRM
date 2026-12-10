namespace NexusCRM.Domain.Enums;

public enum CustomerStatus { Prospect = 1, Active = 2, Inactive = 3, Churned = 4 }

public enum LeadStatus { New = 1, Contacted = 2, Qualified = 3, Unqualified = 4, Converted = 5 }

public enum LeadRating { Cold = 1, Warm = 2, Hot = 3 }

public enum OpportunityStatus { Open = 1, Won = 2, Lost = 3 }

public enum QuotationStatus { Draft = 1, Sent = 2, Accepted = 3, Rejected = 4, Expired = 5 }

public enum SalesOrderStatus { Draft = 1, Confirmed = 2, Processing = 3, Shipped = 4, Completed = 5, Cancelled = 6 }

public enum ActivityType { Call = 1, Email = 2, Meeting = 3, Visit = 4, Chat = 5 }

public enum TaskPriority { Low = 1, Medium = 2, High = 3, Urgent = 4 }

public enum TaskStatus { Pending = 1, InProgress = 2, Completed = 3, Cancelled = 4 }

public enum TicketStatus { Open = 1, InProgress = 2, WaitingCustomer = 3, Resolved = 4, Closed = 5 }

public enum TicketPriority { Low = 1, Medium = 2, High = 3, Critical = 4 }

public enum NotificationType { Info = 1, Success = 2, Warning = 3, Error = 4, Reminder = 5 }

public enum AiMessageRole { System = 1, User = 2, Assistant = 3 }

public enum AuditAction { Create = 1, Update = 2, Delete = 3, Login = 4, Logout = 5, LoginFailed = 6, Export = 7 }
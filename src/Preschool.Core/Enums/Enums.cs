namespace Preschool.Core.Enums;

public enum EnrollmentStatus { Active, Withdrawn, Graduated, Pending }

public enum AttendanceStatus { Present, Absent, Late, Excused }

public enum TransactionType { Purchase, Usage, Adjustment }

public enum FinancialType { Income, Expense }

public enum PaymentMethod { Cash, Card, BankTransfer, Check }

public enum ReminderType { Event, Task, Deadline, Meeting }

public enum TransactionCategory
{
    Tuition, Registration, Supplies, Salaries, Utilities,
    Maintenance, Events, FieldTrip, Other
}
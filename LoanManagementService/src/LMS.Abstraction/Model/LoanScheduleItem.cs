namespace LMS.Abstraction;

public class LoanScheduleItem : ILoanScheduleItem
{
    public int InstallmentNumber {get; set;}
    public decimal EmiDue {get; set;}
    public decimal OutstandingDue {get; set;}
    public DateOnly DueDate {get; set;}
    public decimal RemainingPrincipal {get; set;}
    public decimal InterestComponent {get; set;}
    public decimal PrincipalComponent {get; set;}
    public PaymentStatusEnum PaymentStatus {get; set;}
}
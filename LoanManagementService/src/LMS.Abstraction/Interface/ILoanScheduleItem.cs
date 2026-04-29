namespace LMS.Abstraction;

public interface ILoanScheduleItem
{
    int InstallmentNumber {get;}
    decimal EmiDue {get;}
    decimal OutstandingDue {get;}
    DateOnly DueDate {get;}
    decimal RemainingPrincipal {get;}
    decimal InterestComponent {get;}
    decimal PrincipalComponent {get;}
    PaymentStatusEnum PaymentStatus {get;}
}
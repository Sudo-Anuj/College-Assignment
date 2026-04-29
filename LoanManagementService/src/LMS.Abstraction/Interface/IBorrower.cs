namespace LMS.Abstraction;

public interface IBorrower
{
    string? BorrowerId {get;}
    string Name {get;}
    decimal AnnualIncome {get;}
    int AgeInYears {get;}
    int CreditScore {get;}
    string PAN {get;}
    string AadharNumber {get;}
    string Email {get;}
}
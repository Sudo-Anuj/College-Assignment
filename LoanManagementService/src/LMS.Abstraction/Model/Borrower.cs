namespace LMS.Abstraction;

public class Borrower : IBorrower
{
    public string? BorrowerId {get; set;}
    public string Name {get; set;}
    public decimal AnnualIncome {get; set;}
    public int AgeInYears {get; set;}
    public int CreditScore {get; set;}
    public string PAN {get; set;}
    public string AadharNumber {get; set;}
    public string Email {get; set; }
}
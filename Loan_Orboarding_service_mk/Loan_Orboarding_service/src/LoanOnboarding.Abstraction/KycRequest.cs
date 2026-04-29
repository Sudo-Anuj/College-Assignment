using System.Dynamic;

namespace LoanOnboarding.Abstraction;
public class KycRequest
{
    public string Name{get;set;}="";
    // public int Age;
    public string PanNumber{get;set;}="";
    public String AadharNumber{get;set;}="";
//  public string UserId { get; set; }   
public string Email{get;set;}="";

}
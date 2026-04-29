using System.ComponentModel.DataAnnotations;

namespace LoanOnboarding.Abstraction;

public class OnboardingRequest
{
    [Required]
public string Name{get;set;}="";
[Required]
public int Age{get;set;}


    public string Password { get; set; } 

}

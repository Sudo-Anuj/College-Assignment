using LMS.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api;

[ApiController]
[Route("/loans")]

public class LoanController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoanController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    // Loan 
    [Authorize(Roles ="User")]
    [HttpPost("apply")]
    public async Task <IActionResult> ApplyForLoanAsync ([FromBody] LoanApplicationRequest request)
    {
        try
        {
            ILoanApplicationResponse response = await _loanService.ApplyForLoanAsync(request);
            return Ok(
                new
                {
                    response
                }
            );
        }
        catch (Exception e)
        {
            return BadRequest(
                new
                {
                    message = e.Message
                }
            );
        }
        
    }

    // Api to get loan Details by pasing query parameter {LoanId}
    [Authorize(Roles ="User")]
    [HttpGet("get-loan-by-id")]
    public async Task<IActionResult> GetLoanDetailsAsync ([FromQuery]string LoanId)
    {
        try
        {
            ILoanDetails response = await _loanService.GetLoanDetailsAsync(LoanId);
            return Ok(
                new
            {
                response
            });
        }
        catch (Exception e)
        {
            return BadRequest(
                new
                {
                    StatusCode = 400,
                    message = e.Message
                }
            );
        }

    }
    [Authorize(Roles ="User")]
    [HttpPost("approve")]
    public async Task<IActionResult> ApproveLoanAsync ([FromBody] LoanApprovalRequest request)
    {
        try
        {
            ILoanDetails response = await _loanService.ApproveLoanAsync(request);
            return Ok(
                new
                {
                    response
                }
            );
        }
        catch(Exception e)
        {
            return BadRequest(new
            {
                message = e.Message
            });
        }
    }
    [HttpPost("disburse")]
    public async Task<IActionResult> DisburseMoneyAsync ([FromBody] DisburseLoanRequest request)
    {
        try
        {
            // update as per response class
            WalletServiceResponse response = await _loanService.DisburseMoneyInWalletAfterValidation(request);
            return Ok(new
            {
                response.Message
            });

        }
        catch (Exception e)
        {
            return BadRequest(
               new  {
                message = e.Message
            }
            );
        }
    }

}
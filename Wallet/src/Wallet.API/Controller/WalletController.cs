using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Wallet.Abstraction.Interfaces;
using Wallet.Abstraction.Models;
using Wallet.Abstraction.Request;


namespace Wallet.API.Controller
{
    [ApiController]
    [Route("api/")]
    public class WalletController : ControllerBase
    {
        private readonly IWalletService _walletService;
        // private readonly MongoDbContext _context;

        public WalletController(IWalletService walletService)
        {
            _walletService = walletService;
        }


        [HttpPost("wallet")]
        public async Task<IActionResult> CreateWallet([FromBody] CreateWalletRequest request)
        {
            try
            {
                var response = await _walletService.CreateWallet(request, request.Username);
                return Ok( response);
            }
            catch (Exception e)
            {
                return BadRequest(new
                {
                    message = e.Message
                });
            }

        }
        [HttpPost("credit")]
        public async Task<IActionResult> CreditWallet([FromBody] CreditWalletRequest request)
        {
            try
            {
                var response = await _walletService.CreditWalletAsync(request);
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }

        }


        [HttpPost("debit")]
        public async Task<IActionResult> DebitWallet([FromBody] DebitWalletRequest request)
        {
            try
            {
                var response = await _walletService.DebitWalletAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpPost("balance")]
        public async Task<IActionResult> GetBalance([FromBody] GetBalanceRequest request)
        {
            try
            {
                var result = await _walletService.GetBalanceAsync(request);
                return Ok(result);
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("history")]
        public async Task<IActionResult> GetTransactionHistory([FromBody] TransactionHistoryRequest request)
        {
            try
            {
                List<Transaction> response = await _walletService.GetTransactionHistory(request);
                return Ok(response);
            }
            catch (Exception e)
            {
                return BadRequest(new
                {
                    message = e.Message
                });
            }
        }

    }

}

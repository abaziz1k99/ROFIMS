using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.Bank;
using Queries.Bank;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class BankController : ControllerBase
            {
            private IMediator mediator;
            public BankController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<Bank>> GetAll()
        {
            var data = new GetAllBank();
            return await mediator.Send(data);
        }
            
            [HttpGet("{BankId}")]
            public async Task<IQueryable<Bank>> GetFilteredByKeysAsyn(Int32 BankId)
            {
                var data = new GetBankOnKeys(BankId);
                return await mediator.Send(data);
            }

           [HttpGet("{BankId}")]
            public async Task<IQueryable<Bank>> GetOnConditionAsyn(Int32 BankId)
            {
                var data = new GetBankOnCondition(x=> x.BankId == BankId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] Bank model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertBank(model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
               }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpPut]
            public async Task<ResultViewModel> UpdateAsyn([FromBody] Bank model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateBank(model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] Bank model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateBank(x=>x.BankId == model.BankId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{BankId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 BankId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteBank(BankId);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }
            }
        }
    

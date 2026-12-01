using System;
using rab.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commands.BankAccInfo;
using Queries.BankAccInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class BankAccInfoController : ControllerBase
            {
            private IMediator mediator;
            public BankAccInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]
            public async Task<IQueryable<BankAccInfo>> GetAll()
            {
                var data = new GetAllBankAccInfo();
                return await mediator.Send(data);
            }

            [HttpGet("{EmployeeId}")]
            public async Task<IQueryable<BankAccInfo>> GetByEmployeeId(Int32 EmployeeId)
            {
                var data = new GetBankAccInfoOnCondition(x => x.EmployeeId == EmployeeId);
                return await mediator.Send(data);
            }

            /// <summary>Gets bank account list from vw_BankAccInfoByEmployee by EmployeeId.</summary>
            [HttpGet("{employeeId}")]
            public async Task<ActionResult<List<BankAccInfoByEmployeeView>>> GetViewByEmployeeId(int employeeId)
            {
                var result = await mediator.Send(new GetBankAccInfoByEmployeeView(employeeId));
                return Ok(result);
            }

            [HttpGet("{EmployeeId}/{BankInfoId}")]
            public async Task<IQueryable<BankAccInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId,Int32 BankInfoId)
            {
                var data = new GetBankAccInfoOnKeys(EmployeeId,BankInfoId);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeId}/{BankInfoId}")]
            public async Task<IQueryable<BankAccInfo>> GetOnConditionAsyn(Int32 EmployeeId,Int32 BankInfoId)
            {
                var data = new GetBankAccInfoOnCondition(x=> x.EmployeeId == EmployeeId && x.BankInfoId == BankInfoId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] BankAccInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertBankAccInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] BankAccInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateBankAccInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] BankAccInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateBankAccInfo(x=>x.EmployeeId == model.EmployeeId && x.BankInfoId == model.BankInfoId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeId}/{BankInfoId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId,Int32 BankInfoId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteBankAccInfo(EmployeeId,BankInfoId);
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
    

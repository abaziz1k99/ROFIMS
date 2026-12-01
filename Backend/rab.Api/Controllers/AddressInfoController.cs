using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.AddressInfo;
using Queries.AddressInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class AddressInfoController : ControllerBase
            {
            private IMediator mediator;
            public AddressInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<AddressInfo>> GetAll()
        {
            var data = new GetAllAddressInfo();
            return await mediator.Send(data);
        }
            
            [HttpGet("{EmployeeID}/{AddressId}")]
            public async Task<IQueryable<AddressInfo>> GetFilteredByKeysAsyn(Int32 EmployeeID,Int32 AddressId)
            {
                var data = new GetAddressInfoOnKeys(EmployeeID,AddressId);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeID}/{AddressId}")]
            public async Task<IQueryable<AddressInfo>> GetOnConditionAsyn(Int32 EmployeeID,Int32 AddressId)
            {
                var data = new GetAddressInfoOnCondition(x=> x.EmployeeID == EmployeeID && x.AddressId == AddressId);
                return await mediator.Send(data);
            }

            [HttpGet("{EmployeeID}")]
            public async Task<IQueryable<AddressInfo>> GetByEmployeeId(Int32 EmployeeID)
            {
                var data = new GetAddressInfoOnCondition(x => x.EmployeeID == EmployeeID);
                return await mediator.Send(data);
            }

            /// <summary>Gets address list from vw_AddressInfoByEmployee by EmployeeId.</summary>
            [HttpGet("{employeeId}")]
            public async Task<ActionResult<List<AddressInfoByEmployeeView>>> GetViewByEmployeeId(int employeeId)
            {
                var result = await mediator.Send(new Queries.AddressInfo.GetAddressInfoByEmployeeView(employeeId));
                return Ok(result);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] AddressInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertAddressInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] AddressInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateAddressInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] AddressInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateAddressInfo(x=>x.EmployeeID == model.EmployeeID && x.AddressId == model.AddressId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeID}/{AddressId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeID,Int32 AddressId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteAddressInfo(EmployeeID,AddressId);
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
    

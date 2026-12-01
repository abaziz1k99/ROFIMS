using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.PersonalInfo;
using Queries.PersonalInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class PersonalInfoController : ControllerBase
            {
            private IMediator mediator;
            public PersonalInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<PersonalInfo>> GetAll()
        {
            var data = new GetAllPersonalInfo();
            return await mediator.Send(data);
        }
            
            [HttpGet("{EmployeeID}")]
            public async Task<IQueryable<PersonalInfo>> GetFilteredByKeysAsyn(Int32 EmployeeID)
            {
                var data = new GetPersonalInfoOnKeys(EmployeeID);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeID}")]
            public async Task<IQueryable<PersonalInfo>> GetOnConditionAsyn(Int32 EmployeeID)
            {
                var data = new GetPersonalInfoOnCondition(x=> x.EmployeeID == EmployeeID);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] PersonalInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertPersonalInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] PersonalInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdatePersonalInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] PersonalInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdatePersonalInfo(x=>x.EmployeeID == model.EmployeeID,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeID}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeID)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeletePersonalInfo(EmployeeID);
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
    

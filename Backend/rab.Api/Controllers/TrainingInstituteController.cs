using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.TrainingInstitute;
using Queries.TrainingInstitute;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class TrainingInstituteController : ControllerBase
            {
            private IMediator mediator;
            public TrainingInstituteController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<TrainingInstitute>> GetAll()
        {
            var data = new GetAllTrainingInstitute();
            return await mediator.Send(data);
        }
            
            [HttpGet("{TrainingInstituteId}")]
            public async Task<IQueryable<TrainingInstitute>> GetFilteredByKeysAsyn(Int32 TrainingInstituteId)
            {
                var data = new GetTrainingInstituteOnKeys(TrainingInstituteId);
                return await mediator.Send(data);
            }

           [HttpGet("{TrainingInstituteId}")]
            public async Task<IQueryable<TrainingInstitute>> GetOnConditionAsyn(Int32 TrainingInstituteId)
            {
                var data = new GetTrainingInstituteOnCondition(x=> x.TrainingInstituteId == TrainingInstituteId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] TrainingInstitute model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertTrainingInstitute(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] TrainingInstitute model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateTrainingInstitute(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] TrainingInstitute model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateTrainingInstitute(x=>x.TrainingInstituteId == model.TrainingInstituteId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{TrainingInstituteId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 TrainingInstituteId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteTrainingInstitute(TrainingInstituteId);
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
    

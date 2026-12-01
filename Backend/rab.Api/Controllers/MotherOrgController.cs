using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.MotherOrg;
using Queries.MotherOrg;
using Queries.EmployeeInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class MotherOrgController : ControllerBase
    {
        private IMediator mediator;
        public MotherOrgController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<MotherOrg>> GetAll()
        {
            var data = new GetAllMotherOrg();
            return await mediator.Send(data);
        }

        [HttpGet("{OrgId}")]
        public async Task<IQueryable<MotherOrg>> GetFilteredByKeysAsyn(Int32 OrgId)
        {
            var data = new GetMotherOrgOnKeys(OrgId);
            return await mediator.Send(data);
        }

        [HttpGet("{OrgId}")]
        public async Task<IQueryable<MotherOrg>> GetOnConditionAsyn(Int32 OrgId)
        {
            var data = new GetMotherOrgOnCondition(x => x.OrgId == OrgId);
            return await mediator.Send(data);
        }

        [HttpGet]
        public async Task<IQueryable<MotherOrg>> GetAllMotherOrgAsyn()
        {
            var data = new GetMotherOrgOnCondition(x => x.ParentOrg == null);
            return await mediator.Send(data);
        }

        [HttpGet]
        public async Task<IQueryable<MotherOrg>> GetAllActiveMotherOrgs()
        {
            var data = new GetMotherOrgOnCondition(x => x.ParentOrg == null && x.Status == true);
            return await mediator.Send(data);
        }

        [HttpGet]
        public async Task<IQueryable<MotherOrg>> GetAllOrgUnit()
        {
            var data = new GetMotherOrgOnCondition(x => x.ParentOrg != null);
            return await mediator.Send(data);
        }
        [HttpGet("{orgId}")]
            public async Task<IQueryable<MotherOrg>> GetAllActiveOrgUnitByOrgId(int orgId)
            {
                var data = new GetMotherOrgOnCondition(x=>  x.Status == true && x.ParentOrg == orgId);
                return await mediator.Send(data);
            }

        /// <summary>
        /// Returns all active org units that share the same parent org as the employee's LastMotherUnit.
        /// LastMotherUnit is a child OrgId → we look up its ParentOrg → return all siblings.
        /// </summary>
        [HttpGet("{employeeId}")]
        public async Task<IQueryable<MotherOrg>> GetOrgUnitsByEmployeeId(int employeeId)
        {
            // Step 1: employee → LastMotherUnit (child unit OrgId)
            var employees = await mediator.Send(new GetEmployeeInfoOnCondition(x => x.EmployeeID == employeeId));
            var unitOrgId = employees.Select(x => x.LastMotherUnit).FirstOrDefault();
            if (unitOrgId == null)
                return Enumerable.Empty<MotherOrg>().AsQueryable();

            // Step 2: that unit → ParentOrg (the mother/root org OrgId)
            var unitRecord = await mediator.Send(new GetMotherOrgOnCondition(x => x.OrgId == unitOrgId));
            var parentOrgId = unitRecord.Select(x => x.ParentOrg).FirstOrDefault();
            if (parentOrgId == null)
                return Enumerable.Empty<MotherOrg>().AsQueryable();

            // Step 3: return all active units under that parent org
            return await mediator.Send(new GetMotherOrgOnCondition(x => x.Status == true && x.ParentOrg == parentOrgId));
        }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] MotherOrg model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertMotherOrg(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] MotherOrg model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateMotherOrg(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] MotherOrg model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateMotherOrg(x=>x.OrgId == model.OrgId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{OrgId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 OrgId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteMotherOrg(OrgId);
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
    

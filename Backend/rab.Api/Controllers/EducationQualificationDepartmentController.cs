using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commands.EducationQualificationDepartment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.EducationQualificationDepartment;
using rab.Models;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class EducationQualificationDepartmentController : ControllerBase
    {
        private readonly IMediator mediator;

        public EducationQualificationDepartmentController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await mediator.Send(new GetAllEducationQualificationDepartment());
            return Ok(data?.ToList() ?? new List<EducationQualificationDepartment>());
        }

        [HttpGet("{qualificationCodeId}")]
        public async Task<IActionResult> GetByQualification(int qualificationCodeId)
        {
            var data = await mediator.Send(new GetEducationQualificationDepartmentByQualification(qualificationCodeId));
            return Ok(data?.ToList() ?? new List<EducationQualificationDepartment>());
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] EducationQualificationDepartmentSaveDto dto)
        {
            ResultViewModel response = new ResultViewModel();
            try
            {
                response = await mediator.Send(new SaveEducationQualificationDepartments(dto));
                HttpContext.Response.StatusCode = response.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return response;
        }
    }
}

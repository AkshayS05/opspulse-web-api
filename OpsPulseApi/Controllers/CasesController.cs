using Microsoft.AspNetCore.Mvc;
using OpsPulseApi.Services;

namespace OpsPulseApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CasesController :ControllerBase
    {

        private readonly CaseService _caseService;

        public CasesController(CaseService caseService)
        {
            _caseService = caseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCases([FromQuery] string?status)


        {
            var cases = await _caseService.GetCasesAsync(status);
            return Ok(cases);

            
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCaseById(int id)
        {
            var caseById = await _caseService.GetCaseByIdAsync(id);
            if (caseById == null) return NotFound();
            return Ok(caseById);
        }
    
    }
}

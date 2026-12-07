using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BefizetesController : ControllerBase
    {
        private readonly HitelesitContext _context;

        public BefizetesController(HitelesitContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _context.Befizetes.AsNoTracking().ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest("Error:" + ex.Message);
            }
        }
    }
}

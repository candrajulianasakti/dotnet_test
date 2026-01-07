using API_test.Data;
using API_test.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_test.Controllers
{
    //[Route("api/[controller]")] // localhost:5001/api/members, jika hanya ada 1 router/class didalam controller ini
    [Route("api/members")]  // router jika ada multiple class dalam 1 contoller file ini
    [ApiController]
    public class MembersController(AppDBContext context) : ControllerBase  // members di api harus sama dengan controller name
    {
        [HttpGet]
        public ActionResult<List<AppUser>> GetMembers() // normal method
        {
            var members = context.Users.ToList();
            return members;
        }

        [HttpGet("{id}")]
        public ActionResult<AppUser> GetMember(string id)
        {
            var member = context.Users.Find(id);

            if (member == null) return NotFound();

            return member;
        }
    }

    [Route("api/members-async")]
    public class MembersAsyncController(AppDBContext context) : ControllerBase  // members di api harus sama dengan controller name
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers() // normal method
        {
            var members = await context.Users.ToListAsync();
            return members;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>> GetMember(string id)
        {
            var member = await context.Users.FindAsync(id);

            if (member == null) return NotFound();

            return member;
        }
    }
}

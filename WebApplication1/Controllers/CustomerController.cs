using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Repos.interfaces;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {

        private readonly ICusRepo _repo;

        public CustomerController(ICusRepo repo)
        {
            _repo = repo;
        }


        [HttpGet]

        public async Task<IActionResult> get()
        {

            var rr= await _repo.gett();

            var yy = rr.OrderByDescending(k => k.artpieces.Sum(o => o.Price)).Select(b => new
            {
                name = b.Name,
                email = b.Email,
                Phone = b.phone,
                ArtPiece = b.artpieces.Select(n => new
                {

                    title = n.Title,
                    describtion = n.Description,
                    price = n.Price

                }).ToList(),

                totalspend = b.artpieces.Sum(c => c.Price),

                loyatycardnum = b.loyaltycard.CardNumber,

                balanc = b.loyaltycard.balance,




            }).ToList();


            return Ok(yy);


        }
    }
}

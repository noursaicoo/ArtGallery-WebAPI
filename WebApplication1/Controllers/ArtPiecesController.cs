using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.models;
using WebApplication1.Repos.interfaces;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtPiecesController : ControllerBase
    {



        private readonly IArtRepo _repo;

        public ArtPiecesController(IArtRepo repo)
        {
            _repo = repo;
        }

        [HttpPost]

        public async Task<IActionResult> add(addArtDto dto)
        {
            if (dto == null)
            {

                return BadRequest("please enter valid data");

            }

            if (dto.Price <= 0)
                return BadRequest("Price must be positive");



            int g = await _repo.Add1(dto);
            if (g == 0)
            {

                return NotFound("please enter valid customer");

            }
            else if (g == -1)
            {

                return NotFound("one or more category is invalid");

            }
            else
            {
                return Created("hhh",  new { message = "created successfully"});
            }
        }

                [HttpGet]

                public async Task<IActionResult> get1()
                {

                    var rr = await _repo.get1();

                    var yy = rr.OrderByDescending(k => k.Price).Select(b => new
                    {
                        title = b.Title,
                        describtion = b.Description,
                        price = b.Price,

                        cate = b.categories.Select(n => new
                        {

                            name = n.Name,


                        }).ToList(),

                        cusNmae = b.customer.Name,

                        cusEmail = b.customer.Email,

                        cusPhone = b.customer.phone,




                    }).ToList();


                    return Ok(yy);


                }


        [HttpGet("get22")]

        public async Task<IActionResult> get2()
        {

            var rr = await _repo.get2();

            var yy = rr.Select(b => new
            {
                

                cate = b.categories.Select(n => new
                {

                    name = n.Name,
                    art = n.artpieces.Select(l=> new
                    {

                        title = l.Title,
                        describtion = l.Description,
                        price = l.Price,

                    }).ToList(),

                    numberartpieces = n.artpieces.Count(),
                    avarge = n.artpieces.Average(n=>n.Price)
                }).ToList(),


            }).ToList();


            return Ok(yy);


        }


        [HttpGet("get23")]

        public async Task<IActionResult> get3()
        {

            var rr = await _repo.get3();

            var yy = rr.Where(b=>b.customer.artpieces.Count()>0).Select(b => new
            {


                b.customer.Name,
                b.customer.Email,
                b.customer.phone


            }).Distinct().ToList();


            return Ok(yy);


        }
    }
}

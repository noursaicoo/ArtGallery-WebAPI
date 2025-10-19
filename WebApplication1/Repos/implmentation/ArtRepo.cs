using Microsoft.EntityFrameworkCore;
using WebApplication1.appdbcontext;
using WebApplication1.models;
using WebApplication1.Repos.interfaces;

namespace WebApplication1.Repos.implmentation
{
    public class ArtRepo : GenaricRepe<artpieces>, IArtRepo
    {


        private readonly Appcontext _context;

        public ArtRepo(Appcontext context) : base(context)
        {

            _context = context;
        }

        public  async Task<int> Add1(addArtDto dto)
        {
            var cus = await _context.customers.FindAsync(dto.customerId);


            if (cus == null)
            {
                return 0;
            }

            var cat = _context.categories
                .Where(b=> dto.categoriesIds.Contains(b.Id))
                .ToList();

            if(cat.Count() != dto.categoriesIds.Count())
            {
                return -1;
            }

            var tt = new artpieces
            {

                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                customerId = dto.customerId,
                categories = cat,



            };

            await Add(tt);
            return 1;

        }

        public async Task<List<artpieces>> get1()
        {
            var t = await _context.artpieces
                .Include(b=>b.categories)
                .Include(n=>n.customer)
                .ToListAsync();

            return t;
        }

        public async Task<List<artpieces>> get2()
        {
            var t = await _context.artpieces
                .Include(o => o.categories)
                .ToListAsync();
            return t;
        }

        public async Task<List<artpieces>> get3()
        {
            var tt = await _context.artpieces
                .Include(i => i.customer)
                .ToListAsync();

            return tt;
        }
    }
}

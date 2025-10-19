using Microsoft.EntityFrameworkCore;
using WebApplication1.appdbcontext;
using WebApplication1.models;
using WebApplication1.Repos.interfaces;

namespace WebApplication1.Repos.implmentation
{
    public class CusRepo : GenaricRepe<customer>, ICusRepo
    {


        private readonly Appcontext _context;

        public CusRepo(Appcontext context) :base(context) {
        
            _context = context;
        }

        public  async Task<List<customer>> gett()
        {
            var tt = await _context.customers
                .Include(o => o.artpieces)
                .Include(k => k.loyaltycard)
                .ToListAsync();
            return tt;
        }
    }
}

using WebApplication1.models;

namespace WebApplication1.Repos.interfaces
{
    public interface ICusRepo : IGenaricRepo<customer>
    {

        Task<List<customer>> gett();




    }
}

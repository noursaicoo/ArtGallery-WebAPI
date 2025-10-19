using WebApplication1.models;

namespace WebApplication1.Repos.interfaces
{
    public interface IArtRepo :IGenaricRepo<artpieces>
    {

        Task<List<artpieces>> get1();
        Task<List<artpieces>> get2();
        Task<List<artpieces>> get3();

        Task<int> Add1(addArtDto dto);
        

    }
}

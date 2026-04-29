using ExcuseMeSingleton.Models;

namespace ExcuseMeSingleton.Services
{
    public interface IExcuseService
    {
        Excuse GetRandomExcuse();
        int GetViewCount();
    }
}

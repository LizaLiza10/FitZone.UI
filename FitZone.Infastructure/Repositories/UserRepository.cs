using FitZone.Domain.Interfaces;
using FitZone.Domain.Models;

namespace FitZone.Infastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _path = " C:\\Users\\student\\Desktop\\FitZone.UI\\FitZone.Infastructure\\Data\\User.Txt";
        public void AddUser(User user)
        {
            File.AppendAllLines(_path, [user.ToString()]);
        }
    }
}

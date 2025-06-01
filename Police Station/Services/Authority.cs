using Police_Station.Data;
using Police_Station.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Police_Station.Services
{
    public class Authority
    {
        public static Users User {  get; set; }
        public static bool IsDeveloper {  get; set; }
        public static bool IsAdmin()
        {
            User = CheckForUpdatesOnUser();
            return User.IsAdmin||IsDeveloper;
        }
        public static bool CanEdit()
        {
            User = CheckForUpdatesOnUser();
            return User.CanEdit||IsDeveloper;
        }
        public static bool CanDelete()
        {
            User = CheckForUpdatesOnUser();
            return User.CanDelete|| IsDeveloper;
        }
        public static bool CanAdd()
        {
            User = CheckForUpdatesOnUser();
            return User.CanAdd || IsDeveloper;
        }
        private static Users CheckForUpdatesOnUser()
        {
            
            using (var context = new AppDbContext())
            {
                var UpdatedUser = context.Users.FirstOrDefault(u =>User!=null&& u.Id == User.Id);
                
                return UpdatedUser?? new Users();
                
            }

        }
    }
}

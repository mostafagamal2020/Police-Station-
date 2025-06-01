using Police_Station.Data;
using Police_Station.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Police_Station.Services
{
    public class HandleLogs
    {
        public static List<string> Log = new List<string>() 
        { 
            "قام بأضافة قضية جديدة بأسم {0} و تصنيفها هو {1}" ,
            "قام بمسح قضية بأسم {0} و تصنيفها هو {1}",
            "قام بتعديل قضية بأسم {0} و تصنيفها هو {1}",
            "قام بالبحث عن {0}",
            "قام بعرض القضايا ذات تصنيف {0}",
            "قام بتحميل ملفات القضية بأسم {0} و تصنيفها هو {1}",
            "قام بتسجيل الدخول",
            "قام بتسجيل الخروج",
            "قام بالدخول لتعديل القضية بأسم {0}3 و تصنيفها هو {1}",
            "قام بطباعة القضية بأسم {0}",
           
        };
        public static void AddLogs(string userName = "", int type = 0,string first="",string second="")
        {
            using (var context = new AppDbContext())
            {
                string message = string.Format(Log[type], first, second);
                 var newLog = new Log()
                 {
                    Name = userName,
                    Description = message,
                    DateTime = DateTime.Now,
                 };
                context.Logs.Add(newLog);
                context.SaveChanges();
                
                
            }


        }
    }
}

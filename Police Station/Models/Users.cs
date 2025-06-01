using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Police_Station.Models
{
    public class Users
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string UserName { get; set; }
        public string Password { get; set; }

        public bool IsAdmin { get; set; }

        public bool CanAdd { get; set; }

        public bool CanEdit { get; set; }

        public bool CanDelete { get; set; }


        //public bool IsValid(out string errorMessage)
        //{
        //    if (string.IsNullOrWhiteSpace(Name))
        //    {
        //        errorMessage = "يجب ادخال الاسم ";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(UserName))
        //    {
        //        errorMessage = "يجب ادخال اسم المستخدم";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(Password))
        //    {
        //        errorMessage = "يجب ادخال كلمة السر";
        //        return false;
        //    }

        //    errorMessage = string.Empty;
        //    return true;
        //}
    }
}

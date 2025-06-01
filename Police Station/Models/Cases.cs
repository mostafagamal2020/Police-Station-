using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;
using System.Collections.Generic;

namespace Police_Station.Models
{
    public class Cases
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string Type { get; set; }

        public string InventoryNum { get; set; }

        public string CaseNum { get; set; }

        
        public string SSN { get; set; }

        public string AppellantNum { get; set; }

        public string CaseDescision { get; set; }

        public bool IsActive { get; set; }

        public string Charge { get; set; }

        [ForeignKey("FileId")]
        [Browsable(false)]
        public int FileId { get; set; }

        [Browsable(false)]
        public CasesFiles File { get; set; }

        //public bool IsValid(out string errorMessage)
        //{
        //    if (string.IsNullOrWhiteSpace(Name))
        //    {
        //        errorMessage = "يجب ادخال الاسم ";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(Address))
        //    {
        //        errorMessage = "يجب ادخال العنوان";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(Charge))
        //    {
        //        errorMessage = "يجب ادخال التهمة";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(CaseDescision))
        //    {
        //        errorMessage = "يجب ادخال الحكم";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(Type))
        //    {
        //        errorMessage = "يجب ادخال التنفيذ";
        //        return false;
        //    }


        //    if (string.IsNullOrWhiteSpace(AppellantNum))
        //    {
        //        errorMessage = "يجب ادخال المستانف";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(InventoryNum))
        //    {
        //        errorMessage = "يجب ادخال رقم الحصر";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(CaseNum))
        //    {
        //        errorMessage = "يجب ادخال القضية";
        //        return false;
        //    }




        //    if (!IsValidSSN(SSN))
        //    {
        //        errorMessage = "الرقم القومي يجب ان يكون 14 رقم";
        //        return false;
        //    }

        //    errorMessage = string.Empty;
        //    return true;
        //}

        //private bool IsValidSSN(string ssn)
        //{
        //    return !string.IsNullOrEmpty(ssn) &&
        //           ssn.Length == 14 &&
        //           long.TryParse(ssn, out _);
        //}


    }
}

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class CasesFiles
{
    public int CasesFilesId { get; set; }

    public string FileName { get; set; }

    public byte[] FileContent { get; set; }


    //public bool IsValid(out string errorMessage)
    //{
    //    var context = new ValidationContext(this);
    //    var results = new List<ValidationResult>();

    //    bool isValid = Validator.TryValidateObject(this, context, results, true);
    //    if (!isValid)
    //    {
    //        errorMessage = results[0].ErrorMessage;
    //        return false;
    //    }


    //    errorMessage = string.Empty;
    //    return true;
    //}
}

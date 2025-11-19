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
        public string InventoryYear { get; set; }    
        public string CaseNum { get; set; }
        public string CaseYear { get; set; }      
        public string SSN { get; set; }

        //public string AppellantNum { get; set; }
        public string MotherName { get; set; }


        public string CaseDescision { get; set; }

        public bool IsActive { get; set; }

        public string Charge { get; set; }

        public string NormalizedName { get; set; }
        public string NormalizedAddress { get; set; }
        public string DateDescision { get; set; }
        public string TotalNumber { get; set; }
        public string PaymentDate { get; set; }
        public string SessionDate { get; set; }
        public string Actions { get; set; }
        public string X13 { get; set; }
        public string TotalNumberYear { get; set; }


        [ForeignKey("FileId")]
        [Browsable(false)]
        public int FileId { get; set; }

        [Browsable(false)]
        public CasesFiles File { get; set; }
    }
}

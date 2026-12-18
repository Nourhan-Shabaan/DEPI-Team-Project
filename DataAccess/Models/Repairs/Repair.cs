using System;
using System.Collections.Generic;
using System.Text;
using DataAccess.Enums;
using DataAccess.Models;

namespace DataAccess.Models.Repairs
{
    public class Repair
    {
        public int RepairID { get; set; }

        public string Diagnosis { get; set; } = "";

        public string RepairDetails { get; set; } = "";

        public decimal RepairCost { get; set; }

        public DateTime RepairDate { get; set; }
        public RepairStatus Status { get; set; }
        public int ServiceCenterID { get; set; }
        public ServiceCenter? ServiceCenter { get; set; }

        public int WarrantyClaimID { get; set; }
        
    }
}


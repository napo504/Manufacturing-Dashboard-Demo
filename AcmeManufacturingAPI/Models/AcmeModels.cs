using System.ComponentModel.DataAnnotations;

namespace AcmeManufacturingAPI.Models
{
    // Empresa ficticia ACME Corporation
    public class WorkOrder
    {
        public int Id { get; set; }
        
        [Required]
        public string WONumber { get; set; } = string.Empty;
        
        [Required]
        public string MachineId { get; set; } = string.Empty;
        
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#3498db";
        
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Status { get; set; } = "Active";
        
        // Ubicación ficticia: PLT (Plastic Line Technology)
        public string Process { get; set; } = "PLT";
        public string Site { get; set; } = "Factory-1";
        public string Country { get; set; } = "US";
    }

    public class Machine
    {
        public int Id { get; set; }
        
        [Required]
        public string MachineId { get; set; } = string.Empty;
        
        public string MachineName { get; set; } = string.Empty;
        public string Status { get; set; } = "Online";
        public double CurrentValue { get; set; }
        public DateTime LastUpdate { get; set; } = DateTime.Now;
        
        // Contexto ACME Corp
        public string Process { get; set; } = "PLT";
        public string Site { get; set; } = "Factory-1";
        public string Country { get; set; } = "US";
        
        public string? CurrentWO { get; set; }
    }
}

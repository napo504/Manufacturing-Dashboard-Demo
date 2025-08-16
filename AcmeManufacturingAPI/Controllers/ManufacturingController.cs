using Microsoft.AspNetCore.Mvc;
using AcmeManufacturingAPI.Models;

namespace AcmeManufacturingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManufacturingController : ControllerBase
    {
        // Datos demo para ACME Corporation
        private static readonly List<Machine> DemoMachines = new()
        {
            new Machine { Id = 1, MachineId = "PLT001", MachineName = "Plastic Line 1", Status = "Running", CurrentValue = 85.5, CurrentWO = "WO-2024-001" },
            new Machine { Id = 2, MachineId = "PLT002", MachineName = "Plastic Line 2", Status = "Idle", CurrentValue = 0, CurrentWO = null },
            new Machine { Id = 3, MachineId = "PLT003", MachineName = "Plastic Line 3", Status = "Running", CurrentValue = 92.3, CurrentWO = "WO-2024-002" },
            new Machine { Id = 4, MachineId = "PLT004", MachineName = "Plastic Line 4", Status = "Maintenance", CurrentValue = 0, CurrentWO = null },
            new Machine { Id = 5, MachineId = "PLT005", MachineName = "Plastic Line 5", Status = "Running", CurrentValue = 78.9, CurrentWO = "WO-2024-003" }
        };

        private static readonly List<WorkOrder> DemoWorkOrders = new()
        {
            new WorkOrder { Id = 1, WONumber = "WO-2024-001", MachineId = "PLT001", ProductCode = "WIDGET-A", ProductName = "Industrial Widget A", CustomerName = "Global Industries", Color = "Blue", ColorHex = "#3498db", StartTime = DateTime.Now.AddHours(-2), Status = "Running" },
            new WorkOrder { Id = 2, WONumber = "WO-2024-002", MachineId = "PLT003", ProductCode = "WIDGET-B", ProductName = "Premium Widget B", CustomerName = "Tech Solutions Corp", Color = "Green", ColorHex = "#27ae60", StartTime = DateTime.Now.AddHours(-1), Status = "Running" },
            new WorkOrder { Id = 3, WONumber = "WO-2024-003", MachineId = "PLT005", ProductCode = "GADGET-X", ProductName = "Advanced Gadget X", CustomerName = "Innovation Labs", Color = "Orange", ColorHex = "#f39c12", StartTime = DateTime.Now.AddMinutes(-30), Status = "Running" }
        };

        [HttpGet("machines")]
        public ActionResult<IEnumerable<Machine>> GetMachines()
        {
            return Ok(DemoMachines);
        }

        [HttpGet("machines/{machineId}")]
        public ActionResult<Machine> GetMachine(string machineId)
        {
            var machine = DemoMachines.FirstOrDefault(m => m.MachineId == machineId);
            if (machine == null)
                return NotFound($"Machine {machineId} not found");

            return Ok(machine);
        }

        [HttpGet("workorders")]
        public ActionResult<IEnumerable<WorkOrder>> GetWorkOrders()
        {
            return Ok(DemoWorkOrders);
        }

        [HttpGet("dashboard")]
        public ActionResult<object> GetDashboard()
        {
            var runningMachines = DemoMachines.Count(m => m.Status == "Running");
            var totalWorkOrders = DemoWorkOrders.Count;
            var efficiency = DemoMachines.Where(m => m.Status == "Running").Average(m => m.CurrentValue);

            return Ok(new
            {
                company = "ACME Manufacturing Corp",
                site = "Factory-1",
                process = "PLT (Plastic Line Technology)",
                location = "Industrial District, USA",
                timestamp = DateTime.Now,
                metrics = new
                {
                    machinesRunning = runningMachines,
                    totalMachines = DemoMachines.Count,
                    activeWorkOrders = totalWorkOrders,
                    averageEfficiency = Math.Round(efficiency, 1)
                },
                machines = DemoMachines,
                workOrders = DemoWorkOrders
            });
        }
    }
}

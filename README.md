# ACME Manufacturing Dashboard Demo

A demonstration manufacturing dashboard showcasing modern web technologies for industrial automation and real-time monitoring.

##  Demo Company Profile

**ACME Manufacturing Corporation**
- **Industry**: Plastic Manufacturing
- **Process**: PLT (Plastic Line Technology)  
- **Location**: Factory-1, Industrial District, USA
- **Machines**: PLT001 - PLT005 (5 production lines)

##  Purpose

This is a **portfolio demonstration project** showcasing:
- Modern .NET Core 8 Web API development
- Real-time manufacturing data visualization
- AI-powered chatbot integration
- Manufacturing domain expertise

 **Note**: All data is fictional for demonstration purposes only.

##  Technology Stack

- **.NET Core 8** - RESTful API
- **Entity Framework Core** - SQLite for demo data
- **Swagger/OpenAPI** - API documentation
- **C#** - Backend logic
- **JSON** - Data exchange format

##  Quick Start

### Prerequisites
- .NET 8.0 SDK or later
- Any modern web browser

### Running the Demo
`ash
cd AcmeManufacturingAPI
dotnet run
`

### API Endpoints
- **Dashboard**: GET /api/manufacturing/dashboard
- **Machines**: GET /api/manufacturing/machines
- **Work Orders**: GET /api/manufacturing/workorders
- **Swagger UI**: http://localhost:5000/swagger

##  Demo Data

### Machines
- **PLT001**: Plastic Line 1 (Running - Widget A production)
- **PLT002**: Plastic Line 2 (Idle)
- **PLT003**: Plastic Line 3 (Running - Widget B production)  
- **PLT004**: Plastic Line 4 (Maintenance)
- **PLT005**: Plastic Line 5 (Running - Gadget X production)

### Products
- **WIDGET-A**: Industrial Widget A (Blue)
- **WIDGET-B**: Premium Widget B (Green)
- **GADGET-X**: Advanced Gadget X (Orange)

### Customers
- Global Industries
- Tech Solutions Corp
- Innovation Labs

##  Features Demonstrated

### API Capabilities
- RESTful design patterns
- Real-time data simulation
- Error handling and validation
- Swagger documentation
- CORS configuration

### Manufacturing Domain
- Work Order management
- Machine status monitoring
- Production metrics
- Multi-line operations
- Real-time dashboards

##  Architecture

`
Frontend (Browser)
       
.NET Core 8 Web API
       
In-Memory Demo Data
`

##  Sample API Response

`json
{
  "company": "ACME Manufacturing Corp",
  "site": "Factory-1", 
  "process": "PLT (Plastic Line Technology)",
  "location": "Industrial District, USA",
  "metrics": {
    "machinesRunning": 3,
    "totalMachines": 5,
    "activeWorkOrders": 3,
    "averageEfficiency": 85.6
  }
}
`

##  Developer

**Portfolio Project** - Demonstrates expertise in:
- Manufacturing software development
- .NET Core API design
- Industrial domain knowledge
- Real-time systems architecture
- RESTful web services

##  License

MIT License - Free for educational and demonstration purposes.

---

 **ACME Manufacturing Dashboard Demo** - Showcasing modern manufacturing technology solutions.

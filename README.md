# Fitness Booking System

A modern REST API for managing fitness classes, bookings, and member enrollments. Built with ASP.NET Core and Entity Framework, featuring in-memory database, AutoMapper for DTOs, and clean architecture patterns.

## 📋 Overview

The Fitness Booking System is a backend service designed to handle:
- Fitness class management (creation, updates, deletion)
- Member booking and enrollment tracking
- Class capacity management
- Booking cancellations and modifications
- Real-time availability checking

This system provides a RESTful API for frontend applications to integrate fitness class booking functionality.

## ✨ Features

### Core Functionality
- **Class Management** - Create, read, update, and delete fitness classes
- **Booking System** - Allow members to book available classes
- **Capacity Management** - Track class capacity and prevent overbooking
- **Member Management** - Manage member information and booking history
- **Schedule Management** - Display class schedules with time and instructor info
- **Real-time Updates** - Immediate reflection of bookings and cancellations

### API Features
- RESTful endpoint design
- Comprehensive error handling
- Input validation and sanitization
- CORS support for frontend integration
- Swagger/OpenAPI documentation

## 🏗️ Architecture

### Technology Stack
- **Framework**: ASP.NET Core (.NET)
- **Database**: Entity Framework Core with In-Memory Database
- **ORM**: Entity Framework Core
- **Mapping**: AutoMapper for DTO conversion
- **API Documentation**: Swagger/OpenAPI
- **Architecture Pattern**: Repository pattern with Service layer

### Project Structure
```
├── Controllers/           # API endpoints
├── Services/              # Business logic layer
├── Repositories/          # Data access layer
├── Models/                # Domain models
├── DTOs/                  # Data Transfer Objects
├── Data/                  # DbContext and database configuration
├── Program.cs             # Application startup and configuration
└── *.csproj              # Project file with dependencies
```

## 🚀 Getting Started

### Prerequisites
- .NET 6.0 or higher
- Visual Studio 2022 / VS Code
- REST client (Postman, Insomnia, or curl)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/Sam1rShaban1/FitnessBookingSystem.git
   cd FitnessBookingSystem
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:5001` (or configured port).

## 📡 API Endpoints

### Classes
- `GET /api/classes` - Get all fitness classes
- `GET /api/classes/{id}` - Get class by ID
- `POST /api/classes` - Create new class
- `PUT /api/classes/{id}` - Update class
- `DELETE /api/classes/{id}` - Delete class

### Bookings
- `GET /api/bookings` - Get all bookings
- `POST /api/bookings` - Create booking for a class
- `DELETE /api/bookings/{id}` - Cancel booking

### Members (if implemented)
- `GET /api/members` - Get all members
- `POST /api/members` - Register new member

## 📦 Dependencies

Key NuGet packages:
```xml
<ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="7.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="7.0.0" />
    <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.0" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
</ItemGroup>
```

## 🔄 Data Flow

1. **Request** → REST API endpoint
2. **Controller** → Validates and routes request
3. **Service Layer** → Executes business logic
4. **Repository** → Accesses data via Entity Framework
5. **In-Memory DB** → Stores/retrieves data
6. **AutoMapper** → Converts models to DTOs
7. **Response** → Returns JSON to client

## 📊 Database Models

### Class Model
```csharp
public class FitnessClass
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Instructor { get; set; }
    public DateTime ScheduleTime { get; set; }
    public int Capacity { get; set; }
    public int CurrentEnrollment { get; set; }
    public string Description { get; set; }
}
```

### Booking Model
```csharp
public class Booking
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public int MemberId { get; set; }
    public DateTime BookedDate { get; set; }
    public BookingStatus Status { get; set; }
}
```

## 🔐 Configuration

### Startup Configuration (Program.cs)
- In-memory database configuration
- AutoMapper profile registration
- Service and repository dependency injection
- Swagger documentation setup
- CORS policy configuration

### Database Context
```csharp
builder.Services.AddDbContext<FitnessBookingDbContext>(options =>
    options.UseInMemoryDatabase("FitnessBookingDb"));
```

## 📝 Example API Usage

### Create a Fitness Class
```bash
curl -X POST https://localhost:5001/api/classes \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Yoga Basics",
    "instructor": "Jane Doe",
    "scheduleTime": "2024-01-15T09:00:00",
    "capacity": 20,
    "description": "Beginner yoga class"
  }'
```

### Book a Class
```bash
curl -X POST https://localhost:5001/api/bookings \
  -H "Content-Type: application/json" \
  -d '{
    "classId": 1,
    "memberId": 5
  }'
```

## 🧪 Testing

Run tests with:
```bash
dotnet test
```

Consider adding unit tests for:
- Service layer business logic
- Repository data access
- API endpoint validation
- Error handling scenarios

## 🔧 Development Tips

### Adding New Features
1. Create model in Models/
2. Add DbSet to DbContext
3. Create Repository interface and implementation
4. Create Service interface and implementation
5. Create DTO for data transfer
6. Add mapping profile to AutoMapper
7. Create Controller with endpoints
8. Update Swagger documentation

### Error Handling
- Implement custom exception classes
- Use middleware for global error handling
- Return appropriate HTTP status codes
- Provide meaningful error messages

## 🐛 Known Issues & Future Improvements

### Current Limitations
- In-memory database - data persists only during session
- No authentication/authorization
- No payment processing
- Limited validation rules

### Planned Features
- SQL database integration (SQL Server/PostgreSQL)
- User authentication (JWT tokens)
- Role-based access control
- Email notifications for bookings
- Class cancellation and rescheduling
- Member feedback/reviews
- Instructor availability management
- Class capacity notifications

## 📚 Resources

### Documentation
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [AutoMapper Documentation](https://docs.automapper.org/)
- [Swagger/OpenAPI](https://swagger.io/)

### Related Projects
- Frontend web application for booking
- Mobile app integration
- Admin dashboard for class management

## 📄 License

This project is open source and available for educational and commercial use.

## 🤝 Contributing

Contributions are welcome! Please:
1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

## 📞 Support

For questions or issues:
- Check existing issues on GitHub
- Create a new issue with detailed description
- Include error messages and steps to reproduce

---

**Last Updated**: 2024  
**Version**: 1.0.0  
**Status**: Active Development

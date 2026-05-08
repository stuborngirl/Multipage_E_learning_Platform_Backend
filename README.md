# E-LEARNINGPLATFORM

This project is an E-Learning Platform built using ASP.NET Core Web API. It provides a structured way to manage courses, lessons, quizzes, and user interactions.

## Project Structure

The project is organized into several key directories:

- **Controllers**: Contains API controllers that handle incoming requests and return responses.
- **Data**: Contains the `ApplicationDbContext` for Entity Framework Core, which manages database connections and operations.
- **Models**: Contains the data models representing the entities in the application, such as users, courses, lessons, quizzes, questions, and results.
- **DTOs**: Contains Data Transfer Objects that define the data structure for transferring data between the client and server.
- **Profiles**: Contains AutoMapper profiles for mapping between models and DTOs.
- **Repositories**: Contains interfaces and implementations for data access, following the repository pattern.
- **Services**: Contains interfaces and implementations for business logic and service layer operations.
- **Helpers**: Contains utility classes for common functionalities, such as password hashing and API response formatting.
- **Middleware**: Contains custom middleware for handling exceptions and other cross-cutting concerns.
- **Migrations**: Contains Entity Framework Core migration files for database schema changes.

## Getting Started

1. Clone the repository or download the project files.
2. Navigate to the project directory:
   ```
   cd C:\Users\ANUSHKA\Desktop\Multipage_elerning_platform_backend
   ```
3. Restore the project dependencies:
   ```
   dotnet restore
   ```
4. Run the application:
   ```
   dotnet run
   ```

## API Endpoints

The API provides endpoints for managing:

- **Courses**: Create, read, update, and delete courses.
- **Lessons**: Manage lessons associated with courses.
- **Quizzes**: Create and manage quizzes for courses.
- **Questions**: Manage questions within quizzes.
- **Results**: Store and retrieve user results for quizzes.
- **Users**: Manage user accounts and authentication.

## Contributing

Contributions are welcome! Please feel free to submit a pull request or open an issue for any suggestions or improvements.

## License

This project is licensed under the MIT License. See the LICENSE file for more details.
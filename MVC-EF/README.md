# MVC-EF Project

A .NET Core MVC application demonstrating Entity Framework Core relationships (One-to-Many and Many-to-Many).

## Entity Relationships

The project models the following relationships:

### 1. One-to-Many: Department & Employee
- **Relationship**: A `Department` has many `Employees`, and an `Employee` belongs to one `Department`.
- **Implementation**:
  - `Department` class has a collection: `ICollection<Employee> Employees`.
  - `Employee` class has a foreign key: `int DepartmentId` and navigation property `Department Department`.

### 2. Many-to-Many: Movie & Actor
- **Relationship**: A `Movie` can have multiple `Actors`, and an `Actor` can act in multiple `Movies`.
- **Implementation**:
  - A join entity `MovieActor` is used to link them.
  - `MovieActor` contains `MovieId` and `ActorId`.
  - `Movie` class has `ICollection<MovieActor> MovieActors`.
  - `Actor` class has `ICollection<MovieActor> MovieActors`.
- **Display**: The UI handles this relation by allowing you to create links between Movies and Actors, displaying their names instead of IDs.

### 3. Independent Entities
- `Planet` and `Student` are currently standalone entities with no defined relationships in this context.

## Setup Instructions

Follow these steps to set up and run the project locally.

### Prerequisites
- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later.
- A compatible database (e.g., SQL Server LocalDB).

### Installation

1.  **Clone the repository**
    ```bash
    git clone https://github.com/Chaitanyahoon/MvcRelations.git
    cd MvcRelations
    ```

2.  **Configure Database**
    - Ensure your `appsettings.json` has the correct connection string for your local environment.

3.  **Apply Migrations**
    - Create the database and schema using Entity Framework tools.
    ```bash
    dotnet ef database update
    ```

4.  **Run the Application**
    ```bash
    dotnet run
    ```
    - The application will start, typically at `https://localhost:7044` (check console output for the exact port).

## Usage
- Navigate to `/Departments` and `/Employees` to manage the One-to-Many relationship.
- Navigate to `/Movies`, `/Actors`, and `/MovieActors` to manage the Many-to-Many relationship.

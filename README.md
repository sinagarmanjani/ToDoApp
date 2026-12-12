# ToDo App

A full-stack task management application built with **ASP.NET Core Web API**, **Angular**, and **Microsoft SQL Server**.

The application allows users to create, view, edit, delete, and manage tasks through a simple and responsive interface.

## Features

- Create new tasks
- View all tasks
- Edit existing tasks
- Delete tasks
- Mark tasks as completed or uncompleted
- Sort tasks by priority
- Filter tasks by completion status
- Set task priorities (Low, Medium, High)
- Set due dates
- Store tasks in a SQL Server database
- Handle API errors and display appropriate messages

## Technologies Used

### Backend
- C#
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- RESTful API

### Frontend
- Angular
- TypeScript
- HTML
- CSS
- Angular HttpClient

## Project Structure

The project consists of two main parts:

- **Backend:** ASP.NET Core Web API, responsible for application logic, API endpoints, and database operations.
- **Frontend:** Angular application, responsible for the user interface and communication with the backend API.

## Getting Started

### Prerequisites

Make sure you have installed:

- .NET SDK 11
- Node.js and npm
- Angular CLI
- Microsoft SQL Server
- An IDE such as JetBrains Rider or Visual Studio

### 1. Clone the Repository

```bash
git clone https://github.com/sinagarmanjani/ToDoApp.git
cd ToDoApp
```

### 2. Configure the Database

Open the backend `appsettings.json` file and update the connection string to match your SQL Server configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ToDoApp;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Run the Backend

Open a terminal in the backend project directory and run:

```bash
dotnet restore
dotnet run
```

The API will be available at the URL displayed in the terminal.

### 4. Run the Frontend

Open another terminal in the frontend directory:

```bash
npm install
ng serve
```

Open the application in your browser:

```text
http://localhost:4200
```

Make sure the backend is running before using the application.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks` | Retrieve all tasks |
| GET | `/api/tasks/{id}` | Retrieve a task by ID |
| POST | `/api/tasks` | Create a new task |
| PUT | `/api/tasks/{id}` | Update a task |
| PATCH | `/api/tasks/{id}` | Update task completion status |
| DELETE | `/api/tasks/{id}` | Delete a task |

## Future Improvements

- User authentication and authorization
- Improved responsive design
- Automated testing
- Deployment

## Author

**Sina Garmanjani**

GitHub: [@sinagarmanjani](https://github.com/sinagarmanjani)

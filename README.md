#  Event Registration API

A RESTful Web API built using ASP.NET Core Web API, Entity Framework Core, and SQL Server.

##  Features

- Create Event
- Update Event
- Delete Event
- Get All Events
- Get Event By Id
- Create Participant
- Update Participant
- Delete Participant
- Register Participant to Event
- Prevent Duplicate Registration
- SQL Server Database
- Entity Framework Core
- Swagger Documentation

---

## 🛠 Technologies

- ASP.NET Core 8
- C#
- Entity Framework Core
- SQL Server
- Swagger

---

## Database Design

### Events

| Column | Type |
|---------|------|
| Id | int |
| Title | nvarchar |
| Date | datetime |
| Location | nvarchar |

---

### Participants

| Column | Type |
|---------|------|
| Id | int |
| Name | nvarchar |
| Email | nvarchar |

---

### Registrations

| Column | Type |
|---------|------|
| Id | int |
| EventId | int |
| ParticipantId | int |
| RegistrationDate | datetime |

---

## API Endpoints

### Events

POST /api/events

GET /api/events

GET /api/events/{id}

PUT /api/events/{id}

DELETE /api/events/{id}

---

### Participants

POST /api/participants

GET /api/participants

GET /api/participants/{id}

PUT /api/participants/{id}

DELETE /api/participants/{id}

---

### Registrations

POST /api/registrations

GET /api/registrations

---

## Future Improvements

- JWT Authentication
- Authorization
- Pagination
- Search
- Filtering

---

## Author

Ibrahim

Computer Science Student

Backend .NET Developer

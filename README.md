This project is a backend API for a Library Management System (LMS).
It includes models, controllers, routing, and validation for managing:
- Books
- Readers
- Borrowings
This repo focuses on API structure only — no database or business logic yet.

## Project Structure
```
LMS/
│
├── Controllers/
│   ├── BookController.cs
│   ├── ReaderController.cs
│   └── BorrowingController.cs
│
├── Models/
│   ├── Book.cs
│   ├── Reader.cs
│   └── Borrowing.cs
│
├── Program.cs
├── appsettings.json
└── README.md
```


## Models (with Data Annotations)
### Book
Includes fields such as:
- Title
- Author
- Category
- TotalCopies
- AvailableCopies
- ISBN
- PublishedDate
  
### Reader
Includes fields such as:
- FirstName
- LastName
- Email
- PhoneNumber
- RegisteredDate
- Address
  
### Borrowing
Includes fields such as:
- BookId
- ReaderId
- BorrowDate
- DueDate
- ReturnDate
- OverdueCharge
All models include validation attributes such as:
[Required], [StringLength], [Range], [EmailAddress], [DataType].

 Controllers & Routes
Each controller contains 5 action methods matching Assignment 1:
### BookController
<img width="704" height="291" alt="image" src="https://github.com/user-attachments/assets/d3b7b232-7cec-493a-a8a6-a729f1db5964" />



### ReaderController
Same structure as BookController.

### BorrowingController
Same structure as BookController.
Each action returns a simple message (no logic yet), e.g.:
```
return Ok("GetAllBooks: return list of books");
```


## Testing With Postman
After running the project:
Example URLs:
```
GET     https://localhost:{port}/api/book
GET     https://localhost:{port}/api/book/1
POST    https://localhost:{port}/api/book
PUT     https://localhost:{port}/api/book/1
DELETE  https://localhost:{port}/api/book/1
```

Example POST body:
```
{
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "category": "Programming",
  "totalCopies": 5,
  "availableCopies": 5
}
```
For POST:
```
POST https://localhost:xxxx/api/reader
POST https://localhost:xxxx/api/borrowing
```

For PUT:
```
PUT https://localhost:xxxx/api/reader/1
PUT https://localhost:xxxx/api/borrowing/1
```

Make sure:
- Body → raw → JSON
- Header: Content-Type: application/json

#### Validation Testing
Try sending invalid data (e.g., missing required fields) to confirm model validation works.

## How to Run the Project
#### Using Visual Studio
- Open the solution
- Press F5 or Ctrl + F5
- Swagger will open automatically
- Test routes in Postman
  
#### Using VS Code
```
dotnet restore
dotnet build
dotnet run
```
 ### Mock JSON for Reader (POST or PUT)
 Example Reader JSON
 ```
{
  "id": 1,
  "firstName": "Sarah",
  "lastName": "Johnson",
  "email": "sarah.johnson@example.com",
  "phoneNumber": "403-555-7890",
  "registeredDate": "2024-01-15",
  "address": "123 Maple Street, Calgary, AB"
}
```

Another sample (if you want variety)
```
{
  "id": 2,
  "firstName": "David",
  "lastName": "Nguyen",
  "email": "david.nguyen@example.com",
  "phoneNumber": "587-222-3344",
  "registeredDate": "2023-11-02",
  "address": "45 Riverbend Drive, Airdrie, AB"
}
```


### Mock JSON for Borrowing (POST or PUT)
⚠️ Reminder
Your Borrowing model requires:
- bookId
- readerId
- borrowDate
- dueDate
Return date is optional.

#### Example Borrowing JSON
```
{
  "id": 1,
  "bookId": 5,
  "readerId": 1,
  "borrowDate": "2024-02-01",
  "dueDate": "2024-02-15",
  "returnDate": null,
  "overdueCharge": 0
}
```

Another sample
```
{
  "id": 2,
  "bookId": 3,
  "readerId": 2,
  "borrowDate": "2024-01-10",
  "dueDate": "2024-01-24",
  "returnDate": "2024-01-20",
  "overdueCharge": 0
}
```

Overdue example (if you want to test validation)
```
{
  "id": 3,
  "bookId": 10,
  "readerId": 4,
  "borrowDate": "2023-12-01",
  "dueDate": "2023-12-15",
  "returnDate": "2024-01-05",
  "overdueCharge": 12.50
}
```


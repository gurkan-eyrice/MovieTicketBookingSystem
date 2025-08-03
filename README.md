# ?? Windows Forms Movie Ticket Booking System (.NET 8.0)

This is a **Movie Ticket Booking System** developed using **.NET 8.0 Windows Forms**. The application allows users to register, login, view movies and purchase seats, while administrators can manage movies and genres.

## ?? Features

### ?? Authentication
- User **Register** & **Login** system
- Admin and user role separation

### ??? Admin Panel
- Add, update, delete, and list **Movies**
- Add, update, delete, and list **Genres**

### ?? User Panel
- View movies with:
  - Poster
  - Genre
  - Description
  - Available show dates
- Book tickets by selecting:
  - Movie
  - Date & Time
  - Seats (10x15 grid: A1 to J15)

### ?? Seat Selection System
- Visual seat map (10 rows × 15 columns)
- Users can only select unreserved seats
- Seats already chosen by others are **disabled**
- Users can **cancel their seats** if more than **10 minutes remain** before showtime
- If less than 10 minutes remain, cancellation is not allowed

## ??? Technologies Used

- [.NET 8.0](https://dotnet.microsoft.com/)
- Windows Forms
- Entity Framework / SQL Server
- WinForms Controls (Buttons, Grid, PictureBox, etc.)


## ??? Database Schema (Overview)

- **Users**
- **Movies**
- **Genres**
- **Seats**
- **Reservations**

## ?? Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/your-repo-name.git

## ?? Notes

- Register Admin username is Admin.
- Username is uniqe. Cannot be more than one.
- Seats are locked per showtime; each movie can have multiple showtime
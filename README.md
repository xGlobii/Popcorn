# Popcorn API & Web App

Popcorn is a personal web application for tracking movies and TV series, created to help manage your own media library and monitor watchlists.

This project was built to learn fullstack architecture, focusing on a C# .NET backend and a clean Blazor WebAssembly frontend interface.

---

## Screenshots

| Main Page | Profile |
| :---: | :---: |
| ![Main page view](Screenshots/main.png) | ![Profile](Screenshots/profile.png) |
| **Media List** | **Movie Details** |
| ![Media List](Screenshots/list.png) | ![Movie Details](Screenshots/details.png) |

---

## Tech Stack

### Backend
* **C# / .NET Core** - Main application logic and RESTful API architecture.
* **Entity Framework Core** - ORM (Object-Relational Mapping) for database interactions.
* **SQL Database** - Relational data storage.
* **Cookie-based sessions** - Server-side sessions stored in the database, identified by an HttpOnly cookie and validated by a custom authentication handler.
* **Google OAuth 2.0 / OpenID Connect** - Sign in with Google.

### Frontend
* **Blazor / Razor Components** - Component-based user interface.
* **Bootstrap** - Responsive styling and modern UI components.

### Testing
* **xUnit** - Unit tests for the service layer.
* **SQLite (in-memory)** - Isolated, throwaway database for each test.

### External Services
* **TMDB (The Movie Database) API** - External provider for movie/series metadata, posters, and descriptions.
* **Google Identity** - External login provider.

---

## Features

* **User Authentication:** Registration and login with email and password, or with a Google account. Existing accounts are linked to Google only when Google confirms the email address.
* **Session Management:** Sessions are stored in the database and kept in an HttpOnly, Secure cookie, with a sliding 7-day expiration and immediate invalidation on logout.
* **Library Management:** Tracking items with custom statuses (*Watched*, *To watch*).
* **Dynamic Filtering:** Filtering media by types (movies/series) or statuses using query parameters.
* **TMDB Integration:** Automatically fetching official posters and production details.
* **Dashboard:** Clean view presenting recent activity and statistical summaries.

---

## Architecture & Highlights

* **Separation of Concerns:** The app is split into a RESTful API and a frontend, ensuring a clean architecture and modularity.
* **DTO Data Transfer:** Utilizing Data Transfer Objects for secure and controlled data transfer between layers, protecting database models.
* **Routing & Parameters:** Filtering logic driven by HTTP query parameters.
* **Secure Sessions:** Only a SHA-256 hash of each session token is stored in the database, the cookie is not accessible from JavaScript.
* **Unit Tests:** Service-layer tests (authentication, library) run against an in-memory SQLite database.

---

## Configuration

Google login requires an OAuth client (type *Web application*) created in Google Cloud Console, with `https://localhost:7177/signin-google` as an authorized redirect URI. Store the credentials in User Secrets of the `Popcorn.Api` project:

```json
{
  "Authentication:Google:ClientId": "YOUR_CLIENT_ID",
  "Authentication:Google:ClientSecret": "YOUR_CLIENT_SECRET"
}
```

---

## License & Acknowledgements

This project is for educational purposes. Movie and series metadata and posters are provided by [TMDB](https://www.themoviedb.org/).
# 🧾 Welcome to Single-Page Application

This project is built using a modern tech stack that combines powerful server-side and client-side technologies:

## 🚀 Technologies Used

- **ASP.NET Core & C#** – Cross-platform server-side code
- **Angular & TypeScript** – Rich client-side interactivity
- **Bootstrap** – Responsive layout and styling

## 🛠️ Features

- **Token based authentication**  
  - Secured API api with JWT tokens.

- **Angular CLI Integration**  
  In development mode, there's no need to run `ng serve` manually. It runs in the background automatically, dynamically building client-side resources and refreshing the page when files are modified.

- **Efficient Production Builds**  
  In production mode:
  - Development-time features are disabled
  - `dotnet publish` automatically invokes `ng build`
  - Generates minified, ahead-of-time compiled JavaScript files for optimal performance

## 📁 ClientApp Directory

The `ClientApp` subdirectory is a standard Angular CLI application. You can:

- Open a command prompt in that directory
- Run any Angular CLI command (e.g., `ng test`)
- Use `npm` to install additional packages

---

Feel free to customize and extend this application to suit your needs. Happy coding!
using Microsoft.AspNetCore.Mvc;
using net_cv.Models;
using System.Collections.Generic;

namespace net_cv.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Cv()
        {
            var model = new CvModel
            {
                FullName = "Anton Vatkov",
                Role = "Full-Stack .NET Software Engineer",
                Email = "vatkov.it@gmail.com",
                Phone = "+359877234795",
                Location = "Studeno Kladence 16, Sofia, Bulgaria",
                LinkedIn = "https://linkedin.com/in/anton-vatkov-52875429a",
                GitHub = "https://github.com/TomiVerano",
                Summary = "I am a passionate Full-Stack .NET Software Engineer building modern web applications with .NET, Blazor, ASP.NET Core, and cloud technologies. I deliver robust, interactive, and scalable software solutions.",

                // Full-Stack .NET Skills
                Skills = new List<string>
                {
                    // Frontend
                    "Blazor WebAssembly",
                    "ASP.NET Core MVC / Razor Pages",
                    "HTML5 / CSS3 / Bootstrap",
                    "JavaScript / TypeScript",
                    "SignalR (real-time web apps)",

                    // Backend
                    "ASP.NET Core Web API",
                    "C# / .NET 8+",
                    "Dependency Injection & Middleware",
                    "Authentication / Authorization (JWT, OAuth2)",

                    // Database
                    "SQL Server / PostgreSQL",
                    "Entity Framework Core (EF Core)",
                    "LINQ / Dapper",
                    "Database Design & Optimization",

                    // Cloud & DevOps
                    "Microsoft Azure (App Service, Functions, Blob Storage)",
                    "Docker & Containerization",
                    "GitHub Actions / Azure DevOps",
                    "Version Control (Git)",

                    // Tools & Patterns
                    "Unit Testing (xUnit, NUnit)",
                    "Logging (Serilog, NLog)",
                    "Automapper / MediatR",
                    "gRPC / REST / JSON / XML",
                    "Agile / Scrum"
                },

                Education = new List<Education>
                {
                    new Education
                    {
                        Degree = "C# Full-Stack Developer",
                        Institution = "Telerik Academy",
                        Duration = "03/2012 - 2014",
                        Details = new List<string>
                        {
                            "ASP.NET Core MVC",
                            "ASP.NET Core Web API",
                            "SQL Server + EF Core",
                            "Blazor WebAssembly",
                            "Bootstrap / CSS / HTML",
                            "REST API Development"
                        }
                    }
                }
            };

            return View(model);
        }
    }
}

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using My_Potfolio_Website.Models;

namespace My_Potfolio_Website.Controllers
{
    public class Role
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
    }
    public class HomeController : Controller
    {
        private readonly string _ownerName = "Nesma Gamil Saif";
        private readonly string _cgpa = "3.53";

        private void setOwnerData()
        {
            ViewData["OwnerName"] = _ownerName;
        }

        public IActionResult Landing()
        {
            setOwnerData();
            return View();
        }

        public IActionResult Index()
        {
            ViewData["YourName"] = _ownerName;
            var roles = new List<Role>
            {
                new Role
                {
                    Title= "Software Engineering & Architecture",
                    Description= "Designing structured, maintainable software systems by applying engineering principles. I focus on clear requirements, modular architecture, and clean code practices that support scalability and long-term maintainability."
                },

                new Role
                {
                    Title= "Frontend Development",
                    Description= "Building intuitive and responsive user interfaces with modern web technologies. I aim for clean layouts, smooth interactions, and an experience that feels simple and natural across different devices."
                },

                new Role
                {
                    Title="Backend Development",
                    Description= "Developing secure and reliable server-side systems using frameworks and APIs. I handle data management, authentication, and core logic to ensure applications run efficiently and perform well under real-world conditions."
                }
            };

            ViewBag.Roles = roles;
            return View();
        }

        public IActionResult About()
        {
            setOwnerData();
            ViewData["CGPA"] = _cgpa;
            return View();
        }

        public IActionResult Contact()
        {
            setOwnerData();
            ViewData["Email"] = "nasooma2019@gmail.com";
            ViewData["Phone"] = "+601 7518 8614";
            ViewData["LinkedInUrl"] = "https://www.linkedin.com/in/nesma-gamil/";
            ViewData["LinkedInHandle"] = "linkedin.com/in/nesma-gamil/";
            ViewData["GitHubUrl"] = "https://github.com/Ruby744";
            ViewData["GitHubHandle"] = "github.com/Ruby744";
            ViewData["Location"] = "Sepang, Selangor, Malaysia";
            return View();
        }

        public IActionResult Portfolio()
        {
            setOwnerData();

            var projects = new List<Project>
            {
                new Project
                {
                    Title = "Smart Door Security System",
                    Technologies = "ESP32-CAM, Arduino IDE, SD Card, SMTP Email",
                    Duration = "March 2024 - July 2024",
                    Features = new List<string>
                    {
                        "Captures visitor images with ESP32-CAM",
                        "Saves photos to SD card",
                        "Sends email notifications with attachments",
                        "Integrated door sensor, buzzer, push button, and countdown system"
                    }
                },
                new Project
                {
                    Title = "Performance Testing for Login Page",
                    Technologies = "Apache JMeter",
                    Duration = "June 2024",
                    Features = new List<string>
                    {
                        "Designed load test scenarios for login functionality",
                        "Configured thread groups and samplers",
                        "Collected response time, throughput, and error rate metrics",
                        "Interpreted performance results to identify bottlenecks"
                    }
                },
                new Project
                {
                    Title = "Bakery Blog Website",
                    Technologies = "HTML, CSS, JavaScript",
                    Duration = "October 2023 - December 2023",
                    Features = new List<string>
                    {
                        "Vintage-themed blog layout for bakery posts",
                        "Responsive design for mobile and desktop",
                        "Image gallery showcasing products",
                        "Clean, minimal navigation for readability"
                    }
                },
                new Project
                {
                    Title = "Trading Company Website (Prototype)",
                    Technologies = "HTML, CSS, JavaScript",
                    Duration = "July 2023 - September 2023",
                    Features = new List<string>
                    {
                        "Multi-page company profile structure",
                        "Product listing for international trading services",
                        "Basic contact and inquiry page",
                        "Improved usability with simple, lightweight UI"
                    }
                },
                new Project
                {
                    Title = "SWE303 Cultural Video Editing Project",
                    Technologies = "Reaper, Adobe Premiere Pro",
                    Duration = "May 2024",
                    Features = new List<string>
                    {
                        "Edited a full cultural showcase video",
                        "Mixed and balanced audio tracks using Reaper",
                        "Created smooth transition sequences in Premiere Pro",
                        "Added titles, subtitles, and color adjustments"
                    }
                },

                new Project
                {
                    Title = "Software Project Management Assignment (SWE205)",
                    Technologies = "Microsoft Word, Project Management Tools",
                    Duration = "April 2024 - June 2024",
                    Features = new List<string>
                    {
                        "Developed a complete cost estimation and budgeting plan",
                        "Designed a quality management strategy for a software project",
                        "Created scope management documents and work breakdown structures",
                        "Compiled structured academic documentation with proper references"
                    }
                }
            };

            return View(projects);
        }
    }

}


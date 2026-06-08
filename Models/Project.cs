using System.Collections.Generic;

namespace My_Potfolio_Website.Models
{
    public class Project
    {
        public required string Title { get; set; }
        public required string Technologies { get; set; }
        public required string Duration { get; set; }
        public required List<string> Features { get; set; }
    }
}
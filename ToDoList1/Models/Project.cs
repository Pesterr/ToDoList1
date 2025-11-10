using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList1.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
    public Project Clone()
        {
            return new Project
            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Description
            };
        }
    }
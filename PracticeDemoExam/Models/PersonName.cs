using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeDemoExam.Models
{
    public record PersonName(string LastName, string FirstName, string? MiddleName)
    {
        public string FullName => string.Join(' ', new[] { LastName, FirstName, MiddleName }.Where(p => !string.IsNullOrWhiteSpace(p)));
    }
}

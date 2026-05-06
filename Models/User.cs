using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanknotopiaFirebase.Models
{
    public class User
    {
        [JsonIgnore]
        public string? FirebaseId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserMobile { get; set; }
        public string? UserPass { get; set; }
        public bool IsAdmin { get; set; } = false;
        public DateTime RegDate { get; set; }
    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanknotopiaFirebase.Models
{
    public class Banknote
    {
        [JsonIgnore]
        public string? FirebaseKey { get; set; }
        public string? PicUrl1 { get; set; }
        public string? PicUrl2 { get; set; }
        public string? Continent { get; set; }
        public string? Country { get; set; }
        public string? Name { get; set; }
        public int Value { get; set; }
        public int Year { get; set; }
        public string? UserId { get; set; }
    }
}

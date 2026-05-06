using Firebase.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanknotopiaFirebase.Service.DBService.Firebase
{
    public class FirebaseRealtimeService : IDbInstance
    {
        protected FirebaseClient? _firebaseClient;

        public FirebaseRealtimeService()
        {
            _firebaseClient = new FirebaseClient("https://usersdb-f58c1-default-rtdb.europe-west1.firebasedatabase.app/"); 
        }

        public string Info()
        {
            return "Type: Google Firebase RealTime Database client";
        }
    }
}

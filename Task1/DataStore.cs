using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    using System.Collections.Generic;

    public static class DataStore
    {
        public static Feedback Current = new Feedback();

        public static List<Feedback> AllFeedbacks = new List<Feedback>();
    }
}

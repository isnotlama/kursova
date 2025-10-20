using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KahootLikeApp
{
    public class Test
    {
        public int Id { get; set; }
        public string TestName { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();
    }
}

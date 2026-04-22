using System;
using System.Collections.Generic;
using System.Text;

namespace learn_platform.models
{
    internal class Traniers : Users
    {
        
        public string Experience {  get; set; }
        public List<Courses>Courses=new List<Courses>();
    }
}

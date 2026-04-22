using System;
using System.Collections.Generic;
using System.Text;

namespace learn_platform.models
{
    internal class Students: Users
    {
       
        public int level {  get; set; }
        public List<Enrollment>enrollments=new List<Enrollment>();
    }
   
  
}

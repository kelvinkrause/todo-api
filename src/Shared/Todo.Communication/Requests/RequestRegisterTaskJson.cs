using System;
using System.Collections.Generic;
using System.Text;

namespace Todo.Communication.Requests
{
    public class RequestRegisterTaskJson
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Asp256.Models.Whisky
{
    public class Whisky
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Region { get; set; }

        [Display(Name = "Tipo")]
        public string TypeName { get; set; }
        public string Age { get; set; }
        public int DistilleryID { get; set; }
        public string DistilleryName { get; }
    }

    public class vWhisky
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Region { get; set; }

        [Display(Name = "Tipo")]
        public string TypeName { get; set; }
        public string Age { get; set; }

        [Display(Name = "Destileria")]
        public string DistilleryName { get; set; }
    }
}

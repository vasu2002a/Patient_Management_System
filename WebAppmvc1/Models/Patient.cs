using System.ComponentModel.DataAnnotations;

namespace WebAppmvc1.Models
{
    public class Patient
    {
        [Range(maximum:100,minimum:1,ErrorMessage ="Pid is Required must be between 1 to 100")]
     public int Pid{ get; set; }
        [Required(ErrorMessage ="Fname is Required")]
        public string Fname { get; set; }
        [Required(ErrorMessage ="Lname is Required")]
        public string Lname {  get; set; }

        [Range (maximum:52,minimum:18, ErrorMessage="Age must be 18 to 52")]
        public int Age {  get; set; }
        [Required(ErrorMessage ="Bg is Requires")]
        public string Bg {  get; set; }
        
        
    }
}

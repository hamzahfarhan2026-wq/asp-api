using asp_api.Model.Enum;

namespace asp_api.Model.Entity
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;


        public studentenum studentstatus
        { get; set; } = studentenum.Active;

    }
}

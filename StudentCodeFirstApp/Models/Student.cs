using System;

namespace StudentCodeFirstApp
{
    public class Student
    {
        // Entity Framework reconocerá automáticamente esta propiedad como la Llave Primaria (Primary Key)
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
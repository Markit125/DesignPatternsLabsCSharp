using StudentAndTeacherTest;

class Program
{
    public static void Main(string[] args)
    {
        Person person = new Person();
        person.Greet();

        Student student = new Student();
        student.SetAge(22);

        student.Greet();
        student.ShowAge();
        student.Study();

        Teacher teacher = new Teacher();

        teacher.SetAge(42);
        teacher.Greet();
        teacher.Explain();
    }
}

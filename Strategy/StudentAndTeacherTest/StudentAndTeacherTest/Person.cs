namespace StudentAndTeacherTest
{
    internal class Person
    {
        protected int _age;

        public void Greet()
        {
            Console.WriteLine("Hello!");
        }

        public void SetAge(int age)
        {
            _age = age;
        }
    }
}

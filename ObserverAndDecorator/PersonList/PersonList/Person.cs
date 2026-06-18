namespace PersonList
{
    internal class Person
    {
        private string _name;
        private uint _age;

        public Person(string name, uint age)
        {
            _name = name;
            _age = age;
        }

        public override string ToString()
        {
            return $"{_name} - {_age}";
        }
    }
}

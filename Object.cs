namespace Human_NS
{
    public class Human
    {
        public string Name = string.Empty;
        public int Age = 0;
        public string Ph_number = string.Empty;
        private string Password = string.Empty;

        public Human(string name, int age, string ph_number, string password)
        {
            Name = name;
            Age = age;
            Ph_number = ph_number;
            Password = password;    
        }
        public void Run(string name)
        {
            System.Console.WriteLine($"{name} is Running");
        }

        public void Change_Password(string new_password)
        {
            Password = new_password;
        }
    }
}

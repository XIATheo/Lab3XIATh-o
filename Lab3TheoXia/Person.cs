using System;

namespace Lab3TheoXia
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }
        private int _age;
        public int Age
        {cd ..
            get { return _age; }
            set
            {
                if (value >= 0)
                {
                    _age = value;
                }
                else
                {
                    Console.WriteLine("Âge invalide. Valeur par défaut : 0.");
                    _age = 0;
                }
            }
        }
        public Person(string firstName, string lastName, int age, string city)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            City = city;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Nom : {FirstName} {LastName} | Âge : {Age} ans | Ville : {City}");
        }
        public void CelebrateBirthday()
        {
            Age++;
            Console.WriteLine($"Joyeux anniversaire {FirstName} ! Tu as maintenant {Age} ans.");
        }
    }
}
using System;

namespace Lab3TheoXia
{
    public class Person
    {
        // Propriétés auto-implémentées (Getter et Setter)
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }

        // Propriété avec Getter/Setter explicite et validation
        private int _age;
        public int Age
        {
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

        // Constructeur
        public Person(string firstName, string lastName, int age, string city)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            City = city;
        }

        // Méthode 1 : Afficher les informations
        public void DisplayInfo()
        {
            Console.WriteLine($"Nom : {FirstName} {LastName} | Âge : {Age} ans | Ville : {City}");
        }

        // Méthode 2 : Incrémenter l'âge
        public void CelebrateBirthday()
        {
            Age++;
            Console.WriteLine($"Joyeux anniversaire {FirstName} ! Tu as maintenant {Age} ans.");
        }
    }
}
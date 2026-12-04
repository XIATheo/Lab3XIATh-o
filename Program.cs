using System;

namespace Lab3TheoXia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instanciation des objets Person
            Person person1 = new Person("Théo", "Xia", 20, "Toronto");
            Person person2 = new Person("Marie", "Dupont", 22, "Montréal");

            // Appel des méthodes
            person1.DisplayInfo();
            person1.CelebrateBirthday();

            Console.WriteLine();

            person2.DisplayInfo();
            person2.CelebrateBirthday();
        }
    }
}
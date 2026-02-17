using System;

namespace ClubInterface
{
    interface IClub
    {
        int Id { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }

        string Fullname();
    }

    internal class Program
    {
        class ClubMember : IClub
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }

            public string ClubName { get; set; }
            public string Role { get; set; }
            public bool IsRemote { get; set; }

            public ClubMember()
            {
                Id = 0;
                FirstName = "";
                LastName = "";
                ClubName = "";
                Role = "";
                IsRemote = false;
            }

            public ClubMember(int id, string firstName, string lastName,
                              string clubName, string role, bool isRemote)
            {
                Id = id;
                FirstName = firstName;
                LastName = lastName;
                ClubName = clubName;
                Role = role;
                IsRemote = isRemote;
            }

            public string Fullname()
            {
                return FirstName + " " + LastName;
            }

            public void DisplayMember()
            {
                Console.WriteLine("ID: " + Id);
                Console.WriteLine("Name: " + Fullname());
                Console.WriteLine("Club: " + ClubName);
                Console.WriteLine("Role: " + Role);
                Console.WriteLine("Remote Member: " + IsRemote);
            }
        }

        static void Main(string[] args)
        {
            ClubMember member1 = new ClubMember(1, "Wabanung", "Bussey", "Book Club", "President", true);
            member1.DisplayMember();

            Console.ReadLine();
        }
    }
}

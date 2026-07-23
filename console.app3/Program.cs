using System;

namespace StudentDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            harshastudent s1 = new harshastudent();

            s1.AcceptStudentDetails();
            s1.DisplayStudentDetails();

            Console.ReadLine();
        }
    }

    class harshastudent
    {
        public int id;
        public string name;
        public double per;
        private double fees;
        public bool IsScholarship;
        const double scholarship = 0.25;

        public harshastudent()
        {
            fees = 50000;
        }


        public void AcceptStudentDetails()
        {
            Console.Write("Enter Student ID: ");
            id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            name = Console.ReadLine();

            Console.Write("Enter Percentage: ");
            per = Convert.ToDouble(Console.ReadLine());

            if (per >= 75)
            {
                IsScholarship = true;
                fees = fees - (fees * scholarship);
            }
            else
            {
                IsScholarship = false;
            }
        }

        // Method to display student details
        public void DisplayStudentDetails()
        {
            Console.WriteLine("\nStudent Details");
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Percentage: " + per);
            Console.WriteLine("Scholarship: " + (IsScholarship ? "Eligiable" : "Non Eligiable"));
            Console.WriteLine("Fees: " + fees);
        }
    }
}
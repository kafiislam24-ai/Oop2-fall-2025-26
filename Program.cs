using System;

namespace labtask_1
{
    abstract class Member
    {
        public string name;
        public int memberId;

        public Member(string name, int memberId)
        {
            this.name = name;
            this.memberId = memberId;
        }

        public abstract double CalculateFee();
    }

    class StudentMember : Member
    {
        public StudentMember(string name, int memberId) : base(name, memberId) { }

        public override double CalculateFee()
        {
            return 300;
        }
    }

    class RegularStudent : Member
    {
        public RegularStudent(string name, int memberId) : base(name, memberId) { }

        public override double CalculateFee()
        {
            return 500;
        }
    }

    class Program
    {
        static void Main()
        {
            Member s = new StudentMember("KAFI", 21);
            Member r = new RegularStudent("Niloy", 22);

            Console.WriteLine("Student Member Fee: " + s.CalculateFee());
            Console.WriteLine("Regular Member Fee: " + r.CalculateFee());
        }
    }
}

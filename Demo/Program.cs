namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<Student>students =new List<Student>();

            new Student(11, "Ahmed", 100);

            new Student(22, "Ali", 200);
           
            new Student(33, "Omar", 300);
            

            Student.Display();
        }
    }
}

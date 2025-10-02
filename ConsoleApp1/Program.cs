namespace ConsoleApp1
{
    internal class Program
    {

        public Lazy<Program> Instance = new Lazy<Program>();
        class Person { public string Name = ""; }

        static void Replace(ref Person person)
        {
            person = new Person { Name = "John" }; // ← Это изменение **не видит** вызывающий код
        }

        static void Main(string[] args)
        {
            string r = null;
            var r1 = r is not string;
            r = "";
            var r3 = r is string;
            var r2 = r is bool;


            DateTime? date = null;
            DateTime date2 = DateTime.Now;
            TimeSpan? span = null;

            var t = date == date2;
            var t1 = date >= date2;
            var t3 = date2 + span;
            date = DateTime.Now;
            var t2 = date == date2;

            Person p = new Person { Name = "Alice" };
            Replace(ref p);
            Console.WriteLine(p.Name);
            
        }
    }

}
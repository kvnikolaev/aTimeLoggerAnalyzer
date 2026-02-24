
using System.Text;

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

        static StringBuilder _editableLine = new StringBuilder();
        static (bool Accepted, string? Result) DrawEditableLine((int left, int top)? position = null, string? text = null)
        {
            int baseLeft = 0, baseTop = 0;
            if (position != null)
            {
                (baseLeft, baseTop) = position.Value;
                Console.SetCursorPosition(baseLeft, baseTop);
            }
            _editableLine.Clear();
            _editableLine.Append(text);

            bool needRedraw = true;
            int currentLeft = 0;
            int charIndex = 0;
            while (true)
            {
                // перерисовка строки
                if (needRedraw)
                {
                    needRedraw = false;

                    currentLeft = Console.CursorLeft;
                    Console.CursorVisible = false;
                    Console.SetCursorPosition(baseLeft, baseTop);
                    Console.Write(_editableLine);
                    if ((_editableLine.Length + baseLeft) < Console.WindowWidth) Console.Write(new string(' ', Console.WindowWidth - _editableLine.Length - baseLeft));
                    Console.SetCursorPosition(currentLeft, baseTop);
                    Console.CursorVisible = true;
                }

                charIndex = Console.CursorLeft - baseLeft;
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);
                switch (key.Key)
                {
                    case ConsoleKey.Escape:
                        return (false, null);
                    case ConsoleKey.Enter:
                        return (true, _editableLine.ToString());

                    case ConsoleKey.LeftArrow:
                        if (Console.CursorLeft > baseLeft)
                            Console.CursorLeft -= 1;
                        break;
                    case ConsoleKey.RightArrow:
                        if (Console.CursorLeft < _editableLine.Length + baseLeft)
                            Console.CursorLeft += 1;
                        break;
                    case ConsoleKey.End:
                        Console.CursorLeft = _editableLine.Length + baseLeft;
                        break;

                    case ConsoleKey.Backspace:
                        //charIndex = Console.CursorLeft - baseLeft;
                        if (charIndex <= _editableLine.Length && Console.CursorLeft > baseLeft)
                        {
                            _editableLine.Remove(charIndex - 1, 1);
                            Console.CursorLeft -= 1;
                            needRedraw = true;
                        }
                        break;
                    case ConsoleKey.Delete:
                        //charIndex = Console.CursorLeft - baseLeft;
                        if (charIndex < _editableLine.Length && Console.CursorLeft >= baseLeft)
                        {
                            _editableLine.Remove(charIndex, 1);
                            needRedraw = true;
                        }
                        break;

                    default:
                        if (!char.IsControl(key.KeyChar))
                        {
                            //charIndex = Console.CursorLeft - baseLeft;
                            _editableLine.Insert(charIndex, key.KeyChar);
                            Console.CursorLeft += 1;
                            needRedraw = true;
                        }
                        break;

                }
            }
        }

        static void NotMain(string[] args)
        {
            while (true) {
                Console.WriteLine(); Console.WriteLine();
                Console.Write(new string('-', 9));
                Console.Write('>');
                var text = DrawEditableLine((10, 2), "Hello");
                Console.WriteLine(); //!!
                if (text.Accepted)
                    Console.WriteLine("Введено: " + text.Result);
            }
            return;



















            //var tgsfg = Console.OutputEncoding;
            //Console.WriteLine(tgsfg);
            //Console.OutputEncoding = System.Text.Encoding.UTF8;
            ////Console.OutputEncoding = tgsfg;
            //Console.WriteLine(Console.OutputEncoding);
            //Console.WriteLine('\u2502'); // │
            //Console.WriteLine('\u2503');
            //Console.WriteLine('\u251C'); // ├
            //Console.WriteLine('\u2520'); // ┠ 
            //Console.WriteLine('\u2514'); // └
            //Console.WriteLine('\u2524'); // ┤
            //Console.WriteLine('\u2534'); // ┴
            //Console.WriteLine('\u2544'); //
            //Console.WriteLine('\u2554'); //
            //Console.WriteLine('\u2564'); //
            //string r = null;
            //var r1 = r is not string;
            //r = "";
            //var r3 = r is string;
            //var r2 = r is bool;


            //DateTime? date = null;
            //DateTime date2 = DateTime.Now;
            //TimeSpan? span = null;

            //var t = date == date2;
            //var t1 = date >= date2;
            //var t3 = date2 + span;
            //date = DateTime.Now;
            //var t2 = date == date2;

            //Person p = new Person { Name = "Alice" };
            //Replace(ref p);
            //Console.WriteLine(p.Name);
            
        }
    }

}
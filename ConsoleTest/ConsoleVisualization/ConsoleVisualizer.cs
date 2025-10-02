using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleTest.DataManager;
using ConsoleTest.Validation;

namespace ConsoleTest.ConsoleVisualization
{
    internal class ConsoleVisualizer
    {
        public void Activate(RecordsManager recordsManager)
        {
            var t = recordsManager.Records.Select(record => record.ToString()).ToArray();
            RunLess(recordsManager.Records.ToArray());
        }

        private void Run()
        {
            /*
             * первый раз вывели текстс
             * проверяем нажатие кнопки на перемещение -> заново выводим текст
             * если кнопка не перемещение вводим текст
             * считываем интер и парсим команду
             */
        }

        private void RunLess(IValidationObject[] records)
        {
            if (records == null) throw new ArgumentNullException(nameof(records));

            int top = 0; // индекс первой отображаемой строки
            var inputBuffer = new StringBuilder();

            bool needRedraw = true;

            while (true)
            {
                // пересчитываем размеры на случай изменения окна
                int width = Console.WindowWidth;
                int height = Console.WindowHeight;
                int pageSize = Math.Max(1, height - 2);  // строк на экране (минус статус и командная строка)

                // ограничиваем top
                int maxTop = Math.Max(0, records.Length - pageSize);
                if (top > maxTop) top = maxTop;
                if (top < 0) top = 0;

                if (needRedraw)
                {
                    needRedraw = false;
                    RedrawAll(records, top, pageSize, width, inputBuffer.ToString());
                }

                // ввод клавиши
                ConsoleKeyInfo key = Console.ReadKey(intercept: false);

                switch (key.Key)
                {
                    case ConsoleKey.DownArrow:
                        top += 1;
                        needRedraw = true;
                        continue;

                    case ConsoleKey.UpArrow:
                        top -= 1;
                        needRedraw = true;
                        continue;

                    case ConsoleKey.PageDown:
                        top += pageSize;
                        needRedraw = true;
                        continue;

                    case ConsoleKey.PageUp:
                        top -= pageSize;
                        needRedraw = true;
                        continue;

                    case ConsoleKey.Home:
                        top = 0;
                        needRedraw = true;
                        continue;

                    case ConsoleKey.End:
                        top = maxTop;
                        needRedraw = true;
                        continue;

                    case ConsoleKey.Backspace:
                        if (inputBuffer.Length > 0) 
                            inputBuffer.Remove(inputBuffer.Length - 1, 1);
                        DrawCommandLine(inputBuffer.ToString(), width);
                        break;

                    case ConsoleKey.Enter:
                        // ExecuteCommand() тут можно обработать введённую команду, для примера просто очищаем буфер
                        inputBuffer.Clear();
                        DrawCommandLine(inputBuffer.ToString(), width);
                        break;

                    default:
                        if (!char.IsControl(key.KeyChar))
                        {
                            inputBuffer.Append(key.KeyChar);
                            //!!DrawInputLine(inputBuffer.ToString(), width, pageSize + 1);
                        }
                        break;
                }
            }
        }

        static void RedrawAll(IValidationObject[] records, int top, int pageSize, int width, string input)
        {
            if (Console.WindowHeight <= 3 || Console.WindowWidth <= 5) return;

            Console.SetCursorPosition(0, 0);

            // контент
            for (int i = 0; i < pageSize; i++)
            {
                int idx = top + i;
                if (idx >= records.Length) break;
                var record = records[idx];
                
                ConsoleColor color = ConsoleColor.Green;
                if (record.IsError) color = ConsoleColor.Red;
                else if (record.IsWarning) color = ConsoleColor.Yellow;
                
                WriteClipped(idx, record.ToString(), width, color);
            }

            DrawStatusBar(top, pageSize, records.Length, width);
            DrawCommandLine(input, width);
        }

        static void WriteClipped(int index, string? text, int width, ConsoleColor color)
        {
            if (text == null) text = string.Empty;
            else text = string.Format("{0} - {1}", index, text);

            var fg = Console.ForegroundColor;
            Console.ForegroundColor = color;

            if (text.Length > width)
            {
                Console.WriteLine(text.Substring(0, width - 1) + '…');
            }
            else
            {
                Console.Write(text);
                if (text.Length < width) Console.Write(new string(' ', width - text.Length));
                Console.WriteLine();
            }

            Console.ForegroundColor = fg;
        }

        static void DrawStatusBar(int top, int pageSize, int total, int width)
        {
            int from = Math.Min(total, top + 1);
            int to = Math.Min(total, top + pageSize);
            int percent = total == 0 ? 100 : (int)Math.Round((double)to * 100 / total);

            string status =
                $" less — Lines {from}-{to} of {total}  ({percent}%)   Keys: ↑/↓ PgUp/PgDn Home/End";

            // обрезаем/заполняем статус до ширины
            if (status.Length > width) status = status.Substring(0, width);
            if (status.Length < width) status = status + new string(' ', width - status.Length);

            var (fg, bg) = (Console.ForegroundColor, Console.BackgroundColor);
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.Gray;

            // ставим курсор на последнюю строку
            int statusRow = Math.Max(0, Console.WindowHeight - 1);
            Console.SetCursorPosition(0, statusRow);
            Console.Write(status);

            Console.ForegroundColor = fg;
            Console.BackgroundColor = bg;
        }

        static void DrawCommandLine(string input, int width)
        {
            var text = "> " + input;
            
            Console.SetCursorPosition(0, Console.WindowHeight - 2);
            Console.Write(text);
            if (text.Length < width) Console.Write(new string(' ', width - text.Length));
            Console.SetCursorPosition(text.Length, Console.WindowHeight - 2);
        }
    }
}

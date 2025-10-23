using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleTest.ConsoleVisualization.Commands;
using ConsoleTest.DataManager;
using ConsoleTest.Validation;

namespace ConsoleTest.ConsoleVisualization
{
    internal class ConsoleVisualizer
    {
        private CommandProcessor _commandProcessor;
        private RecordsManager _recordsManager;

        public void Activate(RecordsManager recordsManager)
        {
            _recordsManager = recordsManager;
            _commandProcessor = new CommandProcessor((recordsManager, this));

            Console.OutputEncoding = System.Text.Encoding.UTF8; //!! вернуть старую кодировку
            RunLess(recordsManager.Records);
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

        private void RunLess(IList<IValidationObject> records)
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
                int maxTop = Math.Max(0, records.Count - pageSize);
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
                        if (!string.IsNullOrWhiteSpace(inputBuffer.ToString()))
                        {
                            var words = inputBuffer.ToString().Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            _commandResultBuffer = _commandProcessor.TryExecuteCommand(words[0], words[1..]);
                        }

                        inputBuffer.Clear();
                        needRedraw = true;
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

        static void RedrawAll(IList<IValidationObject> records, int top, int pageSize, int width, string input)
        {
            if (Console.WindowHeight <= 3 || Console.WindowWidth <= 5) return;

            Console.SetCursorPosition(0, 0);

            // контент
            for (int i = 0; i < pageSize; i++)
            {
                int idx = top + i;
                if (idx >= records.Count) break;
                var record = records[idx];
                
                ConsoleColor color = ConsoleColor.Green;
                if (record.IsError) color = ConsoleColor.Red;
                else if (record.IsWarning) color = ConsoleColor.Yellow;
                
                WriteClipped(idx, record.ToString(), width, color);
            }

            if (_commandResultBuffer != null)
            {
                HandleCommandResult(_commandResultBuffer, width);
                _commandResultBuffer = null;
            }
            else
                DrawStatusBar(top, pageSize, records.Count, records.Count(x => x.IsValid), width);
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
        
        #region Status Bars
        static void DrawStatusBar(int top, int pageSize, int total, int validCount, int width)
        {
            int from = Math.Min(total, top + 1);
            int to = Math.Min(total, top + pageSize);
            int percent = total == 0 ? 100 : (int)Math.Round((double)to * 100 / total);

            string status =
                $" less — Lines {from}-{to} of {total}  ({percent}%)   Keys: ↑/↓ PgUp/PgDn Home/End";
            int messageLength = status.Length;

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
            DrawCounter(statusRow, messageLength + 3, total, validCount);

            Console.ForegroundColor = fg;
            Console.BackgroundColor = bg;
        }

        static void DrawCounter(int top, int left, int total, int validCount)
        {
            Console.SetCursorPosition(left, top);
            Console.Write($"{validCount}/{total}");
        }

        static void DrawAcceptDeclineBar(int width)
        {
            string status =
                $" Accept: Enter    Decline: Esc";

            if (status.Length > width) status = status.Substring(0, width);
            if (status.Length < width) status = status + new string(' ', width - status.Length);

            var (fg, bg) = (Console.ForegroundColor, Console.BackgroundColor);
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.Gray;

            int statusRow = Math.Max(0, Console.WindowHeight - 1);
            Console.SetCursorPosition(0, statusRow);
            Console.Write(status);

            Console.ForegroundColor = fg;
            Console.BackgroundColor = bg;
        }
        #endregion

        private static CommandResult? _commandResultBuffer = null;
        static void HandleCommandResult(CommandResult result, int width)
        {
            if (result.ExitCode == ExitCode.Canceled) return;

            string text = result.VisualMessage ?? result.Exception?.Message ?? "????";
            // обрезаем/заполняем статус до ширины
            if (text.Length > width) text = text.Substring(0, width);
            if (text.Length < width) text = text + new string(' ', width - text.Length);

            var (fg, bg) = (Console.ForegroundColor, Console.BackgroundColor);
            switch (result.ExitCode)
            {
                case ExitCode.Fail:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case ExitCode.Done:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
            }
            Console.BackgroundColor = ConsoleColor.Gray;

            // ставим курсор на последнюю строку
            int statusRow = Math.Max(0, Console.WindowHeight - 1);
            Console.SetCursorPosition(0, statusRow);
            Console.Write(text);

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

        public bool EditScreen(IValidationObject record)
        {
            var currentPosition = DrawRecordInfo(record);
            DrawAcceptDeclineBar(Console.WindowWidth);

            currentPosition.Left = 0;
            currentPosition.Top += 1;
            var commandResult = DrawEditableLine(currentPosition, record.ToString());

            if (commandResult.Accepted)
            {
                //_recordsManager.
                _recordsManager.EditRecord(record.Index, commandResult.Result);
                //!! временная говноконструкция
                if (_recordsManager.HasModifies)
                {
                    _recordsManager.WriteModifies();
                }
                //^^
                return true;
            }
            else return false;
        }

        public bool EditScreen(IValidationObject record, IValidationObject newRecord)
        {
            DrawRecordInfo(record, newRecord);
            DrawAcceptDeclineBar(Console.WindowWidth);
            
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.Escape:
                        return false;
                    case ConsoleKey.Enter:
                        _recordsManager.EditRecord(record.Index, newRecord);
                        //!! временная говноконструкция
                        if (_recordsManager.HasModifies)
                        {
                            _recordsManager.WriteModifies();
                        }
                        //^^
                        return true;
                }
            }
        }

        static (int Left, int Top) DrawRecordInfo(IValidationObject record, IValidationObject? newRecord = null)
        {
            Console.Clear();
            Console.SetCursorPosition(0, 0);
            var originFields = record.OriginFields is null ? "?" : string.Join(", ", record.OriginFields);
            var text = "Origin: " + originFields;
            Console.WriteLine(text + new string(' ', Console.WindowWidth - text.Length));
            text = "Parsed: " + record.ToString();
            Console.WriteLine(text + new string(' ', Console.WindowWidth - text.Length));

            if (record.ValidationResults.Count != 0)
            {
                int index = 0;
                string lastLine = "";
                var ordered = record.ValidationResults.OrderByDescending(x => x.ErrorLevel);
                foreach (var vr in ordered)
                {
                    if (index == (record.ValidationResults.Count - 1))
                    {
                        lastLine = vr.ToString();
                        break;
                    }
                    index++;
                    text = new string(' ', 8) + '\u251C' + vr; // u251C ├
                    Console.WriteLine(text + new string(' ', Console.WindowWidth - text.Length));
                }
                text = new string(' ', 8) + '\u2514' + lastLine;//record.ValidationResults.ElementAt(^1); // └
                Console.WriteLine(text + new string(' ', Console.WindowWidth - text.Length));
            }
            if (newRecord != null)
                Console.WriteLine("Fixed:  " + newRecord.ToString());

            return Console.GetCursorPosition();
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
                        if (charIndex <= _editableLine.Length && Console.CursorLeft > baseLeft)
                        {
                            _editableLine.Remove(charIndex - 1, 1);
                            Console.CursorLeft -= 1;
                            needRedraw = true;
                        }
                        break;
                    case ConsoleKey.Delete:
                        if (charIndex < _editableLine.Length && Console.CursorLeft >= baseLeft)
                        {
                            _editableLine.Remove(charIndex, 1);
                            needRedraw = true;
                        }
                        break;

                    default:
                        if (!char.IsControl(key.KeyChar))
                        {
                            _editableLine.Insert(charIndex, key.KeyChar);
                            Console.CursorLeft += 1;
                            needRedraw = true;
                        }
                        break;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Calc
{
    class Calculator
    {
        double Memory = 0;

        public Calculator()
        {
            while (true)
            {
                Console.WriteLine(">");
                string? UserInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(UserInput))
                {
                    Console.WriteLine("Пустой ввод");
                    continue;
                }
                try
                {
                    List<string> Poland = new ReversePolandNotation(UserInput).StartReverse();
                    Calculate(Poland);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        public void Calculate(List<string> source)
        {
            Stack<int> Numbers = new Stack<int>();
            foreach (string token in source)
            {
                if (int.TryParse(token, out int number))
                {
                    Numbers.Push(number);
                }
                else
                {
                    switch (token)
                    {
                        case "M+":
                            if (Numbers.Count > 0)
                                Memory += Numbers.Peek();
                            else
                                Console.WriteLine("Ошибка: нечего добавлять в память");
                            break;

                        case "M-":
                            if (Numbers.Count > 0)
                                Memory -= Numbers.Peek();
                            else
                                Console.WriteLine("Ошибка: нечего вычитать из памяти");
                            break;

                        case "MR":
                            Numbers.Push((int)Memory);
                            break;

                        case "MC":
                            Memory = 0;
                            break;

                        case "+":
                        case "-":
                        case "*":
                        case "/":
                        case "^":
                            if (Numbers.Count < 2)
                            {
                                Console.WriteLine("Ошибка: недостаточно операндов для операции " + token);
                                continue;
                            }
                            int right = Numbers.Pop();
                            int left = Numbers.Pop();
                            if (token == "/" && right == 0)
                            {
                                Console.WriteLine("Ошибка: деление на ноль");
                                // Восстановим стек или прервать
                                return;
                            }
                            switch (token)
                            {
                                case "+":
                                    Numbers.Push(left + right);
                                    break;
                                case "-":
                                    Numbers.Push(left - right);
                                    break;
                                case "*":
                                    Numbers.Push(left * right);
                                    break;
                                case "/":
                                    Numbers.Push(left / right);
                                    break;
                                case "^":
                                    Numbers.Push((int)Math.Pow(left, right));
                                    break;
                            }
                            break;

                        default:
                            Console.WriteLine($"Неизвестный оператор {token}");
                            break;
                    }
                }
            }
            if (Numbers.Count == 1)
                Console.WriteLine(Numbers.Pop());
            else
                Console.WriteLine("Ошибка: несбалансированные операторы");
        }
    }

    class OperatorInfo
    {
        public int Precedence;
        public string Associativity;
        public string Symbol;

        public OperatorInfo(string symbol, int precedence, string? associativity)
        {
            Symbol = symbol;
            Precedence = precedence;
            Associativity = associativity ?? "Left";
        }
    }

    class OperandsSymbols
    {
        private Dictionary<string, OperatorInfo> _Operands = new Dictionary<string, OperatorInfo>
        {
            { "+", new OperatorInfo("+", 2, "Left") },
            { "-", new OperatorInfo("-", 2, "Left") },
            { "*", new OperatorInfo("*", 3, "Left") },
            { "/", new OperatorInfo("/", 3, "Left") },
            { "^", new OperatorInfo("^", 4, "Right") },
            { "(", new OperatorInfo("(", 0, "Left") },
            { ")", new OperatorInfo(")", 0, "Left") },
            { "M+", new OperatorInfo("M+", 1, "Left") },
            { "M-", new OperatorInfo("M-", 1, "Left") },
            { "MR", new OperatorInfo("MR", 1, "Left") },
            { "MC", new OperatorInfo("MC", 1, "Left") },
        };

        public bool Contain(string key)
        {
            return _Operands.ContainsKey(key);
        }

        public bool TryGetSymbol(string key, out OperatorInfo value)
        {
            if (Contain(key))
            {
                value = Get(key);
                return true;
            }
            value = null!;
            return false;
        }

        public OperatorInfo Get(string key)
        {
            return _Operands[key];
        }
    }

    class ReversePolandNotation
    {
        private Stack<OperatorInfo> Operands = new Stack<OperatorInfo>();
        private List<string> Out = new List<string>();
        private string? Source;
        private OperandsSymbols Symbols = new OperandsSymbols();

        public ReversePolandNotation(string source)
        {
            Source = source;
        }

        public List<string> StartReverse()
        {
            string[] tokens = Tokenize();

            foreach (string token in tokens)
            {
                if (IsNumber(token))
                {
                    Out.Add(token);
                }
                else if (Symbols.TryGetSymbol(token, out OperatorInfo TokenInfo))
                {
                    if (TokenInfo.Symbol == "(")
                    {
                        Operands.Push(TokenInfo);
                        continue;
                    }
                    else if (TokenInfo.Symbol == ")")
                    {
                        while (Operands.Count > 0 && Operands.Peek().Symbol != "(")
                        {
                            Out.Add(Operands.Pop().Symbol);
                        }

                        if (Operands.Count == 0)
                            throw new Exception("Несбалансированные скобки");
                        Operands.Pop(); // удалить "("
                        continue;
                    }

                    while (
                        Operands.Count > 0
                        && Operands.Peek().Symbol != "("
                        && (
                            TokenInfo.Precedence < Operands.Peek().Precedence
                            || (
                                TokenInfo.Precedence == Operands.Peek().Precedence
                                && TokenInfo.Associativity == "Left"
                            )
                        )
                    )
                    {
                        Out.Add(Operands.Pop().Symbol);
                    }

                    Operands.Push(TokenInfo);
                }
            }

            while (Operands.Count > 0)
            {
                if (Operands.Peek().Symbol == "(" || Operands.Peek().Symbol == ")")
                    throw new Exception("Несбалансированные скобки");
                Out.Add(Operands.Pop().Symbol);
            }

            return Out;
        }

        private bool IsNumber(string source)
        {
            return int.TryParse(source, out _);
        }

        string[] Tokenize()
        {
            if (!string.IsNullOrEmpty(Source))
            {
                string[] memoryOperators = { "M+", "M-", "MR", "MC" };
                string tempSource = Source;

                foreach (string op in memoryOperators)
                {
                    tempSource = tempSource.Replace(op, " " + op + " ");
                }

                string spacedSource = Regex.Replace(tempSource, @"([\+\-\*\/\^\(\)])", " $1 ");
                Regex re = new Regex(@"([\+\-\*\/\^\(\)])");
                string[] PreReturn = re.Split(spacedSource);

                return Array.FindAll(PreReturn, t => !string.IsNullOrWhiteSpace(t));
            }
            throw new NullReferenceException();
        }
    }
}

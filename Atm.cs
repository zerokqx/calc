namespace ATM
{
    class AtmMachine
    {
        private UInt32 limit = 150000;
        private int[] banknotes = new int[6] { 100, 200, 500, 1000, 2000, 5000 };

        public AtmMachine()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Банкомат ООО-Тмыв денег. Лимит снятие - 150.000$");
                    string? userInput = Console.ReadLine();

                    if (!string.IsNullOrEmpty(userInput))
                    {
                        try
                        {
                            UInt32 money = UInt32.Parse(userInput);
                            if (money > limit)
                            {
                                Console.WriteLine("Больше лимита");
                                return;
                            }
                            do
                            {
                                Dictionary<UInt32, double> dict = new Dictionary<UInt32, double>
                                { };
                                Dictionary<UInt32, double> result = new Dictionary<UInt32, double>
                                { };
                                foreach (UInt32 banknote in banknotes)
                                {
                                    dict.Add(banknote, money / banknote);
                                }
                                foreach (UInt32 key in dict.Keys)
                                {
                                    if (dict[key] == 0)
                                    {
                                        dict.Remove(key);
                                    }
                                }
                                ;
                                double minValue = dict.Values.Min();

                                UInt32 keyWithMinValue = dict.First(kvp =>
                                    kvp.Value == minValue
                                ).Key;
                                result.Add(keyWithMinValue, minValue);

                                money -= (UInt32)(dict[keyWithMinValue] * keyWithMinValue);
                                if (money % 100 != 0)
                                {
                                    Console.WriteLine("Извините не можем выдать такую купюру");
                                }
                                else
                                {
                                    foreach (var kvp in result)
                                    {
                                        Console.WriteLine(
                                            $"Номинал: {kvp.Key}, Количество: {kvp.Value}"
                                        );
                                    }
                                }
                            } while (money != 0);
                        }
                        catch
                        {
                            Console.WriteLine("Похоже вы ввели не число, попробуйте еще раз");
                        }
                    }
                }
                catch
                {
                    Console.WriteLine("Вы не ввели сумму");
                }
            }
        }
    }
}

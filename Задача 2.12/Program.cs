
Console.Write("Введите количество жителей государства: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите площадь территории государства в квадратных километрах: ");
double y = Convert.ToDouble(Console.ReadLine());

double a1;
a1 = x / y;

Console.WriteLine($"При количестве жителей равном {x} чел., и площади государства равном {y} кв. км., плотность населения государства равна {a1} жит. на 1 кв. км.");
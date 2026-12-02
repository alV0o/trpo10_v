namespace trpo10.Classes;

public class Consumption
{
    public int Sum { get; set; }
    public string Category { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; }
}

public class ConsumptionList
{
    public static ConsumptionList Instance { get; } = new ConsumptionList();
    public List<Consumption> List { get; set; }
    public int FullSum => List.Sum(x => x.Sum);
}
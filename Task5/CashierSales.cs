
namespace Task5;

public class CashierSales
{
    public string CashierName { get; set; }
    public double Sales { get; set; }

    public CashierSales(string name, double sales)
    {
        CashierName = name;
        Sales = sales;
    }

}

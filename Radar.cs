using System.Text;

public class Radar
{
    List<Fine> Fines = new();
    public string Observe(string plateNumber,DateTime date, CarType carType,
    int speed,bool seatbeltFastened)
    {
        var violations = ViolationsDetector.DetectViolations(date, carType,
            speed, seatbeltFastened);

        if (violations.Count != 0)
        {
            int totalAmount=violations.Sum(v => v.Amount);
            StringBuilder fineMessage = new StringBuilder
            ( $"Traffic fine for car {plateNumber}\n"
            +$"Total amount: {totalAmount} EGP \n"
            +"Violations:");
            
            foreach(var violation in violations)
            {
                fineMessage.Append($"\n- {violation.Message}");
            }
            Fines.Add(new Fine
            {
                FineDate = date,
                PlateNumber = plateNumber,
                Violations = violations
            });

            return fineMessage.ToString();
        }

        else
        {
            return "No Violation";
        }
    }
    
    public List<FineSummary> getAllFines()
    {
        return Fines.Select( f => new FineSummary
        {
            PlateNumber = f.PlateNumber,
            TotalAmount = f.Violations.Sum(v => v.Amount)
        }).ToList();
    }

    public List<(string,int)> getAllViolatedRules()
    {
        return Fines.SelectMany(f => f.Violations).GroupBy(v => v.RuleName)
        .Select(g => (g.Key,g.Count())).ToList();
    }
}

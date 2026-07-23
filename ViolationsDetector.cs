public static class ViolationsDetector
{
    public static Dictionary<TargetedTypes,List<Rule>>Rules = 
    new()
    {
        [TargetedTypes.Private] = new(),
        [TargetedTypes.Truck] = new(),
        [TargetedTypes.Bus] = new(),
        [TargetedTypes.All] = new()
    };

    public static List<Violation> DetectViolations(DateTime date, CarType carType,
    int speed,bool seatbeltFastened)
    {
        var  rulesForType = Rules[TargetedTypes.All]
                            .Concat(Rules[(TargetedTypes)carType]);

        var carData = new CarData(speed,seatbeltFastened,date,carType);
        List<Violation> listOfViolations= new();

        foreach(var rule in rulesForType)
        {

            var violation = rule.isViolated(carData);

            if(violation!=null) 
                listOfViolations.Add(violation);

        }
        return listOfViolations;
    }

    public static void AddRule(Rule rule)
    {
        if(Rules.ContainsKey(rule.CarType))
            Rules[rule.CarType].Add(rule);
    }

    public static void RemoveRule(Rule rule)
    {
        if(Rules.ContainsKey(rule.CarType))
            Rules[rule.CarType].Remove(rule);
    }

}
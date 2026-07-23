public abstract record class Rule{

    protected Rule(
    string ruleName,
    int amount,
    TargetedTypes type)
{
    RuleName = ruleName;
    AmountOfFine = amount;
    CarType = type;
}
    public string RuleName{get;private set;}
    public int AmountOfFine{get;private set;}
    public TargetedTypes CarType{get;private set;}

    public abstract Violation? isViolated(CarData data);

}

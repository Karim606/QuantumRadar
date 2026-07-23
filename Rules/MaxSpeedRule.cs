public record class MaxSpeedRule : Rule
{
    public int MaxSpeed;

    public MaxSpeedRule(string ruleName, int amount, TargetedTypes type, int maxSpeed)
        : base(ruleName, amount, type)
    {
        MaxSpeed = maxSpeed;
    }

    public override Violation? isViolated(CarData data)
    {
        var isViolated = data.Speed>MaxSpeed;
        if(isViolated){
            return new Violation{
                Message = $"speed of {data.Speed} exceeded max allowed {MaxSpeed} : {AmountOfFine} EGP",
                RuleName = this.RuleName,
                Amount = AmountOfFine
            };
        }
        return null;
    }
}

public record class SeatbeltFastenedRule : Rule
{
    public SeatbeltFastenedRule(string ruleName, int amount, TargetedTypes type)
        : base(ruleName, amount, type)
    {
    }

    public override Violation? isViolated(CarData data)
    {
        var isViolated = !data.SeatbeltFastened;
        if(isViolated){
            return new Violation{
                Message = $"Seatbelt not fastned  : {AmountOfFine} EGP",
                RuleName = this.RuleName,
                Amount = AmountOfFine
            };
        }
        return null;
    }
}
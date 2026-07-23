        
        ViolationsDetector.AddRule(new MaxSpeedRule("Truck Speed Limit", 300, TargetedTypes.Truck, 60));
        ViolationsDetector.AddRule(new MaxSpeedRule("Private Speed Limit", 300, TargetedTypes.Private, 80));
        ViolationsDetector.AddRule(new SeatbeltFastenedRule("Seatbelt Requirement", 100, TargetedTypes.All));

        var radar = new Radar();

        string result = radar.Observe("ABC1234", DateTime.Now, CarType.Private, 94, false);
        Console.WriteLine(result);
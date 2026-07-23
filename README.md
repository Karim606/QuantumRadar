# Quantum Radar System

A simple C# console application designed to process traffic radar observations, evaluate violations against configurable rules, and generate fine summaries.

## Features 
- Records radar observations.
- Detects traffic violations using configurable rules.
- Issues fines when violations occur.
- Returns all possible fines.
- Returns violated rules with their occurrence count.
- New rules can be added without modifying the radar class.

## Project Structure

```text
QuantumRadar/
├── Enums/            # CarType, TargetedTypes
├── Models/           # CarData, Fine, FineSummary, Violation
├── Rules/            # Rule (abstract), MaxSpeedRule, SeatbeltFastenedRule
├── Radar.cs          # Core observation logic
├── ViolationsDetector.cs # Rule manager and evaluator
└── Program.cs        # Entry point
```

## How To Run

### Prerequisites
    .NET 10 SDK

### Run the Application

1. Clone the repository:
    ```bash
    git clone https://github.com/Karim606/QuantumRadar.git
    cd QuantumRadar
    ```
2. Build the project:
    ```bash
    dotnet build
    ```
3. Run the demonstration:
    ```bash
    dotnet run
    ```
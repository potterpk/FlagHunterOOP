# FlagHunter

A small Capture the Flag (CTF) game that runs in the terminal, built for CSC 260 (Object-Oriented Programming).

Solve puzzles across three categories (Crypto, Web, Forensics) and submit flags in the form `DSU{...}`.
Hints are available but lower that challenge's reward.

## Progress

Done so far:
- Base `Challenge` class + `IHintable` interface
- Player and scoring
- Menu / game loop, hint system
- Crypto challenges (Caesar, Base64)

Still to do:
- Web challenges
- Forensics challenges
- First-try bonus

## Running

Requires the .NET SDK (8.0 or newer).

```
dotnet run --project FlagHunter
```

Or open `FlagHunter.sln` in Visual Studio and press F5.

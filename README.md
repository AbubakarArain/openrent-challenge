# OpenRent Technical Challenge

## The Task
Given a string input, return a string made up of
1. The reverse of the input
2. The alphabetically earliest character in the input
3. add "open" if the number of vowels is odd, "rent" if even 

**Example:** nepo -> openerent
- Reversed: `"open"`
- Earliest character: e
- Vowels (a e i o u): e, o = 2 (even) -> rent

## Approach
I built this as a console application with a separate xUnit test project.

I added xUnit tests to verify my solution against the example in the brief
and a few edge cases. Testing isn't something I have practised heavily in
my most recent role so I also used this as an opportunity to refresh on testing.

I used Google to verify my approach and check syntax where I wasn't certain.

## How to run
```bash
dotnet run --project OpenRentChallenge
dotnet test
```

## Time spent
Approximately 1.5 hours
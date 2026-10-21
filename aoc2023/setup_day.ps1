param(
    [Parameter(Mandatory=$true)]
    [int]$DayNumber
)

# 1. Define required directories
$inputDir = "inputs"
$solutionsDir = "solutions"

# 2. Create directories if they do not exist
if (-not (Test-Path $inputDir)) { New-Item -ItemType Directory -Path $inputDir | Out-Null }
if (-not (Test-Path $solutionsDir)) { New-Item -ItemType Directory -Path $solutionsDir | Out-Null }

# 3. Define file paths
$inputFile = Join-Path $inputDir "$DayNumber.txt"
$solutionFile = Join-Path $solutionsDir "day$DayNumber.cs"

# 4. Create the empty input file
if (Test-Path $inputFile) {
    Write-Host "Input file already exists: $inputFile"
} else {
    New-Item -ItemType File -Path $inputFile | Out-Null
    Write-Host "Created empty input file: $inputFile"
}

# 5. Generate the C# solution file
if (Test-Path $solutionFile) {
    Write-Host "Solution file already exists: $solutionFile"
} else {
    $csharpContent = @"
namespace aoc2023.solutions;

public class Day$DayNumber
{
    public static void Part1()
    {
        string input = InputLoader.LoadInput($DayNumber);
        // string[] input = InputLoader.LoadInputLines($DayNumber);
    }

    public static void Part2()
    {
        string input = InputLoader.LoadInput($DayNumber);
        // string[] input = InputLoader.LoadInputLines($DayNumber);
    }
}
"@
    Set-Content -Path $solutionFile -Value $csharpContent
    Write-Host "Created solution file: $solutionFile"
}

Write-Host "Setup for Day $DayNumber complete!"
#!/bin/bash

# --- AOC 2026 Day Setup Script ---

# 1. Input validation
if [ -z "$1" ]; then
    echo "Error: Please provide the day number as an argument."
    echo "Usage: ./setup_day.sh <day_number>"
    exit 1
fi

DAY_NUMBER=$1

# Basic check to ensure the input is a number
if ! [[ "$DAY_NUMBER" =~ ^[0-9]+$ ]]; then
    echo "Error: The argument must be a positive integer."
    exit 1
fi

# 2. Define required directories
INPUT_DIR="inputs"
SOLUTIONS_DIR="solutions"

# 3. Create directories if they do not exist
mkdir -p "$INPUT_DIR"
mkdir -p "$SOLUTIONS_DIR"

# 4. Define file paths
INPUT_FILE="${INPUT_DIR}/${DAY_NUMBER}.txt"
SOLUTION_FILE="${SOLUTIONS_DIR}/day${DAY_NUMBER}.cs"

# 5. Create the empty input file
if [ -f "$INPUT_FILE" ]; then
    echo "Input file already exists: ${INPUT_FILE}"
else
    touch "$INPUT_FILE"
    echo "Created empty input file: ${INPUT_FILE}"
fi

# 6. Generate the C# solution file
if [ -f "$SOLUTION_FILE" ]; then
    echo "Solution file already exists: ${SOLUTION_FILE}"
else
    # Use a Heredoc to inject the multi-line C# content easily.
    # The \ escape ensures that '$' is treated literally and not as a variable inside the HEREDOC.
    cat <<EOF > "$SOLUTION_FILE"
namespace aoc2026.solutions;

public class Day${DAY_NUMBER}
{
    public static long Part1()
    {
        string input = InputLoader.LoadInput(${DAY_NUMBER});
        // string[] input = InputLoader.LoadInputLines(${DAY_NUMBER});

        return -1;
    }

    public static long Part2()
    {
        string input = InputLoader.LoadInput(${DAY_NUMBER});
        // string[] input = InputLoader.LoadInputLines(${DAY_NUMBER});

        return -1;
    }

}
EOF
    echo "Created solution file: ${SOLUTION_FILE}"
fi

echo "Setup for Day ${DAY_NUMBER} complete!"

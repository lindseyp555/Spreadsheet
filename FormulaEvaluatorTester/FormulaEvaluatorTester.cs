using FormulaEvaluator;


///simple operations tests
if (!(Evaluator.Evaluate("5+5", null) == 10)) Console.WriteLine("Test 1 failed");
else Console.WriteLine("Test 1 passed");

if (!(Evaluator.Evaluate("5*5", null) == 25)) Console.WriteLine("Test 2 failed");
else Console.WriteLine("Test 2 passed");

if (!(Evaluator.Evaluate("5/5", null) == 1)) Console.WriteLine("Test 3 failed");
else Console.WriteLine("Test 3 passed");

if (!(Evaluator.Evaluate("5", null) == 5)) Console.WriteLine("Test 4 failed");
else Console.WriteLine("Test 4 passed");

if (!(Evaluator.Evaluate("(((1)))", null) == 1)) Console.WriteLine("Test 5 failed");
else Console.WriteLine("Test 5 passed");

if (!(Evaluator.Evaluate("6-7", null) == -1)) Console.WriteLine("Test 6 failed");
else Console.WriteLine("Test 6 passed");

if (!(Evaluator.Evaluate("15/5", null) == 3)) Console.WriteLine("Test 7 failed");
else Console.WriteLine("Test 7 passed");

if (!(Evaluator.Evaluate("5-5", null) == 0)) Console.WriteLine("Test 8 failed");
else Console.WriteLine("Test 8 passed");


///variable tests
if (!(Evaluator.Evaluate("x4", (x) => 3) == 3)) Console.WriteLine("Test 9 failed");
else Console.WriteLine("Test 9 passed");

if (!(Evaluator.Evaluate("stella6+5", (x) => 4) == 9)) Console.WriteLine("Test 10 failed");
else Console.WriteLine("Test 10 passed");

if (!(Evaluator.Evaluate("5+stella5/3", (x) => 15) == 10)) Console.WriteLine("Test 11 failed");
else Console.WriteLine("Test 11 passed");

if (!(Evaluator.Evaluate("5+SteLlA5/3", (x) => 9) == 8)) Console.WriteLine("Test 12 failed");
else Console.WriteLine("Test 12 passed");


///multiple operation tests
if (!(Evaluator.Evaluate("5+15/3", null) == 10)) Console.WriteLine("Test 13 failed");
else Console.WriteLine("Test 13 passed");

if (!(Evaluator.Evaluate("5-5*10", null) == -45)) Console.WriteLine("Test 14 failed");
else Console.WriteLine("Test 14 passed");

if (!(Evaluator.Evaluate("(5-5)*10", null) == 0)) Console.WriteLine("Test 15 failed");
else Console.WriteLine("Test 15 passed");

if (!(Evaluator.Evaluate("(6-5)*10", null) == 10)) Console.WriteLine("Test 16 failed");
else Console.WriteLine("Test 16 passed");

if (!(Evaluator.Evaluate("(6-5)*10/2-1+17", null) == 21)) Console.WriteLine("Test 17 failed");
else Console.WriteLine("Test 17 passed");

if (!(Evaluator.Evaluate("2*(6-5)*10/2-1+17", null) == 26)) Console.WriteLine("Test 17b failed");
else Console.WriteLine("Test 17b passed");


///exception tests
try
{
    Evaluator.Evaluate("-6-", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 18 passed");
}

try
{
    Evaluator.Evaluate("+6", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 19 passed");
}

try
{
    Evaluator.Evaluate("*6", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 20 passed");
}

try
{
    Evaluator.Evaluate("5**6", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 21 passed");
}

try
{
    Evaluator.Evaluate("5*6-", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 22 passed");
}

try
{
    Evaluator.Evaluate("4++3", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 23 passed");
}

try
{
    Evaluator.Evaluate("4--3", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 24 passed");
}

try
{
    Evaluator.Evaluate("4//3", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 25 passed");
}

try
{
    Evaluator.Evaluate("NotValidVariable + 10", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 26 passed");
}

try
{
    Evaluator.Evaluate("3/0", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 27 passed");
}

try
{
    Evaluator.Evaluate("3)", null);
}
catch (ArgumentException)
{
    Console.WriteLine("Test 28 passed");
}

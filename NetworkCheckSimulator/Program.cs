using System;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: NetworkCheckSimulator <case> <check>");
    return 1;
}

// Columns: link, apipa, gateway, external_ip, dns, app.
string[]? measurements = args[0] switch
{
    "T1" => ["false", "null",  "null",  "null",  "null",  "null"],
    "T2" => ["true",  "true",  "null",  "null",  "null",  "null"],
    "T3" => ["true",  "false", "false", "null",  "null",  "null"],
    "T4" => ["true",  "false", "true",  "true",  "false", "null"],
    "T5" => ["true",  "false", "true",  "true",  "true",  "false"],
    "T6" => ["true",  "false", "true",  "true",  "true",  "true"],
    "T7" => ["true",  "null",  "null",  "null",  "null",  "null"],
    "T8" => ["true",  "false", "true",  "false", "null",  "null"],
    _ => null
};

if (measurements is null)
{
    Console.Error.WriteLine($"Unknown case: {args[0]}");
    return 2;
}

int checkIndex = args[1] switch
{
    "link" => 0,
    "apipa" => 1,
    "gateway" => 2,
    "external_ip" => 3,
    "dns" => 4,
    "app" => 5,
    _ => -1
};

if (checkIndex < 0)
{
    Console.Error.WriteLine($"Unknown check: {args[1]}");
    return 3;
}

Console.WriteLine(measurements[checkIndex]);
return 0;

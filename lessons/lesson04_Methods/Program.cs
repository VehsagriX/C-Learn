PrintRequest("GET", "/orders");
PrintRequest("POST", "/orders");
PrintRequest("DELETE", "/orders/42");

int[] codes = [200, 404, 429, 503, 999];

foreach (int code in codes)
{
    Console.WriteLine($"{code}: IsSuccess = {IsSuccess(code)}, ShouldRetry = {ShouldRetry(code)}, Category = {GetCategory(code)}");
}

static void PrintRequest(string method, string path)
{
    Console.WriteLine($"→ {method} {path}");
}

static bool IsSuccess(int code)
{
    return code >= 200 && code < 300;
}

static bool ShouldRetry(int code)
{
    return code == 429 || (code >= 500 && code <= 599);
}

static string GetCategory(int code)
{
    return code switch
    {
        >= 200 and < 300 => "success",
        >= 400 and < 500 => "client error",
        >= 500 and < 600 => "server error",
        _ => "other"
    };
}

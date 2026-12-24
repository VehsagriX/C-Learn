string[] requests = ["GET", "POST", "GET", "DELETE", "GET"];

foreach (var value in requests)
{
    Console.WriteLine($"Пришел запрос: {value}");
}


int[] codes = [200, 201, 404, 500, 503, 200, 429, 302, 200, 500];
int errorUser = 0;
int errorServer = 0;
int success = 0;
int other = 0;
int countCode = codes.Length;


foreach (var code in codes)
{
    if (code >= 200 && code < 300)
    {
        success++;
    }
    else if(code >= 400 && code < 500)
    {
        errorUser++;
    }
    else if (code >= 500 && code < 600)
    {
        errorServer++;
    }
    else
    {
        other++;
    }
}
if (countCode != 0)
{
    Console.WriteLine($"Всего {countCode}");
    Console.WriteLine($"Успех: {success}, Ошибка клиента: {errorUser}, Ошибка сервера: {errorServer}, Прочие: {other}");
    Console.WriteLine($"Error rate (5xx): {(double) errorServer / countCode * 100:F2}%");    
}
else
{
    Console.WriteLine("Нет данных");
}

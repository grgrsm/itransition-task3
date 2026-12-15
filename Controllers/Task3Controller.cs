using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Numerics;

namespace Task3Api.Controllers;

[ApiController]
[Route("grigorisem07_gmail_com")]
public class Task3Controller : ControllerBase
{
    [HttpGet]
    public IActionResult Get(string? x, string? y)
    {
        if (!BigInteger.TryParse(
                x, NumberStyles.None,
                CultureInfo.InvariantCulture, out var a) ||
            !BigInteger.TryParse(
                y, NumberStyles.None,
                CultureInfo.InvariantCulture, out var b) ||
            a <= 0 || b <= 0)
        {
            return Content("NaN", "text/plain");
        }

        BigInteger gcd = BigInteger.GreatestCommonDivisor(a, b);
        BigInteger lcm = (a / gcd) * b;

        return Content(
            lcm.ToString(CultureInfo.InvariantCulture),
            "text/plain"
        );
    }
}

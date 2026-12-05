using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class SegipService : System.Web.Services.WebService
{
    private static readonly List<string> CIS_VALIDOS = new List<string>
    {
        "1234567",
        "7654321",
        "8529631",
        "5544332"
    };

    [WebMethod]
    public bool verificarCI(string ci)
    {
        if (string.IsNullOrWhiteSpace(ci))
        {
            return false;
        }
        return CIS_VALIDOS.Contains(ci.Trim());
    }
}

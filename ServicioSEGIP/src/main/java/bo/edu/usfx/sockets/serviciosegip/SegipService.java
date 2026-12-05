package bo.edu.usfx.sockets.serviciosegip;

import java.util.Arrays;
import java.util.List;
import javax.jws.WebMethod;
import javax.jws.WebParam;
import javax.jws.WebService;
import javax.xml.ws.Endpoint;

@WebService
public class SegipService {
    private static final List<String> CIS_VALIDOS = Arrays.asList(
        "1234567",
        "7654321",
        "8529631",
        "5544332"
    );

    @WebMethod(operationName = "verificarCI")
    public boolean verificarCI(@WebParam(name = "ci") String ci) {
        if (ci == null || ci.trim().isEmpty()) {
            return false;
        }
        System.out.println("SEGIP: Verificando CI -> " + ci);
        return CIS_VALIDOS.contains(ci.trim());
    }

    public static void main(String[] args) {
        String url = "http://localhost:8080/SegipService";
        Endpoint.publish(url, new SegipService());
        System.out.println("WSDL disponible en: " + url + "?wsdl");
    }
}

package bo.edu.usfx.sockets.servidorsocketsmultas;

import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.io.PrintWriter;
import java.net.ServerSocket;
import java.net.Socket;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;

public class ServidorTCP {
    public static void main(String[] args) {
        int puerto = 5000;
        String url = "jdbc:mysql://127.0.0.1:3306/db_recetas";
        String user = "root";
        String pass = "";

        try (ServerSocket server = new ServerSocket(puerto)) {
            System.out.println("Servidor TCP de Recetas Medicas (Central Registro) escuchando en el puerto " + puerto + "...");

            while (true) {
                try (Socket client = server.accept();
                     BufferedReader in = new BufferedReader(new InputStreamReader(client.getInputStream()));
                     PrintWriter out = new PrintWriter(client.getOutputStream(), true)) {

                    String request = in.readLine();
                    System.out.println("Trama TCP recibida desde Farmacia: " + request);

                    if (request != null && (request.startsWith("VENDER:") || request.startsWith("PAGAR:"))) {
                        String[] partes = request.split(":");
                        String codigoUnico = partes.length > 1 ? partes[1].trim() : "";

                        try (Connection conn = DriverManager.getConnection(url, user, pass)) {
                            String checkSql = "SELECT estado, ci_paciente, nombre_paciente FROM recetas WHERE codigo_unico = ?";
                            PreparedStatement checkStmt = conn.prepareStatement(checkSql);
                            checkStmt.setString(1, codigoUnico);
                            ResultSet rs = checkStmt.executeQuery();

                            if (!rs.next()) {
                                out.println("ERROR: La receta " + codigoUnico + " no existe en el sistema.");
                            } else {
                                String estadoActual = rs.getString("estado");
                                if ("vendida".equalsIgnoreCase(estadoActual)) {
                                    out.println("ERROR: La receta " + codigoUnico + " ya fue utilizada (estado: vendida).");
                                } else if ("vencida".equalsIgnoreCase(estadoActual)) {
                                    out.println("ERROR: La receta " + codigoUnico + " esta vencida.");
                                } else {
                                    String updateSql = "UPDATE recetas SET estado = 'vendida' WHERE codigo_unico = ?";
                                    PreparedStatement updateStmt = conn.prepareStatement(updateSql);
                                    updateStmt.setString(1, codigoUnico);
                                    int rows = updateStmt.executeUpdate();

                                    if (rows > 0) {
                                        out.println("OK: Venta registrada en tiempo real. La receta " + codigoUnico + " paso de 'emitida' a 'vendida'.");
                                    } else {
                                        out.println("ERROR: No se pudo actualizar el estado de la receta.");
                                    }
                                }
                            }
                        } catch (Exception dbEx) {
                            out.println("ERROR_DB: " + dbEx.getMessage());
                        }
                    } else {
                        out.println("COMANDO_INVALIDO: Use el formato VENDER:<CODIGO_UNICO>");
                    }
                } catch (Exception e) {
                    System.out.println("Error al procesar cliente TCP: " + e.getMessage());
                }
            }
        } catch (Exception e) {
            e.printStackTrace();
        }
    }
}

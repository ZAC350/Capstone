package ut.JAR.VRChemistry.API;

import java.io.IOException;
import java.io.PrintWriter;
import java.sql.ResultSet;

// IMPORTANTE: Usamos 'jakarta.servlet' en lugar de 'javax.servlet' para Tomcat 10+
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;

// Importamos Gson (la librería que descargaste)
import com.google.gson.Gson;

// Importamos tu clase de conexión a la base de datos
import ut.JAR.VRChemistry.applicationDBAuthenticationGoodComplete;

// Esta anotación le dice a Tomcat que esta clase responderá en la URL /api/login
@WebServlet("/api/login")
public class APILoginServlet extends HttpServlet {

    // Clases internas para estructurar el JSON
    // Unity solo enviará el ID del estudiante
    class LoginRequest {
        String studentId; 
    }

    // Respuesta que recibirá Unity
    class LoginResponse {
        boolean success;
        String message;
        String studentId;
        String studentName;
    }

    @Override
    protected void doPost(HttpServletRequest request, HttpServletResponse response) 
            throws ServletException, IOException {
        
        // Configurar la respuesta para que Unity la lea como JSON
        response.setContentType("application/json");
        response.setCharacterEncoding("UTF-8");
        response.setHeader("Access-Control-Allow-Origin", "*"); 
        response.setHeader("Access-Control-Allow-Methods", "POST, GET, OPTIONS");
        response.setHeader("Access-Control-Allow-Headers", "Content-Type");

        PrintWriter out = response.getWriter();
        Gson gson = new Gson();

        try {
            // 1. Leer los datos JSON que envía Unity
            LoginRequest loginReq = gson.fromJson(request.getReader(), LoginRequest.class);
            
            LoginResponse loginRes = new LoginResponse();

            if (loginReq == null || loginReq.studentId == null || loginReq.studentId.trim().isEmpty()) {
                loginRes.success = false;
                loginRes.message = "No se envió ningún ID de estudiante.";
                out.print(gson.toJson(loginRes));
                return;
            }

            // 2. Conectar a la base de datos usando tu clase
            applicationDBAuthenticationGoodComplete dbAuth = new applicationDBAuthenticationGoodComplete();
            
            // Usamos el método selectStudent que ya tienes en tu clase Java
            ResultSet res = dbAuth.selectStudent(loginReq.studentId);

            if (res.next()) {
                loginRes.success = true;
                loginRes.message = "Login exitoso";
                loginRes.studentId = res.getString(1);   // studentId
                loginRes.studentName = res.getString(2); // studentName
            } else {
                loginRes.success = false;
                loginRes.message = "Estudiante no encontrado. Verifica tu ID.";
            }

            res.close();
            dbAuth.close();
            out.print(gson.toJson(loginRes));

        } catch (Exception e) {
            e.printStackTrace();
            response.setStatus(HttpServletResponse.SC_INTERNAL_SERVER_ERROR);
            out.print("{\"success\": false, \"message\": \"Error en el servidor: " + e.getMessage() + "\"}");
        }
    }
    
    // Permitir peticiones OPTIONS (necesario para CORS desde Unity)
    @Override
    protected void doOptions(HttpServletRequest request, HttpServletResponse response) 
            throws ServletException, IOException {
        response.setHeader("Access-Control-Allow-Origin", "*");
        response.setHeader("Access-Control-Allow-Methods", "POST, GET, OPTIONS");
        response.setHeader("Access-Control-Allow-Headers", "Content-Type");
        response.setStatus(HttpServletResponse.SC_OK);
    }
}